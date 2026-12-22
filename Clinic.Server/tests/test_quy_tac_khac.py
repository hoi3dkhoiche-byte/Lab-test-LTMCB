"""Các quy tắc ngoài kịch bản demo: vắng mặt, hủy lượt, bấm lại, dữ liệu sai."""
import uuid

import pytest

from conftest import thong_tin


def test_vang_mat_thi_xuong_cuoi_hang_cua_minh(may):
    for _ in range(3):
        may.dang_ky()

    may.gui("MARK_ABSENT", may.goi(1))

    assert [v["queueNumber"] for v in may.anh()["room1Queue"]] == [2, 3, 1]


def test_vang_ba_lan_thi_huy_va_giu_lai_chi_dinh_cho_lan_sau(may):
    a = may.dang_ky()
    may.gui("ORDER_AUDIOMETRY", may.goi(1))
    for _ in range(3):
        may.gui("MARK_ABSENT", may.goi(2))

    assert may.anh()["allVisits"][0]["status"] == "CANCELLED"
    assert may.goi(2) is None
    assert may.dang_ky(patientId=a["patientId"])["assignedRoom"] == "ROOM2"


def test_huy_luot_kham(may):
    a = may.dang_ky()

    may.gui("CANCEL_VISIT", a)

    assert may.anh()["room1Queue"] == []
    assert may.bi_tu_choi("CANCEL_VISIT", a)[0] == "INVALID_STATE"


def test_treo_ca_hai_chi_dinh_thi_lam_ca_hai_roi_moi_vao_phong_1(may):
    a = may.dang_ky()
    may.gui("CANCEL_VISIT", a)
    for loai in ("NOI_SOI", "THINH_LUC"):
        may.sql("""INSERT INTO chi_dinh (benh_nhan_id, luot_tao_id, loai, trang_thai)
                   VALUES (%s, %s, %s, 'TREO') RETURNING id""", a["patientId"], a["visitId"], loai)

    assert may.dang_ky(patientId=a["patientId"])["assignedRoom"] == "ROOM2"
    assert "phòng 3" in may.do_thinh_luc(may.goi(2))["message"]
    assert "phòng 1" in may.noi_soi(may.goi(3))["message"]


def test_goi_khi_phong_dang_co_nguoi_thi_tra_lai_nguoi_do(may):
    may.dang_ky()
    may.dang_ky()
    visit = may.goi(1)

    lan_hai = may.phong_kham.xu_ly("CALL_NEXT_ROOM1")

    assert lan_hai.data["visit"] == visit
    assert not lan_hai.co_thay_doi


def test_het_nguoi_cho_thi_bao_trong(may):
    assert may.gui("CALL_NEXT_ROOM1") == {
        "visit": None, "patient": None, "message": "Hàng chờ phòng 1 không còn ai."}


def test_dang_ky_lai_khi_dang_co_luot_mo_thi_giu_so_cu(may):
    a = may.dang_ky()

    b = may.dang_ky(patientId=a["patientId"], phone="0911")

    assert (b["queueNumber"], b["isDuplicateRetry"]) == (a["queueNumber"], True)
    assert may.gui("SEARCH_PATIENT", {"keyword": "0911"})["patients"][0]["patientId"] == a["patientId"]


def test_so_thu_tu_bat_dau_lai_moi_ngay(may):
    may.dang_ky()
    may.qua_ngay(1)

    assert may.dang_ky()["queueNumber"] == 1
    assert len(may.anh()["allVisits"]) == 1


def test_lenh_bi_tu_choi_thi_khong_ghi_do_dang(may):
    may.dang_ky()
    visit = may.goi(1)

    ma, _ = may.bi_tu_choi("COMPLETE_EXAM", {
        "visitId": visit["visitId"], "diagnosis": "Viêm họng",
        "prescriptionItems": [{"medicineName": "Paracetamol", "quantity": 0}]})

    assert ma == "INVALID_DATA"
    assert may.sql("SELECT count(*) FROM toa_thuoc") == 0
    assert may.sql("SELECT count(*) FROM phieu_kham") == 0


@pytest.mark.parametrize("action, data, khoa, ma_loi", [
    ("KHONG_CO", {}, None, "UNKNOWN_ACTION"),
    ("CALL_NEXT_ROOM1", ["sai"], None, "INVALID_DATA"),
    ("REGISTER_PATIENT", thong_tin(), None, "INVALID_DATA"),
    ("REGISTER_PATIENT", thong_tin(), "không phải guid", "INVALID_DATA"),
    ("REGISTER_PATIENT", thong_tin(fullName="  "), uuid.uuid4().hex, "INVALID_DATA"),
    ("REGISTER_PATIENT", thong_tin(patientId="999"), uuid.uuid4().hex, "PATIENT_NOT_FOUND"),
    ("ORDER_AUDIOMETRY", {"visitId": "999"}, None, "VISIT_NOT_FOUND"),
    ("GET_PATIENT_HISTORY", {"patientId": "abc"}, None, "PATIENT_NOT_FOUND"),
    ("DISPENSE_MEDICINE", {"queueNumber": 99}, None, "VISIT_NOT_FOUND"),
])
def test_du_lieu_sai_bi_tu_choi_kem_ly_do(may, action, data, khoa, ma_loi):
    ma, ly_do = may.bi_tu_choi(action, data, khoa)

    assert ma == ma_loi
    assert ly_do
    assert may.sql("SELECT count(*) FROM benh_nhan") == 0
