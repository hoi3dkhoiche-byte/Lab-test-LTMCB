"""Client thử bằng dòng lệnh, nói đúng Clinic.Protocol như client C#.

    python cong_cu/client_thu.py RECEPTION            # RECEPTION, ROOM1, ROOM2, ROOM3, PHARMACY
    > REGISTER_PATIENT {"fullName": "Nguyễn Văn A", "registrationType": "APPOINTMENT"}
    > x10 REGISTER_PATIENT {"fullName": "Bệnh nhân"}  # 10 lệnh, 10 khóa khác nhau
    > UPLOAD <visitId> duong/dan/anh.jpg              # ROOM2, ROOM3
    > DOWNLOAD <fileId>                               # lưu vào thư mục hiện tại
    > exit
"""
import argparse
import asyncio
import hashlib
import json
import sys
import uuid
from pathlib import Path

sys.path.insert(0, str(Path(__file__).resolve().parent.parent))
import giao_thuc as gt  # noqa: E402


# Lệnh đăng ký gõ tay thiếu trường nào thì lấy ở đây.
MAC_DINH_DANG_KY = {"birthYear": 1990, "gender": "Nam", "phone": "", "address": "", "registrationType": "WALK_IN"}
LOAI_KET_QUA = {"ROOM2": "AUDIOMETRY", "ROOM3": "ENDOSCOPY"}


class BiTuChoi(Exception):
    def __init__(self, tin):
        super().__init__(f"{tin['errorCode']}: {tin['errorMessage']}")
        self.ma_loi = tin["errorCode"]


class Client:
    def __init__(self, may, cong, vai_tro, khi_co_hang_cho=None):
        self.may, self.cong, self.vai_tro = may, cong, vai_tro
        self.khi_co_hang_cho = khi_co_hang_cho
        self.hang_cho = None
        self._cho = {}          # correlationId -> Future
        self._cho_tai = {}      # fileId -> Future
        self._tai = {}          # transferId -> [thông tin, bytearray, Future]
        self._writer = None
        self._viec = []
        self._dang_noi = None

    async def noi(self):
        reader, self._writer = await asyncio.open_connection(self.may, self.cong)
        self._viec = [asyncio.create_task(self._doc(reader)), asyncio.create_task(self._ping())]
        await self.goi("AUTH_STATION", {"role": self.vai_tro, "stationId": "thu"})
        self.hang_cho = await self.goi("SYNC_STATE")

    def dong(self):
        for v in self._viec:
            v.cancel()
        if self._writer:
            self._writer.transport.abort()
        for f in [*self._cho.values(), *self._cho_tai.values(), *(t[2] for t in self._tai.values())]:
            if not f.done():
                f.set_exception(ConnectionError("Mất kết nối"))
                f.exception()       # đánh dấu đã xem, tránh cảnh báo thừa
        self._cho.clear()
        self._cho_tai.clear()
        self._tai.clear()

    async def _doc(self, reader):
        try:
            while True:
                loai, payload = await gt.doc_khung(reader)
                if loai == gt.LOAI_MANH:
                    ma, chi_so, dl = gt.tach_manh(payload)
                    _, ra, _ = self._tai[ma]
                    if chi_so * gt.KICH_THUOC_MANH != len(ra):
                        raise gt.LoiGiaoThuc("Mảnh đến sai thứ tự")
                    ra += dl
                elif loai == gt.LOAI_JSON:
                    self._nhan_tin(json.loads(payload))
        except (asyncio.IncompleteReadError, OSError):
            self.dong()

    def _nhan_tin(self, tin):
        dl = tin.get("data")
        if tin["type"] == "response":
            f = self._cho.pop(tin["correlationId"], None)
            if f and not f.done():
                f.set_result(tin)
        elif tin["action"] == "PUSH_STATE_UPDATED":
            self.hang_cho = dl
            if self.khi_co_hang_cho:
                self.khi_co_hang_cho(dl)
        elif tin["action"] == "FILE_DOWNLOAD_START":
            self._tai[uuid.UUID(dl["transferId"])] = [dl, bytearray(), self._cho_tai.pop(dl["fileId"])]
        elif tin["action"] == "FILE_DOWNLOAD_END":
            dau, ra, f = self._tai.pop(uuid.UUID(dl["transferId"]))
            f.set_result((dau, bytes(ra)))

    async def _ping(self):
        while True:
            await asyncio.sleep(5)
            self._writer.write(gt.dong_khung(gt.LOAI_PING, b""))

    def gui(self, lenh, du_lieu, khoa=None):
        ma = uuid.uuid4().hex
        self._writer.write(gt.khung_json({
            "messageId": ma, "correlationId": ma, "idempotencyKey": khoa,
            "type": "request", "action": lenh, "ok": True, "data": du_lieu}))
        return ma

    async def goi(self, lenh, du_lieu=None, khoa=None, cho_toi_da=10):
        """Gửi một lần, không tự gửi lại."""
        if self._writer is None or self._writer.is_closing():
            raise ConnectionError("Chưa kết nối")
        ma = self.gui(lenh, du_lieu or {}, khoa)
        f = self._cho[ma] = asyncio.get_running_loop().create_future()
        tin = await asyncio.wait_for(f, cho_toi_da)
        if not tin["ok"]:
            raise BiTuChoi(tin)
        return tin["data"]

    async def goi_chac_chan(self, lenh, du_lieu=None, khoa=None):
        """Gửi lại tới khi có câu trả lời. Khóa tạo MỘT lần, trước vòng lặp."""
        khoa = khoa or uuid.uuid4().hex
        while True:
            try:
                return await self.goi(lenh, du_lieu, khoa)
            except (OSError, asyncio.TimeoutError):
                await asyncio.sleep(0.3)
                await self.noi_lai()

    async def noi_lai(self):
        if self._writer is not None and not self._writer.is_closing():
            return
        if self._dang_noi is None:
            self._dang_noi = asyncio.create_task(self._noi_toi_khi_duoc())
            self._dang_noi.add_done_callback(lambda _: setattr(self, "_dang_noi", None))
        await self._dang_noi

    async def _noi_toi_khi_duoc(self):
        while True:
            try:
                return await self.noi()
            except (OSError, asyncio.TimeoutError):
                self.dong()
                await asyncio.sleep(0.3)

    async def gui_anh(self, visit_id, ten, noi_dung: bytes):
        ma = uuid.uuid4()
        await self.goi("FILE_UPLOAD_START", {
            "transferId": ma.hex, "visitId": visit_id, "resultType": LOAI_KET_QUA.get(self.vai_tro), "fileName": ten, "fileSize": len(noi_dung),
            "sha256": hashlib.sha256(noi_dung).hexdigest()})
        manh = range(0, len(noi_dung), gt.KICH_THUOC_MANH)
        for i, dau in enumerate(manh):
            self._writer.write(gt.khung_manh(ma, i, noi_dung[dau:dau + gt.KICH_THUOC_MANH]))
            await self._writer.drain()
        return await self.goi("FILE_UPLOAD_END", {"transferId": ma.hex, "totalChunks": len(manh)})

    async def tai_anh(self, file_id):
        f = self._cho_tai[file_id] = asyncio.get_running_loop().create_future()
        await self.goi("FILE_DOWNLOAD_REQUEST", {"fileId": file_id})
        dau, ra = await f
        if hashlib.sha256(ra).hexdigest() != dau["sha256"]:
            raise gt.LoiGiaoThuc("Mã băm không khớp")
        return dau["fileName"], ra


def in_hang_cho(dl):
    print("\n--- hàng chờ ---")
    for ten in ("room1Queue", "room2Queue", "room3Queue", "pharmacyQueue"):
        print(f"  {ten:14}", ", ".join(f"{x['queueNumber']}({x['status']})" for x in dl[ten]))


async def tuong_tac(a):
    c = Client(a.may, a.cong, a.vai_tro, in_hang_cho)
    await c.noi()
    in_hang_cho(c.hang_cho)
    while True:
        dong = (await asyncio.to_thread(input, "> ")).strip()
        if not dong:
            continue
        if dong == "exit":
            return c.dong()
        lan = 1
        if dong[0] == "x" and dong.split()[0][1:].isdigit():
            dau, _, dong = dong.partition(" ")
            lan = int(dau[1:])
        lenh, _, con_lai = dong.partition(" ")
        try:
            if lenh == "UPLOAD":
                visit_id, _, duong_dan = con_lai.partition(" ")
                tep = Path(duong_dan)
                print(await c.gui_anh(visit_id, tep.name, tep.read_bytes()))
            elif lenh == "DOWNLOAD":
                ten, nd = await c.tai_anh(con_lai)
                Path(f"tai_ve_{Path(ten).name}").write_bytes(nd)
                print(f"Đã lưu tai_ve_{Path(ten).name}, SHA-256 {hashlib.sha256(nd).hexdigest()}")
            else:
                dl = json.loads(con_lai or "{}")
                if lenh == "REGISTER_PATIENT":
                    dl = {**MAC_DINH_DANG_KY, **dl}
                for x in await asyncio.gather(*(c.goi_chac_chan(lenh, dl) for _ in range(lan))):
                    print(json.dumps(x, ensure_ascii=False))
        except (BiTuChoi, OSError, ValueError, gt.LoiGiaoThuc) as e:
            print("LỖI:", e)


if __name__ == "__main__":
    for luong in (sys.stdin, sys.stdout):
        luong.reconfigure(encoding="utf-8")
    p = argparse.ArgumentParser()
    p.add_argument("vai_tro")
    p.add_argument("--may", default="127.0.0.1")
    p.add_argument("--cong", type=int, default=5000)
    try:
        asyncio.run(tuong_tac(p.parse_args()))
    except (KeyboardInterrupt, EOFError):
        pass
    except ConnectionRefusedError:
        sys.exit("Không nối được: máy chủ chưa chạy, hoặc sai địa chỉ/cổng.")
