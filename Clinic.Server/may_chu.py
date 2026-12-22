"""Máy chủ phòng khám: nhận nhiều client, chuyển lệnh, đẩy hàng chờ, truyền tệp.

    python may_chu.py --nghiep-vu nghiep_vu_gia

Chuỗi kết nối PostgreSQL lấy từ biến môi trường PHONGKHAM_DSN hoặc --dsn.
"""
import argparse
import asyncio
import importlib
import json
import logging
import os
import sys
import uuid
from collections import deque
from concurrent.futures import ThreadPoolExecutor
from datetime import datetime, timezone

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
        self.dang_nhan: dict[uuid.UUID, TepDangNhan] = {}
        self.viec_tai: set[asyncio.Task] = set()
        self._tin = deque()
        self._hang_cho: bytes | None = None     # chỉ giữ bản mới nhất
        self._manh = deque()
        self._cho_trong_manh = asyncio.Semaphore(4)
        self._co_viec = asyncio.Event()
        # Bộ đệm nhỏ, để tin mới không phải xếp sau hàng MB ảnh đã đệm sẵn.
        writer.transport.set_write_buffer_limits(high=gt.KICH_THUOC_MANH)

    def gui(self, tin: dict) -> None:
        self.gui_khung(gt.khung_json(tin))

    def gui_khung(self, khung: bytes) -> None:
        if len(self._tin) >= TOI_DA_TIN_CHO_GUI:
            log.warning("%s không nhận tin, đóng kết nối", self.dia_chi)
            self.dong()
            return
        self._tin.append(khung)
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
        self._lenh_tep = {
            "FILE_UPLOAD_START": (QUYEN_GUI_ANH, self._bat_dau_nhan),
            "FILE_UPLOAD_END": (QUYEN_GUI_ANH, self._ket_thuc_nhan),
            "FILE_DOWNLOAD_REQUEST": (QUYEN_TAI_ANH, self._tai_anh),
        }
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
                elif loai == gt.LOAI_PING:
                    kn.gui_khung(gt.dong_khung(gt.LOAI_PONG, b""))
                elif loai == gt.LOAI_JSON:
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
        ma = lenh = None
        try:
            tin = json.loads(payload)
            ma, lenh, dl = tin["correlationId"], tin["action"], tin.get("data") or {}
            # Client chỉ gửi idempotencyKey cho lệnh cần gửi lại; lệnh khác dùng mã của chính nó.
            khoa = str(uuid.UUID(tin.get("idempotencyKey") or ma))
            if not isinstance(lenh, str) or not isinstance(dl, dict):
                raise TypeError
        except (ValueError, KeyError, TypeError, AttributeError):
            kq = tu_choi("BAD_MESSAGE", "Cần có correlationId (GUID), action (chuỗi) và data (object)")
        else:
            try:
                kq = await self._chuyen_lenh(kn, ma, khoa, lenh, dl)
            except LoiTep as e:
                kq = tu_choi(e.ma_loi, e.ly_do)
            except Exception:
                log.exception("Lỗi khi xử lý %s từ %s", lenh, kn.dia_chi)
                kq = tu_choi("INTERNAL_ERROR", "Máy chủ gặp lỗi khi xử lý, hãy thử lại")
        if kq is not None:
            self._tra_loi(kn, ma, lenh, kq)

    @staticmethod
    def _tra_loi(kn: KetNoi, ma, lenh, kq: KetQua) -> None:
        tin = {"messageId": uuid.uuid4().hex, "correlationId": ma, "type": "response", "action": lenh or "",
               "ok": kq.thanh_cong}
        if kq.thanh_cong:
            tin["data"] = kq.du_lieu or {}
        else:
            tin["errorCode"], tin["errorMessage"] = kq.ma_loi, kq.ly_do
        try:
            kn.gui(tin)
        except ValueError:
            log.error("Câu trả lời quá lớn cho %s", kn.dia_chi)
            kn.gui({**tin, "ok": False, "data": None, "errorCode": "RESPONSE_TOO_LARGE",
                    "errorMessage": "Kết quả quá lớn, hãy thu hẹp yêu cầu"})

    # ---- chuyển lệnh ----

    async def _chuyen_lenh(self, kn, ma, khoa, lenh, dl) -> KetQua | None:
        if lenh == "AUTH_STATION":
            return self._xac_nhan_tram(kn, dl)
        if kn.vai_tro is None:
            return tu_choi("NOT_AUTHENTICATED", "Phải gửi AUTH_STATION trước")
        if lenh == "SYNC_STATE":
            return KetQua(True, du_lieu=await self._csdl(self.csdl.hang_cho))
        if lenh in self._lenh_tep:
            quyen, ham = self._lenh_tep[lenh]
            if kn.vai_tro not in quyen:
                return self._sai_quyen(kn, lenh)
            return await ham(kn, ma, dl)
        if lenh in self.nghiep_vu.LENH_DOC:
            if kn.vai_tro not in self.nghiep_vu.LENH_DOC[lenh]:
                return self._sai_quyen(kn, lenh)
            return await self._csdl(self.csdl.doc, kn.vai_tro, lenh, dl)
        if lenh in self.nghiep_vu.LENH_GHI:
            if kn.vai_tro not in self.nghiep_vu.LENH_GHI[lenh]:
                return self._sai_quyen(kn, lenh)
            kq, hang_cho = await self._csdl(self.csdl.ghi, khoa, kn.vai_tro, lenh, dl)
            if hang_cho:
                self._phat_hang_cho(hang_cho)
            if self.tre_tra_loi and lenh == "REGISTER_PATIENT":
                await asyncio.sleep(self.tre_tra_loi)
            return kq
        return tu_choi("UNKNOWN_ACTION", f"Máy chủ không có lệnh {lenh}")

    @staticmethod
    def _sai_quyen(kn, lenh) -> KetQua:
        return tu_choi("FORBIDDEN", f"Trạm {kn.vai_tro} không được dùng lệnh {lenh}")

    def _xac_nhan_tram(self, kn, dl) -> KetQua:
        if dl.get("role") not in VAI_TRO:
            return tu_choi("INVALID_ROLE", f"role phải là một trong: {', '.join(sorted(VAI_TRO))}")
        kn.vai_tro = dl["role"]
        # Nhận broadcast từ lúc này, nên không lỡ thay đổi nào trước khi SYNC_STATE xong.
        self.ket_noi.add(kn)
        log.info("%s là %s", kn.dia_chi, kn.vai_tro)
        return KetQua(True, du_lieu={"role": kn.vai_tro, "stationId": dl.get("stationId") or "",
                                     "serverTimeUtc": datetime.now(timezone.utc)})

    def _phat_hang_cho(self, hang_cho: dict) -> None:
        if hang_cho["version"] <= self._phien_ban_da_gui:
            return
        self._phien_ban_da_gui = hang_cho["version"]
        try:
            khung = gt.khung_json(_tin_push("PUSH_STATE_UPDATED", hang_cho))
        except ValueError:
            log.error("Hàng chờ quá lớn, không gửi được")
            return
        for kn in self.ket_noi:
            kn.gui_hang_cho(khung)

    # ---- ảnh ----

    async def _bat_dau_nhan(self, kn, ma, dl) -> KetQua:
        ma_truyen = _guid(dl, "transferId")
        if ma_truyen in kn.dang_nhan:
            return tu_choi("TRANSFER_EXISTS", "transferId này đang được dùng")
        if len(kn.dang_nhan) >= 4:
            return tu_choi("TOO_MANY_UPLOADS", "Chỉ được gửi tối đa 4 tệp cùng lúc")
        kn.dang_nhan[ma_truyen] = await self._dia(
            TepDangNhan, self.kho, dl.get("fileName"), dl.get("fileSize"), dl.get("sha256"))
        return KetQua(True, du_lieu={"message": "Sẵn sàng nhận tệp"})

    async def _nhan_manh(self, kn, payload) -> None:
        ma_truyen, chi_so, du_lieu = gt.tach_manh(payload)
        tep = kn.dang_nhan.get(ma_truyen)
        if tep:
            await self._dia(tep.them_manh, chi_so, du_lieu)

    async def _ket_thuc_nhan(self, kn, ma, dl) -> KetQua:
        ma_truyen = _guid(dl, "transferId")
        tep = kn.dang_nhan.pop(ma_truyen, None)
        if tep:
            await self._dia(tep.hoan_tat)

        def luu(conn):
            if tep is None:
                return tu_choi("TRANSFER_NOT_FOUND", "Không có lần gửi này, hãy gửi lại tệp từ đầu")
            conn.execute(
                "INSERT INTO tep (file_id, ten_goc, duong_dan, kich_thuoc, sha256) VALUES (%s, %s, %s, %s, %s)",
                (tep.file_id, tep.ten_goc, tep.ten_luu, tep.kich_thuoc, tep.sha256))
            return KetQua(True, du_lieu={"fileId": tep.file_id, "sha256": tep.sha256, "fileSize": tep.kich_thuoc})

        # Khóa chống trùng là transferId: gửi lại FILE_UPLOAD_END vẫn nhận đúng fileId cũ.
        kq, _ = await self._csdl(self.csdl.ghi, str(ma_truyen), kn.vai_tro, "FILE_UPLOAD_END",
                                 {"transferId": str(ma_truyen)}, luu)
        return kq

    async def _tai_anh(self, kn, ma, dl) -> KetQua | None:
        file_id = str(_guid(dl, "fileId"))
        dong = await self._csdl(self.csdl.tim_tep, file_id)
        if dong is None:
            return tu_choi("FILE_NOT_FOUND", "Không tìm thấy tệp trên máy chủ")
        try:
            f = await self._dia(open, self.kho.duong_dan(dong["duong_dan"]), "rb")
        except OSError:
            log.exception("Không mở được tệp %s", file_id)
            return tu_choi("STORAGE_ERROR", "Máy chủ không đọc được tệp này trên đĩa")
        ma_truyen = uuid.uuid4()
        self._tra_loi(kn, ma, "FILE_DOWNLOAD_REQUEST", KetQua(True, du_lieu={"message": "Bắt đầu gửi tệp"}))
        kn.gui(_tin_push("FILE_DOWNLOAD_START", {
            "transferId": ma_truyen.hex, "fileId": file_id, "fileName": dong["ten_goc"],
            "fileSize": dong["kich_thuoc"], "sha256": dong["sha256"]}))
        viec = asyncio.create_task(self._day_tep(kn, ma_truyen, f))
        kn.viec_tai.add(viec)
        viec.add_done_callback(kn.viec_tai.discard)
        return None

    async def _day_tep(self, kn, ma_truyen, f) -> None:
        try:
            so_manh = 0
            while du_lieu := await self._dia(f.read, gt.KICH_THUOC_MANH):
                await kn.gui_manh(gt.khung_manh(ma_truyen, so_manh, du_lieu))
                so_manh += 1
            # Xếp vào hàng mảnh chứ không phải hàng tin, để không vượt lên trước mảnh cuối.
            await kn.gui_manh(gt.khung_json(_tin_push(
                "FILE_DOWNLOAD_END", {"transferId": ma_truyen.hex, "totalChunks": so_manh})))
        except OSError:
            log.exception("Lỗi đọc tệp khi đang gửi")
            kn.dong()
        finally:
            f.close()


def _tin_push(action: str, du_lieu: dict) -> dict:
    return {"messageId": uuid.uuid4().hex, "type": "push", "action": action, "ok": True, "data": du_lieu}


def _guid(dl: dict, ten: str) -> uuid.UUID:
    try:
        return uuid.UUID(dl.get(ten))
    except (ValueError, TypeError, AttributeError):
        raise LoiTep("INVALID_ID", f"{ten} phải là GUID") from None


def main() -> None:
    for luong in (sys.stdout, sys.stderr):
        luong.reconfigure(encoding="utf-8")     # console Windows mặc định không phải UTF-8
    p = argparse.ArgumentParser(description="Máy chủ phòng khám tai mũi họng")
    p.add_argument("--dia-chi", default="0.0.0.0")
    p.add_argument("--cong", type=int, default=5000)
    p.add_argument("--dsn", default=os.environ.get("PHONGKHAM_DSN"))
    p.add_argument("--nghiep-vu", default="nghiep_vu", help="tên module phần B")
    p.add_argument("--thu-muc-tep", default="uploads")
    p.add_argument("--im-lang-toi-da", type=float, default=15.0)
    p.add_argument("--tre-tra-loi", type=float, default=0.0,
                   help="demo D5: giữ câu trả lời REGISTER_PATIENT thêm N giây sau khi đã commit, để kịp ngắt mạng")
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
