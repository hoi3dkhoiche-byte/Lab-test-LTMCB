"""Client thử bằng dòng lệnh, và là mẫu tham khảo cho client C#.

    python cong_cu/client_thu.py tiep_nhan            # mở phiên tương tác
    > DANG_KY {"ho_ten": "Nguyễn Văn A", "co_hen": true}
    > x10 DANG_KY {"ho_ten": "Bệnh nhân"}             # 10 lệnh, 10 mã khác nhau
    > GUI_ANH duong/dan/anh.jpg                       # phong2, phong3
    > TAI_ANH <file_id>                               # lưu vào thư mục hiện tại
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


class BiTuChoi(Exception):
    def __init__(self, loi):
        super().__init__(f"{loi['code']}: {loi['message']}")
        self.ma_loi = loi["code"]


class Client:
    def __init__(self, may, cong, vai_tro, khi_co_hang_cho=None):
        self.may, self.cong, self.vai_tro = may, cong, vai_tro
        self.khi_co_hang_cho = khi_co_hang_cho
        self.hang_cho = None
        self._cho = {}          # request_id -> Future
        self._tai = {}          # transfer_id -> asyncio.Queue
        self._writer = None
        self._viec = []

    async def noi(self):
        reader, self._writer = await asyncio.open_connection(self.may, self.cong)
        self._viec = [asyncio.create_task(self._doc(reader)), asyncio.create_task(self._ping())]
        self.hang_cho = await self.goi("HELLO", {"vai_tro": self.vai_tro, "phien_ban": gt.PHIEN_BAN})

    def dong(self):
        for v in self._viec:
            v.cancel()
        if self._writer:
            self._writer.transport.abort()
        for f in self._cho.values():
            if not f.done():
                f.set_exception(ConnectionError("Mất kết nối"))
                f.exception()       # đánh dấu đã xem, tránh cảnh báo thừa
        self._cho.clear()
        for q in self._tai.values():
            q.put_nowait(None)

    async def _doc(self, reader):
        try:
            while True:
                loai, payload = await gt.doc_khung(reader)
                if loai == gt.LOAI_MANH:
                    ma, offset, dl = gt.tach_manh(payload)
                    self._tai[ma].put_nowait((offset, dl))
                    continue
                tin = json.loads(payload)
                if tin["kind"] == "event":
                    self.hang_cho = tin["data"]
                    if self.khi_co_hang_cho:
                        self.khi_co_hang_cho(tin["data"])
                    continue
                # Tạo hàng đợi ngay tại đây: mảnh tệp có thể đến liền sau câu trả lời.
                if tin["ok"] and "ten_tep" in tin["data"]:
                    self._tai[tin["data"]["transfer_id"]] = asyncio.Queue()
                f = self._cho.pop(tin["id"], None)
                if f and not f.done():
                    f.set_result(tin)
        except (asyncio.IncompleteReadError, OSError):
            self.dong()

    async def _ping(self):
        while True:
            await asyncio.sleep(5)
            self.gui("PING", {}, str(uuid.uuid4()))

    def gui(self, lenh, du_lieu, ma):
        self._writer.write(gt.khung_json({"kind": "req", "id": ma, "cmd": lenh, "data": du_lieu}))

    async def goi(self, lenh, du_lieu=None, ma=None, cho_toi_da=10):
        """Gửi một lần, không tự gửi lại."""
        if self._writer is None or self._writer.is_closing():
            raise ConnectionError("Chưa kết nối")
        ma = ma or str(uuid.uuid4())
        f = self._cho[ma] = asyncio.get_running_loop().create_future()
        self.gui(lenh, du_lieu or {}, ma)
        tin = await asyncio.wait_for(f, cho_toi_da)
        if not tin["ok"]:
            raise BiTuChoi(tin["error"])
        return tin["data"]

    async def goi_chac_chan(self, lenh, du_lieu=None, ma=None):
        """Gửi lại tới khi có câu trả lời. request_id tạo MỘT lần, trước vòng lặp."""
        ma = ma or str(uuid.uuid4())
        while True:
            try:
                return await self.goi(lenh, du_lieu, ma)
            except (OSError, asyncio.TimeoutError):
                await asyncio.sleep(0.3)
                await self.noi_lai()

    async def noi_lai(self):
        if self._writer is not None and not self._writer.is_closing():
            return
        if getattr(self, "_dang_noi", None) is None:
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

    async def gui_anh(self, ten, noi_dung: bytes):
        dau = await self.goi("GUI_ANH_BAT_DAU", {
            "ten_tep": ten, "kich_thuoc": len(noi_dung), "sha256": hashlib.sha256(noi_dung).hexdigest()})
        n = dau["kich_thuoc_manh"]
        for i in range(0, len(noi_dung), n):
            self._writer.write(gt.khung_manh(dau["transfer_id"], i, noi_dung[i:i + n]))
            await self._writer.drain()
        return await self.goi("GUI_ANH_KET_THUC", {"transfer_id": dau["transfer_id"]})

    async def tai_anh(self, file_id):
        dau = await self.goi("TAI_ANH", {"file_id": file_id})
        q, ra = self._tai[dau["transfer_id"]], bytearray()
        while len(ra) < dau["kich_thuoc"]:
            manh = await q.get()
            if manh is None:
                raise ConnectionError("Mất kết nối khi đang tải")
            offset, dl = manh
            if offset != len(ra):
                raise gt.LoiGiaoThuc("Mảnh đến sai thứ tự")
            ra += dl
        del self._tai[dau["transfer_id"]]
        if hashlib.sha256(ra).hexdigest() != dau["sha256"]:
            raise gt.LoiGiaoThuc("Mã băm không khớp")
        return dau["ten_tep"], bytes(ra)


def in_hang_cho(dl):
    print(f"\n--- hàng chờ (phiên bản {dl['phien_ban']}) ---")
    for ten, ds in dl["hang_cho"].items():
        if ds:
            print(f"  {ten:14}", ", ".join(x.get("so_thu_tu", "?") for x in ds))


async def tuong_tac(a):
    c = Client(a.may, a.cong, a.vai_tro, in_hang_cho)
    await c.noi()
    in_hang_cho(c.hang_cho)
    while True:
        dong = (await asyncio.to_thread(input, "> ")).strip()
        if not dong:
            continue
        lan = 1
        if dong[0] == "x" and dong.split()[0][1:].isdigit():
            dau, _, dong = dong.partition(" ")
            lan = int(dau[1:])
        lenh, _, con_lai = dong.partition(" ")
        try:
            if lenh == "GUI_ANH":
                tep = Path(con_lai)
                print(await c.gui_anh(tep.name, tep.read_bytes()))
            elif lenh == "TAI_ANH":
                ten, nd = await c.tai_anh(con_lai)
                Path(f"tai_ve_{Path(ten).name}").write_bytes(nd)
                print(f"Đã lưu tai_ve_{Path(ten).name}, SHA-256 {hashlib.sha256(nd).hexdigest()}")
            else:
                dl = json.loads(con_lai or "{}")
                kq = await asyncio.gather(*(c.goi_chac_chan(lenh, dl) for _ in range(lan)))
                for x in kq:
                    print(json.dumps(x, ensure_ascii=False))
        except (BiTuChoi, OSError, ValueError, gt.LoiGiaoThuc) as e:
            print("LỖI:", e)


if __name__ == "__main__":
    for luong in (sys.stdin, sys.stdout):
        luong.reconfigure(encoding="utf-8")
    p = argparse.ArgumentParser()
    p.add_argument("vai_tro")
    p.add_argument("--may", default="127.0.0.1")
    p.add_argument("--cong", type=int, default=9000)
    try:
        asyncio.run(tuong_tac(p.parse_args()))
    except (KeyboardInterrupt, EOFError):
        pass
