"""Luật gọi vào phòng 1, xem docs/luat-hang-doi.md. File này chỉ tính toán, không đụng CSDL."""
from collections import deque
from datetime import timedelta

VONG = ("H", "Q", "H", "V")  # H: có hẹn, Q: quay lại, V: vãng lai
LECH_GIO_HEN_TOI_DA = timedelta(minutes=15)
SO_LAN_VANG_TOI_DA = 3


def phan_loai(co_hen, gio_hen, bay_gio):
    """Trả về "H" hoặc "V". Không gửi giờ hẹn nghĩa là quầy nhận bệnh đã tự đối chiếu giờ."""
    if not co_hen:
        return "V"
    if gio_hen is None or abs(bay_gio - gio_hen) <= LECH_GIO_HEN_TOI_DA:
        return "H"
    return "V"


def xep_thu_tu(dang_cho, hang_cua, vi_tri_vong):
    """Xếp những người đang chờ theo đúng thứ tự sẽ được gọi.

    dang_cho:    danh sách theo thứ tự vào hàng
    hang_cua:    hàm cho biết một người thuộc hàng H, Q hay V
    vi_tri_vong: ô sẽ xét đầu tiên trong VONG (0 đến 3)

    Trả về danh sách cặp (người, vị trí vòng ngay sau khi gọi người đó).
    """
    hang = {ten: deque() for ten in set(VONG)}
    for nguoi in dang_cho:
        hang[hang_cua(nguoi)].append(nguoi)

    thu_tu = []
    o = vi_tri_vong
    while any(hang.values()):
        o_sau = (o + 1) % len(VONG)
        if hang[VONG[o]]:
            thu_tu.append((hang[VONG[o]].popleft(), o_sau))
        o = o_sau
    return thu_tu
