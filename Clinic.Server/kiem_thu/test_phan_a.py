"""Kiểm thử phần mạng ghép với clinic_logic: server thật (tiến trình riêng), PostgreSQL thật.

    python -m unittest discover -s kiem_thu -v

Mặc định tự bật PostgreSQL tạm. Đặt CLINIC_TEST_DB để dùng PostgreSQL có sẵn;
test tạo CSDL riêng trong đó rồi xóa đi.
"""
import asyncio
import hashlib
import json
import os
import signal
import socket
import subprocess
import sys
import tempfile
import time
import unittest
import uuid
from pathlib import Path

import psycopg
from psycopg.conninfo import make_conninfo

GOC = Path(__file__).resolve().parent.parent
sys.path[:0] = [str(GOC), str(GOC / "cong_cu")]
import giao_thuc as gt  # noqa: E402
from client_thu import MAC_DINH_DANG_KY, BiTuChoi, Client  # noqa: E402


def nguoi(ten, **them):
    return {**MAC_DINH_DANG_KY, "fullName": ten, **them}


def cong_trong():
    with socket.socket() as s:
        s.bind(("127.0.0.1", 0))
        return s.getsockname()[1]


def cho_cong(cong, toi_da=15):
    het = time.monotonic() + toi_da
    while time.monotonic() < het:
        try:
            socket.create_connection(("127.0.0.1", cong), 0.5).close()
            return
        except OSError:
            time.sleep(0.05)
    raise RuntimeError(f"Cổng {cong} không mở")


def setUpModule():
    global DSN, _goc, _ten, _pg, _tam
    _tam = tempfile.TemporaryDirectory()
    _pg = None
    _goc = os.environ.get("CLINIC_TEST_DB")
    if not _goc:
        import pg_tam
        cong = cong_trong()
        _pg = pg_tam.bat(Path(_tam.name) / "pg", cong)
        _goc = pg_tam.tao_dsn(cong)
        cho_cong(cong)
        for _ in range(50):
            try:
                psycopg.connect(_goc).close()
                break
            except psycopg.OperationalError:
                time.sleep(0.1)
    _ten = f"clinic_test_{uuid.uuid4().hex}"
    with psycopg.connect(_goc, autocommit=True) as c:
        c.execute(f"CREATE DATABASE {_ten} ENCODING 'UTF8' TEMPLATE template0")
    DSN = make_conninfo(_goc, dbname=_ten)


def tearDownModule():
    with psycopg.connect(_goc, autocommit=True) as c:
        c.execute(f"DROP DATABASE {_ten} WITH (FORCE)")
    if _pg:
        _pg.send_signal(signal.SIGINT)
        _pg.wait(10)
    _tam.cleanup()


def sql(cau, *ts):
    with psycopg.connect(DSN, autocommit=True) as c:
        cur = c.execute(cau, ts or None)
        return cur.fetchall() if cur.description else None


class TestPhanA(unittest.IsolatedAsyncioTestCase):
    def setUp(self):
        # Xóa sạch, server tự tạo lại bảng từ db/schema.sql.
        sql("DROP SCHEMA public CASCADE")
        sql("CREATE SCHEMA public")
        self.kho = tempfile.mkdtemp(dir=_tam.name)
        self.nhat_ky = open(Path(self.kho).with_suffix(".log"), "w+")
        self.cong = cong_trong()
        self.client = []
        self.bat()

    def tearDown(self):
        self.giet()
        self.nhat_ky.close()

    async def asyncTearDown(self):
        for c in self.client:
            c.dong()

    def bat(self, *them):
        self.may_chu = subprocess.Popen(
            [sys.executable, "may_chu.py", "--dia-chi", "127.0.0.1", "--cong", str(self.cong), "--dsn", DSN,
             "--thu-muc-tep", self.kho, "--im-lang-toi-da", "7", *them],
            cwd=GOC, stderr=self.nhat_ky)
        cho_cong(self.cong)

    def giet(self):
        """Như End task trong Task Manager: không có cơ hội dọn dẹp."""
        self.may_chu.kill()
        self.may_chu.wait()

    async def mo(self, vai_tro):
        c = Client("127.0.0.1", self.cong, vai_tro)
        self.client.append(c)
        await c.noi()
        return c

    # ---- khung gói tin ----

    async def test_goi_dinh_va_goi_bi_cat(self):
        r, w = await asyncio.open_connection("127.0.0.1", self.cong)
        w.get_extra_info("socket").setsockopt(socket.IPPROTO_TCP, socket.TCP_NODELAY, 1)
        ma = [uuid.uuid4().hex for _ in range(3)]
        tin = b"".join(gt.khung_json({"correlationId": m, "action": "AUTH_STATION", "data": {"role": "ROOM1"}})
                       for m in ma) + gt.dong_khung(gt.LOAI_PING, b"")
        w.write(tin)                        # các khung dính nhau
        for i in range(0, len(tin), 7):     # rồi cắt vụn 7 byte một
            w.write(tin[i:i + 7])
            await w.drain()
            await asyncio.sleep(0.001)
        nhan = [await asyncio.wait_for(gt.doc_khung(r), 5) for _ in range(8)]
        self.assertEqual([json.loads(p)["correlationId"] for t, p in nhan if t == gt.LOAI_JSON], ma * 2)
        self.assertEqual([p for t, p in nhan if t == gt.LOAI_PONG], [b"", b""])
        w.close()

    async def test_khung_sai_chi_dong_ket_noi_do(self):
        tot = await self.mo("RECEPTION")
        for xau in (gt.DAU_KHUNG.pack(2**32 - 1, 1), b"GET / HTTP/1.1\r\n\r\n"):
            r, w = await asyncio.open_connection("127.0.0.1", self.cong)
            w.write(xau)
            try:
                self.assertEqual(await asyncio.wait_for(r.read(), 5), b"")
            except ConnectionResetError:
                pass
            w.close()
        self.assertTrue(await tot.goi("REGISTER_PATIENT", nguoi("A"), uuid.uuid4().hex))

    async def test_json_sai_van_giu_ket_noi(self):
        r, w = await asyncio.open_connection("127.0.0.1", self.cong)
        for xau in (b"{hong", b"[]", b'{"correlationId":"khong-phai-guid","action":"X"}', b'{"correlationId":5,"action":"X"}', b"\xff"):
            w.write(gt.dong_khung(gt.LOAI_JSON, xau))
            tin = json.loads((await asyncio.wait_for(gt.doc_khung(r), 5))[1])
            self.assertEqual((tin["ok"], tin["errorCode"]), (False, "BAD_MESSAGE"), xau)
        w.close()

    async def test_tu_choi_kem_ly_do(self):
        p1, tn = await self.mo("ROOM1"), await self.mo("RECEPTION")
        for c, lenh, dl, ma_loi in (
                (p1, "REGISTER_PATIENT", nguoi("A"), "FORBIDDEN"),
                (tn, "FILE_UPLOAD_START", {}, "FORBIDDEN"),
                (p1, "FILE_DOWNLOAD_REQUEST", {"fileId": "x"}, "FILE_NOT_FOUND"),
                (tn, "LENH_LA", {}, "UNKNOWN_ACTION"),
                (tn, "REGISTER_PATIENT", {}, "INVALID_DATA"),
                (p1, "ORDER_AUDIOMETRY", {"visitId": "1"}, "VISIT_NOT_FOUND")):
            with self.assertRaises(BiTuChoi) as e:
                await c.goi(lenh, dl)
            self.assertEqual(e.exception.ma_loi, ma_loi)

    # ---- D5 ----

    async def test_d5_mat_mang_truoc_khi_nhan_tra_loi(self):
        self.giet()
        self.bat("--tre-tra-loi", "1")
        ma, dl = str(uuid.uuid4()), nguoi("Bệnh nhân bấm ba lần")
        a = await self.mo("RECEPTION")
        a.gui("REGISTER_PATIENT", dl, ma)
        for _ in range(100):                # chờ server commit rồi mới ngắt
            if sql("SELECT count(*) FROM luot_kham")[0][0]:
                break
            await asyncio.sleep(0.005)
        self.assertFalse(a._writer.is_closing())
        a.dong()
        b = await self.mo("RECEPTION")
        for _ in range(3):
            kq = await b.goi("REGISTER_PATIENT", dl, ma)
            self.assertEqual((kq["queueNumber"], kq["isDuplicateRetry"]), (1, True))
            dl = {**dl, "patientId": kq["patientId"]}   # client điền mã BN vào form sau lần đầu
        self.assertEqual(sql("SELECT count(*) FROM luot_kham")[0][0], 1)

    async def test_d5_hai_quay_20_nguoi_giet_server_giua_chung(self):
        q1, q2 = await self.mo("RECEPTION"), await self.mo("RECEPTION")
        giet_giua_chung = 0
        for vong in range(6):
            truoc = sql("SELECT count(*) FROM luot_kham")[0][0]
            viec = [asyncio.create_task(c.goi_chac_chan("REGISTER_PATIENT", nguoi(f"BN {vong}-{i}")))
                    for c in (q1, q2) for i in range(10)]
            while sum(v.done() for v in viec) < 1 + vong * 2:
                await asyncio.sleep(0)
            self.giet()
            giua = sql("SELECT count(*) FROM luot_kham")[0][0] - truoc
            giet_giua_chung += 0 < giua < 20
            await asyncio.to_thread(self.bat)
            kq = await asyncio.wait_for(asyncio.gather(*viec), 20)
            self.assertEqual(sql("SELECT count(*) FROM luot_kham")[0][0], truoc + 20)
            self.assertEqual(len({k["queueNumber"] for k in kq}), 20)
        self.assertGreater(giet_giua_chung, 0, "Chưa lần nào giết đúng lúc đang ghi dở")

    async def test_goi_so_gui_lai_khong_nhay_nguoi(self):
        tn, p1 = await self.mo("RECEPTION"), await self.mo("ROOM1")
        for t in "AB":
            await tn.goi("REGISTER_PATIENT", nguoi(t), uuid.uuid4().hex)
        ma = str(uuid.uuid4())
        lan1 = await p1.goi("CALL_NEXT_ROOM1", {}, ma)
        self.assertEqual(lan1, await p1.goi("CALL_NEXT_ROOM1", {}, ma))
        # Client thật không gửi khóa cho lệnh này: phòng đang có người thì trả lại chính người đó.
        self.assertEqual(lan1["visit"], (await p1.goi("CALL_NEXT_ROOM1"))["visit"])
        self.assertEqual(sql("SELECT count(*) FROM luot_kham WHERE trang_thai='CHO_P1'")[0][0], 1)

    # ---- D4 ----

    async def test_d4_tat_cung_giu_nguyen_hang_cho(self):
        c = {v: await self.mo(v) for v in ("RECEPTION", "ROOM1", "ROOM2", "ROOM3", "PHARMACY")}
        for i in range(20):
            await c["RECEPTION"].goi("REGISTER_PATIENT", nguoi(f"BN {i}"), uuid.uuid4().hex)
        p1 = c["ROOM1"]
        for lenh in ["ORDER_AUDIOMETRY"] * 4 + ["ORDER_ENDOSCOPY"] * 3 + ["COMPLETE_EXAM"] * 3:
            luot = (await p1.goi("CALL_NEXT_ROOM1"))["visit"]["visitId"]
            await p1.goi(lenh, {"visitId": luot, "diagnosis": "Viêm họng"})
        for p, viec in (("ROOM2", "SUBMIT_AUDIOMETRY"), ("ROOM3", "SUBMIT_ENDOSCOPY")):
            for _ in range(2):
                luot = (await c[p].goi(f"CALL_NEXT_{p}"))["visit"]["visitId"]
                tep = (await c[p].gui_anh(luot, "a.jpg", b"anh"))["fileId"]
                await c[p].goi(viec, {"visitId": luot, "fileId": tep})
        for p in ("ROOM1", "ROOM2"):
            await c[p].goi(f"CALL_NEXT_{p}")
        truoc = await p1.goi("SYNC_STATE")
        self.assertEqual({v["status"] for v in truoc["allVisits"]}, {
            "WAITING_ROOM1", "RETURNED_ROOM1", "IN_EXAM_ROOM1", "WAITING_ROOM2", "IN_ROOM2", "WAITING_ROOM3",
            "WAITING_PHARMACY"})
        self.giet()
        self.bat()
        for x in c.values():
            await x.noi_lai()
            self.assertEqual(x.hang_cho, truoc)

    # ---- broadcast, heartbeat ----

    async def test_moi_man_hinh_nhan_hang_cho_moi(self):
        c = [await self.mo(v) for v in ("RECEPTION", "ROOM1", "ROOM2", "ROOM3", "PHARMACY")]
        for i in range(30):
            await c[0].goi("REGISTER_PATIENT", nguoi(f"BN {i}"), uuid.uuid4().hex)
        await asyncio.sleep(0.3)
        for x in c:
            self.assertEqual(len(x.hang_cho["room1Queue"]), 30)

    async def test_client_im_lang_bi_ngat_con_client_ping_thi_khong(self):
        song = await self.mo("ROOM1")
        r, w = await asyncio.open_connection("127.0.0.1", self.cong)
        bat_dau = time.monotonic()
        try:
            await asyncio.wait_for(r.read(), 12)
        except ConnectionResetError:
            pass
        self.assertGreater(time.monotonic() - bat_dau, 6)
        await asyncio.sleep(1.5)
        await song.goi("SYNC_STATE")
        w.close()

    async def test_tu_noi_lai_postgresql(self):
        tn = await self.mo("RECEPTION")
        await tn.goi("REGISTER_PATIENT", nguoi("A"), uuid.uuid4().hex)
        sql("SELECT pg_terminate_backend(pid) FROM pg_stat_activity WHERE datname = current_database() "
            "AND pid <> pg_backend_pid()")
        self.assertEqual((await tn.goi("REGISTER_PATIENT", nguoi("B"), uuid.uuid4().hex))["queueNumber"], 2)

    # ---- luật của clinic_logic, đi qua mạng ----

    async def test_d1_d2_d3_qua_mang(self):
        tn, p1, p2, p3, qt = [await self.mo(v) for v in ("RECEPTION", "ROOM1", "ROOM2", "ROOM3", "PHARMACY")]

        async def dang_ky(ten, **them):
            return await tn.goi("REGISTER_PATIENT", nguoi(ten, **them), uuid.uuid4().hex)

        async def goi():
            return (await p1.goi("CALL_NEXT_ROOM1"))["visit"]

        async def ra_toa(v, **them):
            await p1.goi("COMPLETE_EXAM", {"visitId": v["visitId"], "diagnosis": "Viêm họng", **them})

        # D1: hẹn và vãng lai xen kẽ -> H1 H2 V1 H3 V2 V3. Hàng hiện ra đúng thứ tự sẽ gọi.
        for i in range(1, 4):
            await dang_ky(f"H{i}", registrationType="APPOINTMENT")
            await dang_ky(f"V{i}")
        dung = ["H1", "H2", "V1", "H3", "V2", "V3"]
        self.assertEqual([x["patientName"] for x in (await p1.goi("SYNC_STATE"))["room1Queue"]], dung)
        da_goi = []
        for _ in dung:
            v = await goi()
            da_goi.append(v["patientName"])
            await ra_toa(v)
        self.assertEqual(da_goi, dung)

        # D2: đi đo rồi quay lại, được gọi trong 4 lượt dù có người mới.
        a = await dang_ky("A")
        v = await goi()
        await p1.goi("ORDER_AUDIOMETRY", {"visitId": v["visitId"]})
        for i in range(5):
            await dang_ky(f"mới {i}", registrationType="APPOINTMENT")
            await dang_ky(f"mới V{i}")
        await p2.goi("CALL_NEXT_ROOM2")
        tep = await p2.gui_anh(v["visitId"], "a.jpg", b"anh")
        await p2.goi("SUBMIT_AUDIOMETRY", {"visitId": v["visitId"], "fileId": tep["fileId"], "conclusion": "Tốt"})
        thu_tu = []
        while (v := await goi())["visitId"] != a["visitId"]:
            thu_tu.append(v["patientName"])
            await ra_toa(v)
        self.assertLess(len(thu_tu), 4)

        # D3: chỉ định lần hai trong cùng lượt bị từ chối; chỉ định hẹn lần sau thì vào thẳng phòng 3.
        with self.assertRaises(BiTuChoi) as e:
            await p1.goi("ORDER_AUDIOMETRY", {"visitId": v["visitId"]})
        self.assertEqual(e.exception.ma_loi, "ALREADY_PERFORMED")
        await ra_toa(v, nextVisitOrder="ENDOSCOPY")
        for x in list((await qt.goi("SYNC_STATE"))["pharmacyQueue"]):
            await qt.goi("CALL_PHARMACY", {"visitId": x["visitId"]})
            await qt.goi("DISPENSE_MEDICINE", {"visitId": x["visitId"]})
        lan_sau = await dang_ky("A", patientId=a["patientId"])
        self.assertEqual((lan_sau["assignedRoom"], lan_sau["queuePosition"]), ("ROOM3", 1))
        self.assertEqual((await p3.goi("CALL_NEXT_ROOM3"))["visit"]["visitId"], lan_sau["visitId"])

    # ---- D6 ----

    async def dua_vao_phong_3(self):
        """Đưa một bệnh nhân vào phòng 3, vì chỉ gửi được ảnh của người đang ở trong phòng."""
        tn, p1, p3 = [await self.mo(v) for v in ("RECEPTION", "ROOM1", "ROOM3")]
        await tn.goi("REGISTER_PATIENT", nguoi("Nội soi"), uuid.uuid4().hex)
        luot = (await p1.goi("CALL_NEXT_ROOM1"))["visit"]["visitId"]
        await p1.goi("ORDER_ENDOSCOPY", {"visitId": luot})
        await p3.goi("CALL_NEXT_ROOM3")
        return tn, p1, p3, luot

    async def test_d6_anh_nang_khong_chan_goi_so(self):
        tn, p1, p3, luot_noi_soi = await self.dua_vao_phong_3()
        for i in range(60):
            await tn.goi("REGISTER_PATIENT", nguoi(f"BN {i}"), uuid.uuid4().hex)
        anh = os.urandom(40 * 1024 * 1024 + 123)
        file_id = None

        async def goi_lien_tuc(viec):
            lau_nhat = so_lan = 0
            while not viec.done():
                t = time.monotonic()
                luot = (await p1.goi("CALL_NEXT_ROOM1"))["visit"]["visitId"]
                await p1.goi("COMPLETE_EXAM", {"visitId": luot, "diagnosis": "Viêm họng"})
                lau_nhat, so_lan = max(lau_nhat, time.monotonic() - t), so_lan + 1
                await asyncio.sleep(0.01)
            return lau_nhat, so_lan

        gui = asyncio.create_task(p3.gui_anh(luot_noi_soi, "nội soi.JPG", anh))
        lau_gui, lan_gui = await goi_lien_tuc(gui)
        file_id = gui.result()["fileId"]
        # Khó hơn: phòng 1 tự tải ảnh trên chính kết nối đang gọi số.
        for i in range(60):
            await tn.goi("REGISTER_PATIENT", nguoi(f"BN2 {i}"), uuid.uuid4().hex)
        tai = asyncio.create_task(p1.tai_anh(file_id))
        lau_tai, lan_tai = await goi_lien_tuc(tai)
        print(f"\n  gọi số lâu nhất: khi gửi ảnh {lau_gui*1000:.0f} ms ({lan_gui} lượt), "
              f"khi tải ảnh {lau_tai*1000:.0f} ms ({lan_tai} lượt)")
        self.assertGreater(lan_gui, 2)
        self.assertGreater(lan_tai, 2)
        self.assertLess(max(lau_gui, lau_tai), 0.5)
        ten, ve = tai.result()
        self.assertEqual((ten, ve == anh), ("nội soi.JPG", True))
        luu = list(Path(self.kho).iterdir())
        self.assertEqual([p.suffix for p in luu], [".jpg"])
        self.assertEqual(hashlib.sha256(luu[0].read_bytes()).hexdigest(), hashlib.sha256(anh).hexdigest())

    async def test_anh_hong_hoac_thieu_bi_tu_choi_va_khong_de_lai_rac(self):
        _, _, p3, luot = await self.dua_vao_phong_3()
        for gui_di, ma_loi in ((b"y" * 100, "HASH_MISMATCH"), (b"x" * 50, "INCOMPLETE_FILE"),
                               (b"x" * 200, "INVALID_CHUNK")):
            ma = uuid.uuid4()
            await p3.goi("FILE_UPLOAD_START", {
                "transferId": ma.hex, "visitId": luot, "resultType": "ENDOSCOPY", "fileName": "..\\..\\a.jpg", "fileSize": 100,
                "sha256": hashlib.sha256(b"x" * 100).hexdigest()})
            p3._writer.write(gt.khung_manh(ma, 0, gui_di))
            with self.assertRaises(BiTuChoi) as e:
                await p3.goi("FILE_UPLOAD_END", {"transferId": ma.hex})
            self.assertEqual(e.exception.ma_loi, ma_loi)
        # Ảnh nguyên vẹn nhưng không thuộc về ai đang ở trong phòng.
        with self.assertRaises(BiTuChoi) as e:
            await p3.gui_anh("999", "a.jpg", b"anh")
        self.assertEqual(e.exception.ma_loi, "VISIT_NOT_FOUND")
        self.assertEqual(list(Path(self.kho).iterdir()), [])

    async def test_mat_mang_khi_dang_gui_anh(self):
        a = await self.mo("ROOM3")
        await a.goi("FILE_UPLOAD_START", {
            "transferId": uuid.uuid4().hex, "fileName": "a.jpg", "fileSize": 9, "sha256": "0" * 64})
        a.dong()
        for _ in range(50):
            if not list(Path(self.kho).iterdir()):
                break
            await asyncio.sleep(0.02)
        self.assertEqual(list(Path(self.kho).iterdir()), [])

    async def test_client_khong_doc_khong_lam_cham_nguoi_khac(self):
        tn, _, p3, luot = await self.dua_vao_phong_3()
        fid = (await p3.gui_anh(luot, "a.bin", os.urandom(20 * 1024 * 1024)))["fileId"]
        r, w = await asyncio.open_connection("127.0.0.1", self.cong, limit=1024)
        for lenh, dl in (("AUTH_STATION", {"role": "ROOM1"}), ("FILE_DOWNLOAD_REQUEST", {"fileId": fid})):
            w.write(gt.khung_json({"correlationId": uuid.uuid4().hex, "action": lenh, "data": dl}))
        await asyncio.sleep(0.3)            # không đọc gì: bộ đệm TCP đầy
        t = time.monotonic()
        for i in range(30):
            await tn.goi("REGISTER_PATIENT", nguoi(f"BN {i}"), uuid.uuid4().hex)
        self.assertLess(time.monotonic() - t, 2)
        w.transport.abort()


if __name__ == "__main__":
    unittest.main()
