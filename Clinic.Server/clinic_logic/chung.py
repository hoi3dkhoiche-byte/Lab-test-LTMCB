"""Những thứ dùng chung: kết quả trả về, lỗi từ chối, bảng phòng và trạng thái, đọc dữ liệu gửi lên."""
from dataclasses import dataclass
from datetime import datetime


@dataclass(frozen=True)
class KetQua:
    """Kết quả một lệnh. Bốn trường đầu ứng với ok, data, errorCode, errorMessage của ProtocolMessage.

    co_thay_doi là True khi hàng chờ vừa đổi, phần mạng cần phát PUSH_STATE_UPDATED cho mọi máy khách.
    """
    ok: bool
    data: dict | None = None
    error_code: str | None = None
    error_message: str | None = None
    co_thay_doi: bool = False


class TuChoi(Exception):
    """Ném ra khi lệnh không hợp lệ. Transaction sẽ bị hủy và lý do được trả về cho máy khách."""

    def __init__(self, ma, ly_do):
        super().__init__(ly_do)
        self.ma = ma


@dataclass(frozen=True)
class Phong:
    ma: str     # tên phòng trong giao thức
    ten: str
    cho: str    # trạng thái khi đang chờ
    trong: str  # trạng thái khi đã được gọi


PHONG = {
    1: Phong("ROOM1", "phòng 1", "CHO_P1", "DANG_KHAM"),
    2: Phong("ROOM2", "phòng 2", "CHO_P2", "DANG_DO"),
    3: Phong("ROOM3", "phòng 3", "CHO_P3", "DANG_NOI_SOI"),
    4: Phong("PHARMACY", "quầy thuốc", "CHO_THUOC", "MOI_LAY_THUOC"),
}

# Trạng thái trong CSDL -> (trạng thái trong giao thức, câu mô tả)
TRANG_THAI = {
    "CHO_P1": ("WAITING_ROOM1", "đang chờ phòng 1"),
    "DANG_KHAM": ("IN_EXAM_ROOM1", "đang khám ở phòng 1"),
    "CHO_P2": ("WAITING_ROOM2", "đang chờ phòng 2"),
    "DANG_DO": ("IN_ROOM2", "đang đo thính lực"),
    "CHO_P3": ("WAITING_ROOM3", "đang chờ phòng 3"),
    "DANG_NOI_SOI": ("IN_ROOM3", "đang nội soi"),
    "CHO_THUOC": ("WAITING_PHARMACY", "đang chờ quầy thuốc"),
    "MOI_LAY_THUOC": ("CALLED_PHARMACY", "đang được mời lấy thuốc"),
    "HOAN_TAT": ("COMPLETED", "đã hoàn tất"),
    "DA_HUY": ("CANCELLED", "đã bị hủy lượt khám"),
}


@dataclass(frozen=True)
class CanLamSang:
    ma: str     # tên trong giao thức
    ten: str
    phong: int


CAN_LAM_SANG = {
    "THINH_LUC": CanLamSang("AUDIOMETRY", "đo thính lực", 2),
    "NOI_SOI": CanLamSang("ENDOSCOPY", "nội soi", 3),
}
LOAI_TU_MA = {cls.ma: loai for loai, cls in CAN_LAM_SANG.items()}

GIOI_TINH = {"Nam": "NAM", "Nữ": "NU", "Khác": "KHAC"}
TEN_GIOI_TINH = {ma: ten for ten, ma in GIOI_TINH.items()}


def doc_chu(data, ten):
    gia_tri = data.get(ten)
    return gia_tri.strip() if isinstance(gia_tri, str) else ""


def doc_ma(data, ten):
    """Đọc visitId, patientId, fileId. Giao thức gửi dạng chuỗi, CSDL dùng số. Không hợp lệ thì trả None."""
    gia_tri = str(data.get(ten) or "").strip()
    return int(gia_tri) if gia_tri.isascii() and gia_tri.isdigit() and len(gia_tri) <= 18 else None


def doc_thoi_diem(data, ten):
    gia_tri = doc_chu(data, ten)
    if not gia_tri:
        return None
    try:
        return datetime.fromisoformat(gia_tri).astimezone()
    except ValueError:
        raise TuChoi("INVALID_DATA", f"Thời gian {gia_tri} không đúng định dạng.") from None
