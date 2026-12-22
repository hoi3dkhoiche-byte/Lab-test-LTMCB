"""Tạo dữ liệu để demo. Chỉ chạy trên CSDL demo, chạy một lần khi CSDL còn trống.

    set CLINIC_DB=host=localhost dbname=phongkham user=postgres password=...
    python tao_du_lieu_mau.py

Tạo ra:
  - Trần Thị B:  đã khám 7 ngày trước, có ảnh nội soi, toa thuốc còn treo chỉ định nội soi (D3, D6)
  - Lê Văn C:    đã khám 7 ngày trước, có ảnh thính lực đồ, không còn chỉ định treo (D3, D6)
  - 20 bệnh nhân hôm nay, rải ở sáu trạng thái mà D4 yêu cầu
"""
import hashlib
import os
import struct
import sys
import uuid
import zlib
from datetime import datetime, timedelta
from pathlib import Path

from clinic_logic import PhongKham

THU_MUC_ANH = Path(__file__).parent / "du_lieu" / "anh"


def tao_anh_png(duong_dan, canh=900):
    """Ảnh PNG nhiễu ngẫu nhiên, khoảng 2,4 MB vì nhiễu không nén được."""
    def khoi(ten, noi_dung):
        return (struct.pack(">I", len(noi_dung)) + ten + noi_dung
                + struct.pack(">I", zlib.crc32(ten + noi_dung)))

    diem_anh = b"".join(b"\0" + os.urandom(canh * 3) for _ in range(canh))
    duong_dan.write_bytes(
        b"\x89PNG\r\n\x1a\n"
        + khoi(b"IHDR", struct.pack(">IIBBBBB", canh, canh, 8, 2, 0, 0, 0))
        + khoi(b"IDAT", zlib.compress(diem_anh, 1))
        + khoi(b"IEND", b""))


class NguoiTao:
    def __init__(self, chuoi_ket_noi):
        self.bay_gio = datetime.now().astimezone()
        self.phong_kham = PhongKham(chuoi_ket_noi, dong_ho=lambda: self.bay_gio)

    def gui(self, action, data=None, khoa=None):
        ket_qua = self.phong_kham.xu_ly(action, data, khoa)
        if not ket_qua.ok:
            sys.exit(f"{action}: {ket_qua.error_message}")
        return ket_qua.data

    def dang_ky(self, ho_ten, co_hen=False, nam_sinh=1990, gioi_tinh="Nam"):
        return self.gui("REGISTER_PATIENT", {
            "fullName": ho_ten, "birthYear": nam_sinh, "gender": gioi_tinh, "phone": "", "address": "TP.HCM",
            "registrationType": "APPOINTMENT" if co_hen else "WALK_IN"}, uuid.uuid4().hex)

    def goi(self, phong):
        return self.gui(f"CALL_NEXT_ROOM{phong}")["visit"]

    def chi_dinh(self, visit, loai):
        self.gui(f"ORDER_{loai}", {"visitId": visit["visitId"]})

    def nop_ket_qua(self, visit, loai, mo_ta):
        THU_MUC_ANH.mkdir(parents=True, exist_ok=True)
        tep = THU_MUC_ANH / f"{uuid.uuid4().hex}.png"
        tao_anh_png(tep)
        noi_dung = tep.read_bytes()
        da_luu = self.phong_kham.luu_tep(
            visit["visitId"], loai, f"{loai.lower()}.png", tep, len(noi_dung), hashlib.sha256(noi_dung).hexdigest())
        if not da_luu.ok:
            sys.exit(da_luu.error_message)
        self.gui(f"SUBMIT_{loai}", {
            "visitId": visit["visitId"], "fileId": da_luu.data["fileId"], "conclusion": mo_ta, "description": mo_ta})

    def ra_toa(self, visit, chan_doan, chi_dinh_lan_sau="NONE"):
        self.gui("COMPLETE_EXAM", {
            "visitId": visit["visitId"], "symptoms": "Đau tai, nghe kém", "diagnosis": chan_doan,
            "prescriptionItems": [
                {"medicineName": "Amoxicillin 500mg", "dosage": "Sáng 1, tối 1", "quantity": 14},
                {"medicineName": "Paracetamol 500mg", "dosage": "Khi sốt", "quantity": 10}],
            "hasFollowUp": chi_dinh_lan_sau != "NONE",
            "followUpDate": (self.bay_gio + timedelta(days=7)).date().isoformat(),
            "nextVisitOrder": chi_dinh_lan_sau})

    def lan_kham_cu(self, ho_ten, gioi_tinh, phong, loai, mo_ta, chan_doan, chi_dinh_lan_sau):
        self.dang_ky(ho_ten, gioi_tinh=gioi_tinh)
        self.chi_dinh(self.goi(1), loai)
        self.nop_ket_qua(self.goi(phong), loai, mo_ta)
        visit = self.goi(1)
        self.ra_toa(visit, chan_doan, chi_dinh_lan_sau)
        self.gui("CALL_PHARMACY", {"visitId": visit["visitId"]})
        self.gui("DISPENSE_MEDICINE", {"visitId": visit["visitId"]})

    def tao(self):
        hom_nay = self.bay_gio
        self.bay_gio = hom_nay - timedelta(days=7)
        self.lan_kham_cu("Trần Thị B", "Nữ", 3, "ENDOSCOPY", "Niêm mạc mũi phù nề", "Viêm mũi xoang", "ENDOSCOPY")
        self.lan_kham_cu("Lê Văn C", "Nam", 2, "AUDIOMETRY", "Nghe kém nhẹ tai trái", "Viêm tai giữa", "NONE")

        self.bay_gio = hom_nay
        for i in range(1, 21):
            self.dang_ky(f"Bệnh nhân {i:02}", co_hen=i % 2 == 0, nam_sinh=1960 + i)
        for i in range(12):
            visit = self.goi(1)
            if i < 4:
                self.ra_toa(visit, "Viêm họng cấp")
            else:
                self.chi_dinh(visit, "AUDIOMETRY" if i % 2 else "ENDOSCOPY")
        self.nop_ket_qua(self.goi(2), "AUDIOMETRY", "Nghe bình thường")
        self.nop_ket_qua(self.goi(3), "ENDOSCOPY", "Họng đỏ nhẹ")
        self.goi(1)
        return self.gui("SYNC_STATE")["stats"]


if __name__ == "__main__":
    if "CLINIC_DB" not in os.environ:
        sys.exit("Chưa đặt biến môi trường CLINIC_DB.")
    nguoi_tao = NguoiTao(os.environ["CLINIC_DB"])
    if nguoi_tao.gui("SYNC_STATE")["allVisits"]:
        sys.exit("CSDL đã có lượt khám hôm nay, không tạo thêm.")
    print(nguoi_tao.tao())
    nguoi_tao.phong_kham.dong()
