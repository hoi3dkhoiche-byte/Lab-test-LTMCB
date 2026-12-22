"""Đóng vai máy chủ cho test_tat_cung: đăng ký lần lượt theo danh sách khóa cho tới khi bị tắt."""
import sys

from clinic_logic import PhongKham
from conftest import thong_tin

phong_kham = PhongKham(sys.argv[1])
for khoa in sys.argv[2:]:
    ket_qua = phong_kham.xu_ly("REGISTER_PATIENT", thong_tin(), khoa)
    print(khoa, ket_qua.data["queueNumber"], flush=True)
