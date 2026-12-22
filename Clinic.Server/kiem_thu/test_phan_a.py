"""Kiểm thử phần A với server thật (tiến trình riêng) và PostgreSQL thật.

    python -m unittest discover -s kiem_thu -v

Mặc định tự bật PostgreSQL tạm. Đặt PHONGKHAM_DSN_TEST để dùng CSDL khác
(CẢNH BÁO: các bảng trong CSDL đó sẽ bị xóa).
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
from types import SimpleNamespace

import psycopg

GOC = Path(__file__).resolve().parent.parent
sys.path[:0] = [str(GOC), str(GOC / "cong_cu")]
import giao_thuc as gt  # noqa: E402
from client_thu import BiTuChoi, Client  # noqa: E402
from co_so_du_lieu import CoSoDuLieu  # noqa: E402
from hop_dong import KetQua  # noqa: E402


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
    global DSN, _pg, _tam
    _tam = tempfile.TemporaryDirectory()
    _pg = None
    DSN = os.environ.get("PHONGKHAM_DSN_TEST")
    if not DSN:
        import pg_tam
        cong = cong_trong()
        _pg = pg_tam.bat(Path(_tam.name) / "pg", cong)
        DSN = pg_tam.tao_dsn(cong)
        cho_cong(cong)
        for _ in range(50):
            try:
                psycopg.connect(DSN).close()
                break
            except psycopg.OperationalError:
                time.sleep(0.1)


def tearDownModule():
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
        sql("DROP TABLE IF EXISTS yeu_cau_da_xu_ly, tep, phien_ban_hang_cho, gia_luot CASCADE;"
            "DROP SEQUENCE IF EXISTS gia_vao_hang")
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
             "--nghiep-vu", "nghiep_vu_gia", "--thu-muc-tep", self.kho, "--im-lang-toi-da", "7", *them],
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
        ma = [str(uuid.uuid4()) for _ in range(3)]
        tin = b"".join(gt.khung_json({"kind": "req", "id": m, "cmd": "PING", "data": {}}) for m in ma)
        w.write(tin)                        # ba khung dính nhau
        for i in range(0, len(tin), 7):     # rồi cắt vụn 7 byte một
            w.write(tin[i:i + 7])
            await w.drain()
            await asyncio.sleep(0.001)
        nhan = [json.loads((await asyncio.wait_for(gt.doc_khung(r), 5))[1])["id"] for _ in range(6)]
        self.assertEqual(nhan, ma * 2)
        w.close()

    async def test_khung_sai_chi_dong_ket_noi_do(self):
        tot = await self.mo("tiep_nhan")
        for xau in (gt.DAU_KHUNG.pack(2**32 - 1, 1), b"GET / HTTP/1.1\r\n\r\n"):
            r, w = await asyncio.open_connection("127.0.0.1", self.cong)
            w.write(xau)
            try:
                self.assertEqual(await asyncio.wait_for(r.read(), 5), b"")
            except ConnectionResetError:
                pass
            w.close()
        self.assertTrue(await tot.goi("DANG_KY", {"ho_ten": "A"}))

    async def test_json_sai_van_giu_ket_noi(self):
        r, w = await asyncio.open_connection("127.0.0.1", self.cong)
        for xau in (b"{hong", b"[]", b'{"id":"khong-phai-uuid","cmd":"PING"}', b'{"id":5,"cmd":"PING"}', b"\xff"):
            w.write(gt.dong_khung(gt.LOAI_JSON, xau))
            tin = json.loads((await asyncio.wait_for(gt.doc_khung(r), 5))[1])
            self.assertEqual(tin["error"]["code"], "TIN_SAI_DINH_DANG", xau)
        w.close()

    async def test_tu_choi_kem_ly_do(self):
        p1, tn = await self.mo("phong1"), await self.mo("tiep_nhan")
        for c, lenh, dl, ma_loi in (
                (p1, "DANG_KY", {"ho_ten": "A"}, "KHONG_CO_QUYEN"),
                (tn, "GUI_ANH_BAT_DAU", {}, "KHONG_CO_QUYEN"),
                (tn, "LENH_LA", {}, "LENH_KHONG_TON_TAI"),
                (tn, "DANG_KY", {}, "THIEU_HO_TEN"),
                (p1, "GOI_SO", {}, "HANG_CHO_TRONG")):
            with self.assertRaises(BiTuChoi) as e:
                await c.goi(lenh, dl)
            self.assertEqual(e.exception.ma_loi, ma_loi)

    # ---- D5 ----

    async def test_d5_mat_mang_truoc_khi_nhan_tra_loi(self):
        self.giet()
        self.bat("--tre-tra-loi", "1")
        ma, dl = str(uuid.uuid4()), {"ho_ten": "Bệnh nhân bấm ba lần"}
        a = await self.mo("tiep_nhan")
        a.gui("DANG_KY", dl, ma)
        for _ in range(100):                # chờ server commit rồi mới ngắt
            if sql("SELECT count(*) FROM gia_luot")[0][0]:
                break
            await asyncio.sleep(0.005)
        self.assertFalse(a._writer.is_closing())
        a.dong()
        b = await self.mo("tiep_nhan")
        so = {(await b.goi("DANG_KY", dl, ma))["so_thu_tu"] for _ in range(3)}
        self.assertEqual(so, {"V001"})
        self.assertEqual(sql("SELECT count(*) FROM gia_luot")[0][0], 1)

    async def test_d5_hai_quay_20_nguoi_giet_server_giua_chung(self):
        q1, q2 = await self.mo("tiep_nhan"), await self.mo("tiep_nhan")
        giet_giua_chung = 0
        for vong in range(6):
            truoc = sql("SELECT count(*) FROM gia_luot")[0][0]
            viec = [asyncio.create_task(c.goi_chac_chan("DANG_KY", {"ho_ten": f"BN {vong}-{i}"}))
                    for c in (q1, q2) for i in range(10)]
            while sum(v.done() for v in viec) < 1 + vong * 2:
                await asyncio.sleep(0)
            self.giet()
            giua = sql("SELECT count(*) FROM gia_luot")[0][0] - truoc
            giet_giua_chung += 0 < giua < 20
            await asyncio.to_thread(self.bat)
            kq = await asyncio.wait_for(asyncio.gather(*viec), 20)
            self.assertEqual(sql("SELECT count(*) FROM gia_luot")[0][0], truoc + 20)
            self.assertEqual(len({k["so_thu_tu"] for k in kq}), 20)
        self.assertGreater(giet_giua_chung, 0, "Chưa lần nào giết đúng lúc đang ghi dở")

    async def test_goi_so_gui_lai_khong_nhay_nguoi(self):
        tn, p1 = await self.mo("tiep_nhan"), await self.mo("phong1")
        for t in "AB":
            await tn.goi("DANG_KY", {"ho_ten": t})
        ma = str(uuid.uuid4())
        self.assertEqual(await p1.goi("GOI_SO", {}, ma), await p1.goi("GOI_SO", {}, ma))
        self.assertEqual(sql("SELECT count(*) FROM gia_luot WHERE trang_thai='CHO_P1'")[0][0], 1)

    async def test_request_id_dung_cho_lenh_khac_bi_tu_choi(self):
        tn, ma = await self.mo("tiep_nhan"), str(uuid.uuid4())
        await tn.goi("DANG_KY", {"ho_ten": "A"}, ma)
        with self.assertRaises(BiTuChoi) as e:
            await tn.goi("DANG_KY", {"ho_ten": "B"}, ma)
        self.assertEqual(e.exception.ma_loi, "REQUEST_ID_DUNG_LAI")

    # ---- D4 ----

    async def test_d4_tat_cung_giu_nguyen_hang_cho(self):
        c = {v: await self.mo(v) for v in ("tiep_nhan", "phong1", "phong2", "phong3", "quay_thuoc")}
        for i in range(20):
            await c["tiep_nhan"].goi("DANG_KY", {"ho_ten": f"BN {i}"})
        p1 = c["phong1"]
        for loai in ["do_thinh_luc"] * 4 + ["noi_soi"] * 3 + [None] * 3:
            luot = (await p1.goi("GOI_SO"))["luot_id"]
            if loai:
                await p1.goi("CHI_DINH", {"luot_id": luot, "loai": loai})
            else:
                await p1.goi("RA_TOA", {"luot_id": luot})
        for p in ("phong2", "phong3"):
            for _ in range(2):
                await c[p].goi("HOAN_THANH", {"luot_id": (await c[p].goi("GOI_SO"))["luot_id"]})
        for p in ("phong1", "phong2"):
            await c[p].goi("GOI_SO")
        truoc = await p1.goi("LAY_HANG_CHO")
        self.assertGreaterEqual(sum(bool(v) for v in truoc["hang_cho"].values()), 5)
        self.giet()
        self.bat()
        for x in c.values():
            await x.noi_lai()
            self.assertEqual(x.hang_cho, truoc)

    # ---- broadcast, heartbeat ----

    async def test_moi_man_hinh_nhan_hang_cho_moi(self):
        c = [await self.mo(v) for v in ("tiep_nhan", "phong1", "phong2", "phong3", "quay_thuoc")]
        for i in range(30):
            await c[0].goi("DANG_KY", {"ho_ten": f"BN {i}"})
        await asyncio.sleep(0.3)
        for x in c:
            self.assertEqual(len(x.hang_cho["hang_cho"]["CHO_P1"]), 30)

    async def test_client_im_lang_bi_ngat_con_client_ping_thi_khong(self):
        song = await self.mo("phong1")
        r, w = await asyncio.open_connection("127.0.0.1", self.cong)
        bat_dau = time.monotonic()
        try:
            await asyncio.wait_for(r.read(), 12)
        except ConnectionResetError:
            pass
        self.assertGreater(time.monotonic() - bat_dau, 6)
        await asyncio.sleep(1.5)
        await song.goi("LAY_HANG_CHO")
        w.close()

    # ---- D6 ----

    async def test_d6_anh_nang_khong_chan_goi_so(self):
        p1, p3, tn = await self.mo("phong1"), await self.mo("phong3"), await self.mo("tiep_nhan")
        for i in range(60):
            await tn.goi("DANG_KY", {"ho_ten": f"BN {i}"})
        anh = os.urandom(40 * 1024 * 1024 + 123)
        file_id = None

        async def goi_lien_tuc(viec):
            lau_nhat = so_lan = 0
            while not viec.done():
                t = time.monotonic()
                luot = (await p1.goi("GOI_SO"))["luot_id"]
                await p1.goi("RA_TOA", {"luot_id": luot})
                lau_nhat, so_lan = max(lau_nhat, time.monotonic() - t), so_lan + 1
                await asyncio.sleep(0.01)
            return lau_nhat, so_lan

        gui = asyncio.create_task(p3.gui_anh("nội soi.JPG", anh))
        lau_gui, lan_gui = await goi_lien_tuc(gui)
        file_id = gui.result()["file_id"]
        # Khó hơn: phòng 1 tự tải ảnh trên chính kết nối đang gọi số.
        for i in range(60):
            await tn.goi("DANG_KY", {"ho_ten": f"BN2 {i}"})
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
        p3 = await self.mo("phong3")
        for gui_di, ma_loi in ((b"y" * 100, "MA_BAM_KHONG_KHOP"), (b"x" * 50, "THIEU_DU_LIEU"),
                               (b"x" * 200, "MANH_SAI")):
            d = await p3.goi("GUI_ANH_BAT_DAU", {
                "ten_tep": "..\\..\\a.jpg", "kich_thuoc": 100, "sha256": hashlib.sha256(b"x" * 100).hexdigest()})
            p3._writer.write(gt.khung_manh(d["transfer_id"], 0, gui_di))
            with self.assertRaises(BiTuChoi) as e:
                await p3.goi("GUI_ANH_KET_THUC", {"transfer_id": d["transfer_id"]})
            self.assertEqual(e.exception.ma_loi, ma_loi)
        self.assertEqual(list(Path(self.kho).iterdir()), [])

    async def test_mat_mang_khi_dang_gui_anh_va_gui_lai_ket_thuc(self):
        a = await self.mo("phong3")
        await a.goi("GUI_ANH_BAT_DAU", {"ten_tep": "a.jpg", "kich_thuoc": 9, "sha256": "0" * 64})
        a.dong()
        for _ in range(50):
            if not list(Path(self.kho).iterdir()):
                break
            await asyncio.sleep(0.02)
        self.assertEqual(list(Path(self.kho).iterdir()), [])
        # Kết thúc thành công nhưng mất câu trả lời: kết nối mới, cùng mã, cùng file_id.
        b, nd, ma = await self.mo("phong3"), b"anh", str(uuid.uuid4())
        d = await b.goi("GUI_ANH_BAT_DAU", {
            "ten_tep": "a.jpg", "kich_thuoc": 3, "sha256": hashlib.sha256(nd).hexdigest()})
        b._writer.write(gt.khung_manh(d["transfer_id"], 0, nd))
        kt = {"transfer_id": d["transfer_id"]}
        lan1 = await b.goi("GUI_ANH_KET_THUC", kt, ma)
        lan2 = await (await self.mo("phong3")).goi("GUI_ANH_KET_THUC", kt, ma)
        self.assertEqual(lan1, lan2)

    async def test_client_khong_doc_khong_lam_cham_nguoi_khac(self):
        tn, p3 = await self.mo("tiep_nhan"), await self.mo("phong3")
        fid = (await p3.gui_anh("a.bin", os.urandom(20 * 1024 * 1024)))["file_id"]
        r, w = await asyncio.open_connection("127.0.0.1", self.cong, limit=1024)
        for lenh, dl in (("HELLO", {"vai_tro": "phong1", "phien_ban": 1}), ("TAI_ANH", {"file_id": fid})):
            w.write(gt.khung_json({"kind": "req", "id": str(uuid.uuid4()), "cmd": lenh, "data": dl}))
        await asyncio.sleep(0.3)            # không đọc gì: bộ đệm TCP đầy
        t = time.monotonic()
        for i in range(30):
            await tn.goi("DANG_KY", {"ho_ten": f"BN {i}"})
        self.assertLess(time.monotonic() - t, 2)
        w.transport.abort()


class TestTransaction(unittest.TestCase):
    """Gọi thẳng CoSoDuLieu với một phần B cố tình làm sai."""

    def setUp(self):
        sql("DROP TABLE IF EXISTS yeu_cau_da_xu_ly, tep, phien_ban_hang_cho, thu CASCADE")
        self.kieu = "tot"

        def xu_ly(conn, vai_tro, lenh, dl):
            conn.execute("INSERT INTO thu VALUES (1)")
            if self.kieu == "tu_choi":
                return KetQua(False, ma_loi="X", ly_do="y")
            if self.kieu == "loi":
                raise RuntimeError("B hỏng")
            return KetQua(True, du_lieu={"a": 1}, hang_cho_thay_doi=True)

        self.db = CoSoDuLieu(DSN, SimpleNamespace(
            khoi_tao=lambda c: c.execute("CREATE TABLE IF NOT EXISTS thu (x int)"),
            xu_ly=xu_ly, lay_hang_cho=lambda c: {}))
        self.db.khoi_tao()

    def tearDown(self):
        self.db._conn.close()

    def dem(self):
        return sql("SELECT (SELECT count(*) FROM thu), (SELECT count(*) FROM yeu_cau_da_xu_ly)")[0]

    def test_tu_choi_hoac_loi_thi_rollback_va_gui_lai_duoc(self):
        ma = str(uuid.uuid4())
        self.kieu = "tu_choi"
        self.assertEqual(self.db.ghi(ma, "phong1", "L", {})[0].ma_loi, "X")
        self.kieu = "loi"
        with self.assertRaises(RuntimeError):
            self.db.ghi(ma, "phong1", "L", {})
        self.assertEqual(self.dem(), (0, 0))
        self.kieu = "tot"
        self.assertTrue(self.db.ghi(ma, "phong1", "L", {})[0].thanh_cong)
        self.assertEqual(self.dem(), (1, 1))

    def test_tu_noi_lai_postgresql(self):
        sql("SELECT pg_terminate_backend(%s)", self.db._conn.info.backend_pid)
        self.assertTrue(self.db.ghi(str(uuid.uuid4()), "phong1", "L", {})[0].thanh_cong)
        self.assertEqual(self.dem(), (1, 1))


if __name__ == "__main__":
    unittest.main()
