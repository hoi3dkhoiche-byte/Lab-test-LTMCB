"""Test chạy trên PostgreSQL thật. Đặt CLINIC_TEST_DB là chuỗi kết nối của tài khoản được tạo CSDL.

Test tự tạo một CSDL riêng rồi xóa đi, không đụng tới CSDL phongkham.
"""
import os
import uuid
from datetime import datetime, timedelta
from pathlib import Path

import psycopg
import pytest
from psycopg.conninfo import make_conninfo

from clinic_logic import PhongKham

SCHEMA = Path(__file__).parents[2] / "db" / "schema.sql"


@pytest.fixture(scope="session")
def chuoi_ket_noi():
    goc = os.environ.get("CLINIC_TEST_DB")
    if not goc:
        pytest.exit("Chưa đặt biến môi trường CLINIC_TEST_DB.", returncode=2)
    ten = f"clinic_test_{uuid.uuid4().hex}"
    with psycopg.connect(goc, autocommit=True) as quan_tri:
        quan_tri.execute(f"CREATE DATABASE {ten} ENCODING 'UTF8' TEMPLATE template0")
        chuoi = make_conninfo(goc, dbname=ten)
        try:
            with psycopg.connect(chuoi, autocommit=True) as conn:
                conn.execute(SCHEMA.read_text(encoding="utf-8"))
            yield chuoi
        finally:
            quan_tri.execute(f"DROP DATABASE {ten} WITH (FORCE)")


class MayKhach:
    """Gọi logic như cách phần mạng sẽ gọi, kèm vài thao tác hay dùng trong test."""

    def __init__(self, chuoi_ket_noi):
        self.chuoi_ket_noi = chuoi_ket_noi
        self.bay_gio = datetime.now().astimezone()
        self.phong_kham = PhongKham(chuoi_ket_noi, dong_ho=lambda: self.bay_gio)

    def khoi_dong_lai(self):
        self.phong_kham.dong()
        self.phong_kham = PhongKham(self.chuoi_ket_noi, dong_ho=lambda: self.bay_gio)

    def qua_ngay(self, so_ngay):
        self.bay_gio += timedelta(days=so_ngay)

    def gui(self, action, data=None, khoa=None):
        """Gửi lệnh phải thành công, trả về data."""
        ket_qua = self.phong_kham.xu_ly(action, data, khoa)
        assert ket_qua.ok, ket_qua.error_message
        return ket_qua.data

    def bi_tu_choi(self, action, data=None, khoa=None):
        """Gửi lệnh phải bị từ chối, trả về (mã lỗi, lý do)."""
        ket_qua = self.phong_kham.xu_ly(action, data, khoa)
        assert not ket_qua.ok, ket_qua.data
        return ket_qua.error_code, ket_qua.error_message

    def dang_ky(self, loai="V", khoa=None, **them):
        return self.gui("REGISTER_PATIENT", thong_tin(loai, **them), khoa or uuid.uuid4().hex)

    def anh(self):
        return self.gui("SYNC_STATE")

    def goi(self, phong):
        return self.gui(f"CALL_NEXT_ROOM{phong}")["visit"]

    def ra_toa(self, visit, **them):
        return self.gui("COMPLETE_EXAM", {
            "visitId": visit["visitId"], "symptoms": "Đau họng", "diagnosis": "Viêm họng",
            "prescriptionItems": [{"medicineName": "Paracetamol", "dosage": "Sáng 1, tối 1", "quantity": 10}],
            **them})

    def tai_anh(self, visit, loai):
        duong_dan = f"C:/anh/{uuid.uuid4().hex}.png"
        ket_qua = self.phong_kham.luu_tep(visit["visitId"], loai, "anh.png", duong_dan, 2_500_000, "ab" * 32)
        assert ket_qua.ok, ket_qua.error_message
        return ket_qua.data["fileId"]

    def do_thinh_luc(self, visit):
        return self.gui("SUBMIT_AUDIOMETRY", {
            "visitId": visit["visitId"], "fileId": self.tai_anh(visit, "AUDIOMETRY"), "conclusion": "Nghe kém"})

    def noi_soi(self, visit):
        return self.gui("SUBMIT_ENDOSCOPY", {
            "visitId": visit["visitId"], "fileId": self.tai_anh(visit, "ENDOSCOPY"), "description": "Niêm mạc đỏ"})

    def sql(self, cau, *tham_so):
        with psycopg.connect(self.chuoi_ket_noi) as conn:
            return conn.execute(cau, tham_so).fetchone()[0]


def thong_tin(loai="V", **them):
    return {
        "fullName": "Nguyễn Văn A", "birthYear": 1995, "gender": "Nam", "phone": "0900000001", "address": "TP.HCM",
        "registrationType": "APPOINTMENT" if loai == "H" else "WALK_IN", **them}


@pytest.fixture
def may(chuoi_ket_noi):
    with psycopg.connect(chuoi_ket_noi, autocommit=True) as conn:
        conn.execute("""TRUNCATE benh_nhan, lich_hen, buoi_kham, luot_kham, chi_dinh, ket_qua, tep_anh, phieu_kham,
                        toa_thuoc, toa_thuoc_chi_tiet, yeu_cau, nhat_ky RESTART IDENTITY""")
    may = MayKhach(chuoi_ket_noi)
    yield may
    may.phong_kham.dong()
