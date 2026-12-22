"""Phần logic của máy chủ phòng khám. Không có code mạng.

    phong_kham = PhongKham("host=localhost dbname=phongkham user=postgres password=...")
    ket_qua = phong_kham.xu_ly("CALL_NEXT_ROOM1", {})
"""
from .chung import KetQua
from .phong_kham import PhongKham

__all__ = ["KetQua", "PhongKham"]
