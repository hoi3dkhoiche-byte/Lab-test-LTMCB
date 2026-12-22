"""Hợp đồng giữa phần A (mạng) và phần B (nghiệp vụ).

Phần B là một module Python có đủ các tên sau:

    LENH_GHI: dict[str, set[str]]   # lệnh làm thay đổi CSDL -> vai trò được phép
    LENH_DOC: dict[str, set[str]]   # lệnh chỉ đọc -> vai trò được phép

    def khoi_tao(conn) -> None
        # Tạo bảng nếu chưa có. Chạy mỗi lần server bật, nên phải chạy lại được.

    def xu_ly(conn, vai_tro: str, lenh: str, du_lieu: dict) -> KetQua
        # A đã mở transaction. B KHÔNG commit, KHÔNG rollback.
        # thanh_cong=False hoặc ném exception: A rollback toàn bộ.

    def lay_hang_cho(conn) -> dict
        # Toàn bộ hàng chờ, đọc từ CSDL, để gửi cho mọi màn hình.

Mọi hàm chạy trên cùng một luồng, lần lượt từng lệnh, nên B không cần khóa.
conn trả mỗi dòng dưới dạng dict (row_factory=dict_row).
"""
from dataclasses import dataclass

TIEP_NHAN = "tiep_nhan"
PHONG_1 = "phong1"
PHONG_2 = "phong2"
PHONG_3 = "phong3"
QUAY_THUOC = "quay_thuoc"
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
