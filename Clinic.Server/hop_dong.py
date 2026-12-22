"""Hợp đồng giữa phần A (mạng) và phần B (nghiệp vụ).

Phần B là một module Python có đủ các tên sau:

    LENH_GHI: dict[str, set[str]]   # action làm thay đổi CSDL -> vai trò được phép
    LENH_DOC: dict[str, set[str]]   # action chỉ đọc -> vai trò được phép

    def khoi_tao(conn) -> None
        # Tạo bảng nếu chưa có. Chạy mỗi lần server bật, nên phải chạy lại được.

    def xu_ly(conn, vai_tro: str, lenh: str, du_lieu: dict) -> KetQua
        # A đã mở transaction. B KHÔNG commit, KHÔNG rollback.
        # thanh_cong=False hoặc ném exception: A rollback toàn bộ.

    def lay_hang_cho(conn) -> dict
        # Đúng cấu trúc ClinicStateSnapshotDto, đọc từ CSDL, để gửi cho mọi màn hình.

Mọi hàm chạy trên cùng một luồng, lần lượt từng lệnh, nên B không cần khóa.
conn trả mỗi dòng dưới dạng dict (row_factory=dict_row).

Tên action và cấu trúc du_lieu theo Clinic.Protocol (PROTOCOL.md, ClinicModels.cs),
khóa viết camelCase. Phần A tự lo AUTH_STATION, SYNC_STATE và các action FILE_*.

- Thời điểm: trả về datetime có múi giờ (cột timestamptz là đủ).
- REGISTER_PATIENT: trả isDuplicateRetry=False. A đổi thành True khi client gửi lại.
- CALL_NEXT_ROOMx: hàng trống thì vẫn thành công, với visit=None và message.
  Phòng đang có người thì trả lại chính người đó, để bấm lại sau khi mất mạng
  hay mở lại client không mất bệnh nhân đang khám.
- Ảnh đã nhận nằm trong bảng tep (file_id, ten_goc, kich_thuoc, sha256). SUBMIT_*
  phải kiểm tra fileId có trong bảng này.
"""
from dataclasses import dataclass

TIEP_NHAN = "RECEPTION"
PHONG_1 = "ROOM1"
PHONG_2 = "ROOM2"
PHONG_3 = "ROOM3"
QUAY_THUOC = "PHARMACY"
VAI_TRO = {TIEP_NHAN, PHONG_1, PHONG_2, PHONG_3, QUAY_THUOC}


@dataclass
class KetQua:
    thanh_cong: bool
    ma_loi: str | None = None
    ly_do: str | None = None
    du_lieu: dict | None = None
    hang_cho_thay_doi: bool = False


def tu_choi(ma_loi: str, ly_do: str) -> KetQua:
    return KetQua(False, ma_loi=ma_loi, ly_do=ly_do)
