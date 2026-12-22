"""Các ví dụ và cam kết trong docs/luat-hang-doi.md."""
import random
from collections import Counter
from datetime import datetime, timedelta

import pytest

from clinic_logic.luat_goi_so import phan_loai, xep_thu_tu


@pytest.mark.parametrize("vao_hang, thu_tu_goi", [
    ("H1 V1 H2 V2 H3 V3", "H1 H2 V1 H3 V2 V3"),
    ("H1 H2 H3 H4 H5 H6 H7 H8 H9 H10 V1 V2", "H1 H2 V1 H3 H4 V2 H5 H6 H7 H8 H9 H10"),
    ("H1 H2 H3 H4 H5 V1 V2 V3 V4 V5 Q1", "H1 Q1 H2 V1 H3 H4 V2 H5 V3 V4 V5"),
    ("Q1 Q2 V1 V2", "Q1 V1 Q2 V2"),
])
def test_goi_dung_thu_tu_trong_dac_ta(vao_hang, thu_tu_goi):
    thu_tu = xep_thu_tu(vao_hang.split(), lambda ten: ten[0], 0)

    assert " ".join(nguoi for nguoi, _ in thu_tu) == thu_tu_goi


def test_khong_ai_cho_qua_so_luot_cam_ket():
    ngau_nhien = random.Random(1)
    for _ in range(1000):
        cho, vong = [], ngau_nhien.randrange(4)
        for luot in range(60):
            for _ in range(ngau_nhien.randrange(4)):
                hang = ngau_nhien.choice("HQV")
                k = Counter(h for h, _, _ in cho)[hang] + 1
                cho.append((hang, k, luot))
            if not cho:
                continue
            nguoi, vong = xep_thu_tu(cho, lambda n: n[0], vong)[0]
            cho.remove(nguoi)
            hang, k, luc_vao = nguoi
            assert luot + 1 - luc_vao <= (2 if hang == "H" else 4) * k


@pytest.mark.parametrize("co_hen, lech_phut, loai", [
    (True, -15, "H"), (True, 15, "H"), (True, -16, "V"), (True, 16, "V"),
    (True, None, "H"), (False, None, "V"),
])
def test_dung_hen_la_lech_toi_da_15_phut(co_hen, lech_phut, loai):
    bay_gio = datetime.now().astimezone()
    gio_hen = None if lech_phut is None else bay_gio + timedelta(minutes=lech_phut)

    assert phan_loai(co_hen, gio_hen, bay_gio) == loai
