"""Cửa vào duy nhất của phần logic. Phần mạng chỉ cần dùng lớp PhongKham."""
import logging
import uuid
from datetime import datetime

from psycopg.rows import dict_row
from psycopg.types.json import Jsonb
from psycopg_pool import ConnectionPool

from . import doc, ghi
from .chung import CAN_LAM_SANG, LOAI_TU_MA, PHONG, KetQua, TuChoi, doc_ma

log = logging.getLogger(__name__)

LENH_DOC = {
    "SYNC_STATE": doc.anh_chup,
    "SEARCH_PATIENT": doc.tim_benh_nhan,
    "GET_PATIENT_HISTORY": doc.ho_so,
}

LENH_GHI = {
    "REGISTER_PATIENT": ghi.dang_ky,
    "CALL_NEXT_ROOM1": lambda phien, data: ghi.goi_phong(phien, 1),
    "CALL_NEXT_ROOM2": lambda phien, data: ghi.goi_phong(phien, 2),
    "CALL_NEXT_ROOM3": lambda phien, data: ghi.goi_phong(phien, 3),
    "ORDER_AUDIOMETRY": lambda phien, data: ghi.chi_dinh(phien, data, "THINH_LUC"),
    "ORDER_ENDOSCOPY": lambda phien, data: ghi.chi_dinh(phien, data, "NOI_SOI"),
    "COMPLETE_EXAM": ghi.hoan_tat_kham,
    "SUBMIT_AUDIOMETRY": lambda phien, data: ghi.nop_ket_qua(phien, data, "THINH_LUC", "conclusion"),
    "SUBMIT_ENDOSCOPY": lambda phien, data: ghi.nop_ket_qua(phien, data, "NOI_SOI", "description"),
    "CALL_PHARMACY": ghi.goi_lay_thuoc,
    "DISPENSE_MEDICINE": ghi.phat_thuoc,
    "MARK_ABSENT": ghi.bao_vang,
    "CANCEL_VISIT": ghi.huy_luot,
}


def gio_he_thong():
    return datetime.now().astimezone()


class PhongKham:
    """Gọi được từ nhiều luồng cùng lúc. Mọi lỗi đều trả về trong KetQua, không ném ra ngoài."""

    def __init__(self, chuoi_ket_noi, dong_ho=gio_he_thong):
        self._dong_ho = dong_ho
        self._pool = ConnectionPool(
            chuoi_ket_noi, min_size=1, max_size=10, timeout=5, open=True,
            check=ConnectionPool.check_connection, kwargs={"row_factory": dict_row})

    def dong(self):
        self._pool.close()

    def xu_ly(self, action, data=None, idempotency_key=None):
        """Xử lý một lệnh của máy khách. action và data đúng như trong PROTOCOL.md."""
        data = {} if data is None else data

        def viec(conn):
            if not isinstance(data, dict):
                raise TuChoi("INVALID_DATA", "Dữ liệu gửi lên phải là một đối tượng JSON.")
            if action in LENH_DOC:
                # Mọi câu SELECT trong lệnh cùng nhìn thấy một thời điểm của CSDL.
                conn.execute("SET TRANSACTION ISOLATION LEVEL REPEATABLE READ")
                return KetQua(True, LENH_DOC[action](conn, self._dong_ho().date(), data))
            if action in LENH_GHI:
                return self._ghi(conn, action, data, idempotency_key)
            raise TuChoi("UNKNOWN_ACTION", f"Máy chủ không có lệnh {action}.")

        return self._chay(viec)

    def luu_tep(self, visit_id, result_type, file_name, duong_dan, file_size, sha256):
        """Phần mạng gọi sau khi đã ghi xong ảnh ra đĩa và kiểm tra mã băm.

        data trả về đúng dạng FileUploadAckResponse. Ảnh chỉ vào hồ sơ khi có lệnh SUBMIT_...
        """
        def viec(conn):
            loai = LOAI_TU_MA.get(result_type)
            if loai is None:
                raise TuChoi("INVALID_DATA", "Loại kết quả phải là AUDIOMETRY hoặc ENDOSCOPY.")
            luot = ghi.lay_luot(conn, {"visitId": visit_id})
            ghi.phai_dang_o(luot, PHONG[CAN_LAM_SANG[loai].phong])
            tep = conn.execute("""
                INSERT INTO tep_anh (luot_kham_id, loai, ten_goc, duong_dan, kich_thuoc, sha256)
                VALUES (%s, %s, %s, %s, %s, %s) RETURNING id
                """, (luot["id"], loai, file_name, str(duong_dan), file_size, sha256.lower())).fetchone()
            return KetQua(True, {"fileId": str(tep["id"]), "sha256": sha256.lower(), "fileSize": file_size})

        return self._chay(viec)

    def tim_tep(self, file_id):
        """Phần mạng gọi khi máy khách xin tải ảnh. data có thêm path là đường dẫn trên đĩa máy chủ."""
        def viec(conn):
            tep = conn.execute(
                "SELECT * FROM tep_anh WHERE id = %s", (doc_ma({"fileId": file_id}, "fileId"),)).fetchone()
            if tep is None:
                raise TuChoi("FILE_NOT_FOUND", "Không tìm thấy ảnh.")
            return KetQua(True, {
                "fileId": str(tep["id"]), "fileName": tep["ten_goc"], "fileSize": tep["kich_thuoc"],
                "sha256": tep["sha256"], "path": tep["duong_dan"]})

        return self._chay(viec)

    def _chay(self, viec):
        """Chạy trong một transaction. Ra khỏi khối with bình thường là đã commit, có lỗi là đã hủy."""
        try:
            with self._pool.connection() as conn:
                ket_qua = viec(conn)
            return ket_qua
        except TuChoi as loi:
            return KetQua(False, error_code=loi.ma, error_message=str(loi))
        except Exception:
            log.exception("Lỗi khi xử lý lệnh")
            return KetQua(False, error_code="SERVER_ERROR",
                          error_message="Máy chủ gặp lỗi, chưa xác nhận được lệnh. Hãy bấm lại.")

    def _ghi(self, conn, action, data, idempotency_key):
        """Khóa trước, tìm mã cũ sau: hai yêu cầu cùng mã tới một lúc thì cái sau luôn thấy cái trước."""
        khoa = doc_idempotency_key(idempotency_key)
        if khoa is None and action == "REGISTER_PATIENT":
            raise TuChoi("INVALID_DATA", "Lệnh đăng ký phải có idempotencyKey.")

        phien = self._mo_phien(conn)
        if khoa:
            cu = conn.execute(
                "SELECT loai_lenh, ket_qua FROM yeu_cau WHERE ma_yeu_cau = %s", (khoa,)).fetchone()
            if cu and cu["loai_lenh"] != action:
                raise TuChoi("INVALID_DATA", "idempotencyKey này đã dùng cho một lệnh khác.")
            if cu:
                ket_qua_cu = cu["ket_qua"]
                if "isDuplicateRetry" in ket_qua_cu:
                    ket_qua_cu["isDuplicateRetry"] = True
                return KetQua(True, ket_qua_cu)

        ket_qua = LENH_GHI[action](phien, data)
        if khoa:
            conn.execute(
                "INSERT INTO yeu_cau (ma_yeu_cau, loai_lenh, ket_qua) VALUES (%s, %s, %s)",
                (khoa, action, Jsonb(ket_qua)))
        return KetQua(True, ket_qua, co_thay_doi=phien.co_thay_doi)

    def _mo_phien(self, conn):
        """Khóa dòng buoi_kham của hôm nay. Lệnh ghi khác phải đợi tới khi transaction này xong."""
        bay_gio = self._dong_ho()
        ngay = bay_gio.date()
        conn.execute("INSERT INTO buoi_kham (ngay) VALUES (%s) ON CONFLICT DO NOTHING", (ngay,))
        buoi = conn.execute(
            "SELECT so_cuoi, vi_tri_vong FROM buoi_kham WHERE ngay = %s FOR UPDATE", (ngay,)).fetchone()
        return ghi.Phien(conn, ngay, bay_gio, buoi["so_cuoi"], buoi["vi_tri_vong"])


def doc_idempotency_key(gia_tri):
    if not gia_tri:
        return None
    try:
        return uuid.UUID(str(gia_tri))
    except ValueError:
        raise TuChoi("INVALID_DATA", "idempotencyKey không phải là GUID.") from None
