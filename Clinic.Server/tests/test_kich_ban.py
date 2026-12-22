"""Bảy kịch bản demo của đề, chạy ở tầng logic."""
import os
import subprocess
import sys
import uuid
from concurrent.futures import ThreadPoolExecutor
from pathlib import Path

import pytest

from conftest import thong_tin


def so(cac_item):
    return [item["queueNumber"] for item in cac_item]


def goi_het_phong_1(may):
    thu_tu = []
    while visit := may.goi(1):
        thu_tu.append(visit["queueNumber"])
        may.ra_toa(visit)
    return thu_tu


# ---------- D1 ----------

def test_d1_ba_co_hen_ba_vang_lai_xen_ke(may):
    for loai in "HVHVHV":
        may.dang_ky(loai)

    assert so(may.anh()["room1Queue"]) == [1, 3, 2, 5, 4, 6]
    assert goi_het_phong_1(may) == [1, 3, 2, 5, 4, 6]


def test_d1_hai_vang_lai_khong_bi_muoi_nguoi_co_hen_day_lui(may):
    for loai in "VV" + "H" * 10:
        may.dang_ky(loai)

    thu_tu = goi_het_phong_1(may)

    assert (thu_tu.index(1) + 1, thu_tu.index(2) + 1) == (3, 6)
    assert len(thu_tu) == 12


# ---------- D2 ----------

def test_d2_nguoi_do_xong_dung_dung_vi_tri_va_man_hinh_thay_duoc(may):
    a = may.dang_ky("V")
    may.gui("ORDER_AUDIOMETRY", may.goi(1))
    dang_do = may.goi(2)
    for loai in "HV" * 5:
        may.dang_ky(loai)

    tra_loi = may.do_thinh_luc(dang_do)

    hang = may.anh()["room1Queue"]
    assert (hang[1]["visitId"], hang[1]["queuePosition"], hang[1]["status"]) == (a["visitId"], 2, "RETURNED_ROOM1")
    assert "đứng thứ 2" in tra_loi["message"]
    assert hang[1]["hasAudiometry"]


def test_d2_dong_quay_lai_lien_tuc_khong_bo_qua_nguoi_moi(may):
    for _ in range(12):
        may.dang_ky("H")
    # Cho sáu người đi đo trước, để lúc nào cũng có người quay về.
    for _ in range(6):
        may.gui("ORDER_AUDIOMETRY", may.goi(1))
    moi = [may.dang_ky("V")["visitId"], may.dang_ky("V")["visitId"]]

    luot_goi = {}
    for luot in range(1, 9):
        if dang_do := may.goi(2):
            may.do_thinh_luc(dang_do)
        visit = may.goi(1)
        luot_goi[visit["visitId"]] = luot
        if visit["hasAudiometry"] or visit["visitId"] in moi:
            may.ra_toa(visit)
        else:
            may.gui("ORDER_AUDIOMETRY", visit)

    assert luot_goi[moi[0]] <= 4
    assert luot_goi[moi[1]] <= 8


# ---------- D3 ----------

def kham_xong_co_chi_dinh_lan_sau(may, loai):
    b = may.dang_ky()
    may.ra_toa(may.goi(1), hasFollowUp=True, followUpDate="2999-01-01T00:00:00", nextVisitOrder=loai)
    may.gui("CALL_PHARMACY", b)
    may.gui("DISPENSE_MEDICINE", b)
    may.qua_ngay(7)
    return b["patientId"]


@pytest.mark.parametrize("loai, phong", [("AUDIOMETRY", 2), ("ENDOSCOPY", 3)])
def test_d3_co_chi_dinh_cu_thi_vao_thang_phong_2_hoac_3(may, loai, phong):
    ma_b = kham_xong_co_chi_dinh_lan_sau(may, loai)
    assert may.gui("SEARCH_PATIENT", {"keyword": ma_b})["patients"][0]["pendingOrderType"] == loai

    b = may.dang_ky(patientId=ma_b)
    c = may.dang_ky()
    assert (b["assignedRoom"], c["assignedRoom"]) == (f"ROOM{phong}", "ROOM1")

    (may.do_thinh_luc if phong == 2 else may.noi_soi)(may.goi(phong))
    trang_thai = {v["visitId"]: v["status"] for v in may.anh()["allVisits"]}
    assert trang_thai[b["visitId"]] == "RETURNED_ROOM1"


def test_d3_tu_choi_do_thinh_luc_lan_hai_kem_ly_do(may):
    may.dang_ky()
    may.gui("ORDER_AUDIOMETRY", may.goi(1))
    may.do_thinh_luc(may.goi(2))
    visit = may.goi(1)

    ma, ly_do = may.bi_tu_choi("ORDER_AUDIOMETRY", visit)

    assert ma == "ALREADY_PERFORMED"
    assert "STT 1 đã đo thính lực lúc" in ly_do
    assert may.anh()["stats"]["inExamRoom1"] == 1
    may.gui("ORDER_ENDOSCOPY", visit)  # loại chưa làm thì vẫn được


def test_d3_chi_dinh_cu_da_lam_thi_khong_chi_dinh_lai_trong_cung_lan_kham(may):
    may.dang_ky(patientId=kham_xong_co_chi_dinh_lan_sau(may, "ENDOSCOPY"))
    may.noi_soi(may.goi(3))

    assert may.bi_tu_choi("ORDER_ENDOSCOPY", may.goi(1))[0] == "ALREADY_PERFORMED"


# ---------- D4 ----------

def dung_hai_muoi_benh_nhan(may):
    """Rải ở đủ sáu trạng thái mà đề nêu."""
    for i in range(20):
        may.dang_ky("HV"[i % 2])
    for i in range(12):
        visit = may.goi(1)
        if i < 4:
            may.ra_toa(visit)
        else:
            may.gui("ORDER_AUDIOMETRY" if i % 2 else "ORDER_ENDOSCOPY", visit)
    may.do_thinh_luc(may.goi(2))
    may.noi_soi(may.goi(3))
    may.goi(1)


def test_d4_khoi_dong_lai_van_dung_trang_thai_va_vi_tri(may):
    dung_hai_muoi_benh_nhan(may)
    truoc = may.anh()

    may.khoi_dong_lai()

    assert may.anh() == truoc
    assert {v["status"] for v in truoc["allVisits"]} >= {
        "WAITING_ROOM1", "IN_EXAM_ROOM1", "WAITING_ROOM2", "WAITING_ROOM3", "RETURNED_ROOM1", "WAITING_PHARMACY"}
    # Bấm gọi lại sau khi mở máy vẫn ra đúng người đang khám dở.
    dang_kham = next(v for v in truoc["allVisits"] if v["status"] == "IN_EXAM_ROOM1")
    assert may.goi(1) == dang_kham


# ---------- D5 ----------

def test_d5_bam_ba_lan_chi_co_mot_so(may):
    khoa = uuid.uuid4().hex

    tra_loi = [may.dang_ky(khoa=khoa) for _ in range(3)]

    assert so(tra_loi) == [1, 1, 1]
    assert [t["isDuplicateRetry"] for t in tra_loi] == [False, True, True]
    assert may.sql("SELECT count(*) FROM benh_nhan") == 1


def test_d5_cung_khoa_toi_dong_thoi_van_mot_so(may):
    khoa = uuid.uuid4().hex

    with ThreadPoolExecutor(8) as luong:
        tra_loi = list(luong.map(lambda _: may.dang_ky(khoa=khoa), range(8)))

    assert set(so(tra_loi)) == {1}
    assert may.sql("SELECT count(*) FROM luot_kham") == 1


def test_d5_hai_quay_cung_dang_ky_muoi_nguoi(may):
    with ThreadPoolExecutor(8) as luong:
        tra_loi = list(luong.map(lambda _: may.dang_ky(), range(20)))

    assert sorted(so(tra_loi)) == list(range(1, 21))


def test_d5_tat_cung_giua_chung_roi_gui_lai_tang_dung_hai_muoi(may):
    may.dang_ky()
    khoa = [uuid.uuid4().hex for _ in range(20)]
    goc = Path(__file__).parents[1]
    may_chu = subprocess.Popen(
        [sys.executable, str(goc / "tests" / "dang_ky_lien_tuc.py"), may.chuoi_ket_noi, *khoa],
        stdout=subprocess.PIPE, text=True, env={**os.environ, "PYTHONPATH": str(goc)})
    da_xac_nhan = dict(may_chu.stdout.readline().split() for _ in range(7))
    may_chu.kill()  # giống End task trong Task Manager
    may_chu.communicate()
    assert may.sql("SELECT count(*) FROM luot_kham") < 21

    sau_khi_bat_lai = {k: may.dang_ky(khoa=k)["queueNumber"] for k in khoa}

    assert may.sql("SELECT count(*) FROM benh_nhan") == 21
    assert sorted(sau_khi_bat_lai.values()) == list(range(2, 22))
    assert all(sau_khi_bat_lai[k] == int(stt) for k, stt in da_xac_nhan.items())


# ---------- D6 ----------

def test_d6_ho_so_co_ket_qua_lan_nay_va_cac_lan_truoc(may):
    ma = kham_xong_co_chi_dinh_lan_sau(may, "ENDOSCOPY")
    may.dang_ky(patientId=ma)
    may.noi_soi(may.goi(3))
    may.gui("ORDER_AUDIOMETRY", may.goi(1))
    may.do_thinh_luc(may.goi(2))
    may.ra_toa(may.goi(1))
    may.qua_ngay(7)
    may.dang_ky(patientId=ma)
    may.gui("ORDER_ENDOSCOPY", may.goi(1))
    may.noi_soi(may.goi(3))

    ho_so = may.gui("GET_PATIENT_HISTORY", {"patientId": ma})

    assert [v["nextVisitOrder"] for v in ho_so["visits"]] == [None, "ENDOSCOPY"]
    assert ho_so["visits"][1]["followUpDate"] == "2999-01-01T00:00:00"
    assert ho_so["visits"][0]["prescriptionItems"] == [
        {"medicineName": "Paracetamol", "dosage": "Sáng 1, tối 1", "quantity": 10}]
    luc = [r["performedAt"] for r in ho_so["endoscopyRecords"]]
    assert len(luc) == 2 and luc == sorted(luc, reverse=True)
    assert ho_so["audiometryRecords"][0]["conclusion"] == "Nghe kém"
    tep = may.phong_kham.tim_tep(ho_so["endoscopyRecords"][0]["fileId"]).data
    assert tep["path"].startswith("C:/anh/")
    assert (tep["sha256"], tep["fileSize"]) == ("ab" * 32, 2_500_000)


def test_d6_khong_gan_duoc_anh_cua_nguoi_khac(may):
    may.dang_ky()
    may.dang_ky()
    for _ in range(2):
        may.gui("ORDER_ENDOSCOPY", may.goi(1))
    nguoi_1 = may.goi(3)
    anh_nguoi_1 = may.tai_anh(nguoi_1, "ENDOSCOPY")
    may.noi_soi(nguoi_1)
    nguoi_2 = may.goi(3)

    ma, _ = may.bi_tu_choi("SUBMIT_ENDOSCOPY", {"visitId": nguoi_2["visitId"], "fileId": anh_nguoi_1})

    assert ma == "FILE_NOT_FOUND"
    assert may.anh()["allVisits"][1]["status"] == "IN_ROOM3"


# ---------- D7 ----------

def test_d7_goi_phat_thuoc_va_roi_he_thong(may):
    may.dang_ky()
    visit = may.goi(1)
    may.ra_toa(visit, hasFollowUp=True, followUpDate="2999-01-01T00:00:00", nextVisitOrder="AUDIOMETRY")

    toa = may.gui("CALL_PHARMACY", visit)
    assert (toa["diagnosis"], toa["hasFollowUp"], toa["nextVisitOrder"]) == ("Viêm họng", True, "AUDIOMETRY")
    assert may.anh()["pharmacyQueue"][0]["status"] == "CALLED_PHARMACY"

    may.gui("DISPENSE_MEDICINE", {"queueNumber": 1})
    assert may.anh()["pharmacyQueue"] == []
    assert may.anh()["stats"]["completed"] == 1


def test_d7_tu_choi_phat_thuoc_cho_nguoi_chua_co_toa(may):
    may.dang_ky()

    ma, ly_do = may.bi_tu_choi("DISPENSE_MEDICINE", {"queueNumber": 1})

    assert (ma, ly_do) == ("NO_PRESCRIPTION", "STT 1 đang chờ phòng 1, chưa có toa thuốc nên không thể phát thuốc.")
    assert may.anh()["stats"]["waitingRoom1"] == 1


def test_d7_quay_thuoc_goi_theo_thu_tu(may):
    for _ in range(2):
        may.dang_ky()
        may.ra_toa(may.goi(1))
    dau, sau = may.anh()["pharmacyQueue"]

    assert may.bi_tu_choi("CALL_PHARMACY", sau)[0] == "NOT_YOUR_TURN"
    assert may.bi_tu_choi("DISPENSE_MEDICINE", dau)[0] == "INVALID_STATE"
    may.gui("CALL_PHARMACY", dau)
    may.gui("CALL_PHARMACY", sau)


def test_d7_moi_nguoi_deu_ra_duoc_khoi_he_thong(may):
    dung_hai_muoi_benh_nhan(may)

    for _ in range(100):
        anh = may.anh()
        if visit := may.goi(1):
            may.ra_toa(visit)
        if visit := may.goi(2):
            may.do_thinh_luc(visit)
        if visit := may.goi(3):
            may.noi_soi(visit)
        for visit in anh["pharmacyQueue"]:
            may.gui("CALL_PHARMACY", visit)
            may.gui("DISPENSE_MEDICINE", visit)

    assert may.anh()["stats"]["completed"] == may.anh()["stats"]["totalRegistered"] == 20
