"""Máy chủ phòng khám: nhận nhiều client, chuyển lệnh, đẩy hàng chờ, truyền tệp.

    python may_chu.py --nghiep-vu nghiep_vu_gia

Chuỗi kết nối PostgreSQL lấy từ biến môi trường PHONGKHAM_DSN hoặc --dsn.
"""
import argparse
import asyncio
import importlib
import itertools
import json
import logging
import os
import sys
import uuid
from collections import deque
from concurrent.futures import ThreadPoolExecutor

import psycopg

import giao_thuc as gt
from co_so_du_lieu import CoSoDuLieu
from hop_dong import PHONG_1, PHONG_2, PHONG_3, VAI_TRO, KetQua, tu_choi
from tep_tin import KhoTep, LoiTep, TepDangNhan

log = logging.getLogger("may_chu")

QUYEN_GUI_ANH = {PHONG_2, PHONG_3}
QUYEN_TAI_ANH = {PHONG_1, PHONG_2, PHONG_3}
TOI_DA_TIN_CHO_GUI = 1000


class KetNoi:
    """Một client. Tin JSON luôn được gửi trước mảnh tệp."""

    def __init__(self, reader, writer):
        self.reader = reader
        self.writer = writer
        self.dia_chi = writer.get_extra_info("peername")
        self.vai_tro: str | None = None
        self.dang_nhan: dict[int, TepDangNhan] = {}
        self.viec_tai: set[asyncio.Task] = set()
        self.ma_truyen = itertools.count(1)
        self._tin = deque()
        self._hang_cho: bytes | None = None     # chỉ giữ bản mới nhất
        self._manh = deque()
        self._cho_trong_manh = asyncio.Semaphore(4)
        self._co_viec = asyncio.Event()
        # Bộ đệm nhỏ, để tin mới không phải xếp sau hàng MB ảnh đã đệm sẵn.
        writer.transport.set_write_buffer_limits(high=gt.KICH_THUOC_MANH)

    def gui(self, tin: dict) -> None:
        if len(self._tin) >= TOI_DA_TIN_CHO_GUI:
            log.warning("%s không nhận tin, đóng kết nối", self.dia_chi)
            self.dong()
            return
        self._tin.append(gt.khung_json(tin))
        self._co_viec.set()

    def gui_hang_cho(self, khung: bytes) -> None:
        self._hang_cho = khung
        self._co_viec.set()

    async def gui_manh(self, khung: bytes) -> None:
        await self._cho_trong_manh.acquire()
        self._manh.append(khung)
        self._co_viec.set()

    async def vong_gui(self) -> None:
        try:
            while True:
                if self._tin:
                    khung = self._tin.popleft()
                elif self._hang_cho is not None:
                    khung, self._hang_cho = self._hang_cho, None
                elif self._manh:
                    khung = self._manh.popleft()
                    self._cho_trong_manh.release()
                else:
                    self._co_viec.clear()
                    await self._co_viec.wait()
                    continue
                self.writer.write(khung)
                await self.writer.drain()
        except (ConnectionError, OSError):
            self.dong()

    def dong(self) -> None:
        # abort: không chờ gửi nốt cho một client có thể đã rút dây mạng.
        self.writer.transport.abort()


class MayChu:
    def __init__(self, dsn, nghiep_vu, thu_muc_tep, im_lang_toi_da=15.0, tre_tra_loi=0.0):
        self.nghiep_vu = nghiep_vu
        self.csdl = CoSoDuLieu(dsn, nghiep_vu)
        self.kho = KhoTep(thu_muc_tep)
        self.im_lang_toi_da = im_lang_toi_da
        self.tre_tra_loi = tre_tra_loi
        self.ket_noi: set[KetNoi] = set()
        self._phien_ban_da_gui = -1
        # Đúng một luồng: các lệnh chạy lần lượt nên không thể cấp trùng số.
        self._luong_csdl = ThreadPoolExecutor(1, "csdl")
        # Luồng riêng cho đĩa: ghi ảnh nặng không chặn lệnh gọi số.
        self._luong_tep = ThreadPoolExecutor(2, "tep")

    def _csdl(self, ham, *tham_so):
        return asyncio.get_running_loop().run_in_executor(self._luong_csdl, ham, *tham_so)

    def _dia(self, ham, *tham_so):
        return asyncio.get_running_loop().run_in_executor(self._luong_tep, ham, *tham_so)

    async def chay(self, dia_chi: str, cong: int) -> None:
        await self._csdl(self.csdl.khoi_tao)
        may_chu = await asyncio.start_server(self._phuc_vu, dia_chi, cong)
        log.info("Đang nghe %s:%d", dia_chi, may_chu.sockets[0].getsockname()[1])
        async with may_chu:
            await may_chu.serve_forever()

    # ---- vòng đời một kết nối ----

    async def _phuc_vu(self, reader, writer) -> None:
        kn = KetNoi(reader, writer)
        viec_gui = asyncio.create_task(kn.vong_gui())
        log.info("%s kết nối", kn.dia_chi)
        try:
            while True:
                loai, payload = await asyncio.wait_for(gt.doc_khung(reader), self.im_lang_toi_da)
                if loai == gt.LOAI_MANH:
                    await self._nhan_manh(kn, payload)
                else:
                    await self._nhan_json(kn, payload)
        except asyncio.TimeoutError:
            log.info("%s im lặng quá %.0f giây", kn.dia_chi, self.im_lang_toi_da)
        except (asyncio.IncompleteReadError, ConnectionError, OSError):
            pass
        except gt.LoiGiaoThuc as e:
            log.warning("%s sai giao thức: %s", kn.dia_chi, e)
        finally:
            self.ket_noi.discard(kn)
            viec_gui.cancel()
            for viec in kn.viec_tai:
                viec.cancel()
            kn.dong()
            for tep in kn.dang_nhan.values():
                await self._dia(tep.huy)
            log.info("%s (%s) ngắt kết nối", kn.dia_chi, kn.vai_tro)

    async def _nhan_json(self, kn: KetNoi, payload: bytes) -> None:
        ma = None
        try:
            tin = json.loads(payload)
            ma, lenh, du_lieu = tin["id"], tin["cmd"], tin.get("data") or {}
            ma = str(uuid.UUID(ma))
            if not isinstance(lenh, str) or not isinstance(du_lieu, dict):
                raise TypeError
        except (ValueError, KeyError, TypeError, AttributeError):
            kq = tu_choi("TIN_SAI_DINH_DANG", "Cần có id (UUID), cmd (chuỗi) và data (object)")
        else:
            try:
                kq = await self._chuyen_lenh(kn, ma, lenh, du_lieu)
            except LoiTep as e:
                kq = tu_choi(e.ma_loi, e.ly_do)
            except Exception:
                log.exception("Lỗi khi xử lý %s từ %s", lenh, kn.dia_chi)
                kq = tu_choi("LOI_HE_THONG", "Server gặp lỗi, hãy gửi lại với cùng mã yêu cầu")
        if kq is not None:
            self._tra_loi(kn, ma, kq)

    @staticmethod
    def _tra_loi(kn: KetNoi, ma: str | None, kq: KetQua) -> None:
        tin = {"kind": "res", "id": ma, "ok": kq.thanh_cong}
        if kq.thanh_cong:
            tin["data"] = kq.du_lieu or {}
        else:
            tin["error"] = {"code": kq.ma_loi, "message": kq.ly_do}
        try:
            kn.gui(tin)
        except ValueError:
            log.error("Câu trả lời quá lớn cho %s", kn.dia_chi)
            kn.gui({"kind": "res", "id": ma, "ok": False, "error": {
                "code": "TRA_LOI_QUA_LON", "message": "Kết quả vượt 1 MB, hãy thu hẹp yêu cầu"}})

    # ---- chuyển lệnh ----

    async def _chuyen_lenh(self, kn, ma, lenh, dl) -> KetQua | None:
        if lenh == "PING":
            return KetQua(True)
        if lenh == "HELLO":
            return await self._hello(kn, ma, dl)
        if kn.vai_tro is None:
            return tu_choi("CHUA_HELLO", "Phải gửi HELLO trước")
        if lenh == "LAY_HANG_CHO":
            return KetQua(True, du_lieu=await self._csdl(self.csdl.hang_cho))
        if lenh in ("GUI_ANH_BAT_DAU", "GUI_ANH_KET_THUC"):
            if kn.vai_tro not in QUYEN_GUI_ANH:
                return self._sai_quyen(kn, lenh)
            return await (self._bat_dau_nhan if lenh == "GUI_ANH_BAT_DAU" else self._ket_thuc_nhan)(kn, ma, dl)
        if lenh == "TAI_ANH":
            if kn.vai_tro not in QUYEN_TAI_ANH:
                return self._sai_quyen(kn, lenh)
            return await self._tai_anh(kn, ma, dl)

        if lenh in self.nghiep_vu.LENH_DOC:
            if kn.vai_tro not in self.nghiep_vu.LENH_DOC[lenh]:
                return self._sai_quyen(kn, lenh)
            return await self._csdl(self.csdl.doc, kn.vai_tro, lenh, dl)
        if lenh in self.nghiep_vu.LENH_GHI:
            if kn.vai_tro not in self.nghiep_vu.LENH_GHI[lenh]:
                return self._sai_quyen(kn, lenh)
            kq, hang_cho = await self._csdl(self.csdl.ghi, ma, kn.vai_tro, lenh, dl)
            if hang_cho:
                self._phat_hang_cho(hang_cho)
            if self.tre_tra_loi and lenh == "DANG_KY":
                await asyncio.sleep(self.tre_tra_loi)
            return kq
        return tu_choi("LENH_KHONG_TON_TAI", f"Server không có lệnh {lenh}")

    @staticmethod
    def _sai_quyen(kn, lenh) -> KetQua:
        return tu_choi("KHONG_CO_QUYEN", f"Vai trò {kn.vai_tro} không được dùng lệnh {lenh}")

    async def _hello(self, kn, ma, dl) -> KetQua | None:
        if dl.get("vai_tro") not in VAI_TRO:
            return tu_choi("VAI_TRO_SAI", f"vai_tro phải là một trong: {', '.join(sorted(VAI_TRO))}")
        if dl.get("phien_ban") != gt.PHIEN_BAN:
            return tu_choi("PHIEN_BAN_SAI", f"Server dùng giao thức phiên bản {gt.PHIEN_BAN}")
        kn.vai_tro = dl["vai_tro"]
        # Vào danh sách nhận trước khi đọc, để không lỡ thay đổi xảy ra ở giữa.
        self.ket_noi.add(kn)
        hang_cho = await self._csdl(self.csdl.hang_cho)
        log.info("%s là %s", kn.dia_chi, kn.vai_tro)
        return KetQua(True, du_lieu=hang_cho)

    def _phat_hang_cho(self, hang_cho: dict) -> None:
        if hang_cho["phien_ban"] <= self._phien_ban_da_gui:
            return
        self._phien_ban_da_gui = hang_cho["phien_ban"]
        try:
            khung = gt.khung_json({"kind": "event", "cmd": "HANG_CHO", "data": hang_cho})
        except ValueError:
            log.error("Hàng chờ vượt 1 MB, không gửi được")
            return
        for kn in self.ket_noi:
            kn.gui_hang_cho(khung)

    # ---- ảnh ----

    async def _bat_dau_nhan(self, kn, ma, dl) -> KetQua:
        if len(kn.dang_nhan) >= 4:
            return tu_choi("QUA_NHIEU_TEP", "Chỉ được gửi tối đa 4 tệp cùng lúc")
        tep = await self._dia(TepDangNhan, self.kho, dl.get("ten_tep"), dl.get("kich_thuoc"), dl.get("sha256"))
        ma_truyen = next(kn.ma_truyen)
        kn.dang_nhan[ma_truyen] = tep
        return KetQua(True, du_lieu={"transfer_id": ma_truyen, "kich_thuoc_manh": gt.KICH_THUOC_MANH})

    async def _nhan_manh(self, kn, payload) -> None:
        ma_truyen, offset, du_lieu = gt.tach_manh(payload)
        tep = kn.dang_nhan.get(ma_truyen)
        if tep:
            await self._dia(tep.them_manh, offset, du_lieu)

    async def _ket_thuc_nhan(self, kn, ma, dl) -> KetQua:
        tep = kn.dang_nhan.pop(dl.get("transfer_id"), None)
        if tep:
            await self._dia(tep.hoan_tat)

        def luu(conn):
            if tep is None:
                return tu_choi("KHONG_CO_TEP", "Không có lần gửi này, hãy gửi lại từ GUI_ANH_BAT_DAU")
            conn.execute(
                "INSERT INTO tep (file_id, ten_goc, duong_dan, kich_thuoc, sha256) VALUES (%s, %s, %s, %s, %s)",
                (tep.file_id, tep.ten_goc, tep.ten_luu, tep.kich_thuoc, tep.sha256))
            return KetQua(True, du_lieu={"file_id": tep.file_id, "sha256": tep.sha256})

        # Đi qua ghi() để gửi lại lệnh này sau khi mất mạng vẫn nhận đúng file_id cũ.
        kq, _ = await self._csdl(self.csdl.ghi, ma, kn.vai_tro, "GUI_ANH_KET_THUC", dl, luu)
        return kq

    async def _tai_anh(self, kn, ma, dl) -> KetQua | None:
        try:
            file_id = str(uuid.UUID(dl.get("file_id")))
        except (ValueError, TypeError, AttributeError):
            return tu_choi("FILE_ID_SAI", "file_id phải là UUID")
        dong = await self._csdl(self.csdl.tim_tep, file_id)
        if dong is None:
            return tu_choi("KHONG_CO_TEP", "Không tìm thấy tệp")
        try:
            f = await self._dia(open, self.kho.duong_dan(dong["duong_dan"]), "rb")
        except OSError:
            log.exception("Không mở được tệp %s", file_id)
            return tu_choi("MAT_TEP", "CSDL có tệp này nhưng không đọc được trên đĩa")
        ma_truyen = next(kn.ma_truyen)
        self._tra_loi(kn, ma, KetQua(True, du_lieu={
            "transfer_id": ma_truyen, "file_id": file_id, "ten_tep": dong["ten_goc"],
            "kich_thuoc": dong["kich_thuoc"], "sha256": dong["sha256"]}))
        viec = asyncio.create_task(self._day_tep(kn, ma_truyen, f))
        kn.viec_tai.add(viec)
        viec.add_done_callback(kn.viec_tai.discard)
        return None

    async def _day_tep(self, kn, ma_truyen, f) -> None:
        try:
            offset = 0
            while du_lieu := await self._dia(f.read, gt.KICH_THUOC_MANH):
                await kn.gui_manh(gt.khung_manh(ma_truyen, offset, du_lieu))
                offset += len(du_lieu)
        except OSError:
            log.exception("Lỗi đọc tệp khi đang gửi")
            kn.dong()
        finally:
            f.close()


def main() -> None:
    for luong in (sys.stdout, sys.stderr):
        luong.reconfigure(encoding="utf-8")     # console Windows mặc định không phải UTF-8
    p = argparse.ArgumentParser(description="Máy chủ phòng khám tai mũi họng")
    p.add_argument("--dia-chi", default="0.0.0.0")
    p.add_argument("--cong", type=int, default=9000)
    p.add_argument("--dsn", default=os.environ.get("PHONGKHAM_DSN"))
    p.add_argument("--nghiep-vu", default="nghiep_vu", help="tên module phần B")
    p.add_argument("--thu-muc-tep", default="uploads")
    p.add_argument("--im-lang-toi-da", type=float, default=15.0)
    p.add_argument("--tre-tra-loi", type=float, default=0.0,
                   help="demo D5: giữ câu trả lời DANG_KY thêm N giây sau khi đã commit, để kịp ngắt mạng")
    a = p.parse_args()
    logging.basicConfig(level=logging.INFO, format="%(asctime)s %(levelname)s %(name)s: %(message)s")
    if not a.dsn:
        p.error("Thiếu chuỗi kết nối: đặt PHONGKHAM_DSN hoặc dùng --dsn")
    try:
        nghiep_vu = importlib.import_module(a.nghiep_vu)
    except ModuleNotFoundError as e:
        if e.name != a.nghiep_vu:
            raise
        p.error(f"Chưa có module {a.nghiep_vu}.py. Dùng bản giả: --nghiep-vu nghiep_vu_gia")
    may_chu = MayChu(a.dsn, nghiep_vu, a.thu_muc_tep, a.im_lang_toi_da, a.tre_tra_loi)
    try:
        asyncio.run(may_chu.chay(a.dia_chi, a.cong))
    except KeyboardInterrupt:
        pass
    except psycopg.OperationalError as e:
        sys.exit(f"Không kết nối được PostgreSQL: {e}")


if __name__ == "__main__":
    main()
