"""Các lệnh làm đổi dữ liệu. Mỗi hàm chạy trong một transaction đã khóa buổi khám.

Hàm nào gặp trường hợp không cho phép thì ném TuChoi, mọi thay đổi trước đó bị hủy.
"""
from dataclasses import dataclass
from datetime import date, datetime

from psycopg import Connection

from . import doc
from .chung import (CAN_LAM_SANG, GIOI_TINH, LOAI_TU_MA, PHONG, TRANG_THAI, TuChoi,
                    doc_chu, doc_ma, doc_thoi_diem)
from .luat_goi_so import SO_LAN_VANG_TOI_DA, phan_loai


@dataclass
class Phien:
    """Một transaction đang mở, kèm dòng buoi_kham của hôm nay đã được khóa."""
    conn: Connection
    ngay: date
    bay_gio: datetime
    so_cuoi: int
    vi_tri_vong: int
    co_thay_doi: bool = False


# ---------- Dùng chung ----------

def lay_luot(conn, data):
    luot = conn.execute(
        "SELECT * FROM luot_kham WHERE id = %s", (doc_ma(data, "visitId"),)).fetchone()
    if luot is None:
        raise TuChoi("VISIT_NOT_FOUND", "Không tìm thấy lượt khám.")
    return luot


def mo_ta(luot):
    """Ví dụ: "STT 5 đang chờ phòng 1"."""
    return f"STT {luot['so_thu_tu']} {TRANG_THAI[luot['trang_thai']][1]}"


def phai_dang_o(luot, phong):
    if luot["trang_thai"] != phong.trong:
        raise TuChoi("INVALID_STATE", f"{mo_ta(luot)}, không phải đang ở {phong.ten}.")


def chuyen(phien, luot, trang_thai, hang_p1=None):
    """Đổi trạng thái. Vào hàng chờ nào thì đứng cuối hàng đó."""
    vao_hang = trang_thai in {phong.cho for phong in PHONG.values()}
    phien.conn.execute("""
        UPDATE luot_kham
        SET trang_thai = %s,
            hang_p1 = coalesce(%s, hang_p1),
            thu_tu_vao_hang = CASE WHEN %s THEN nextval('seq_vao_hang') ELSE thu_tu_vao_hang END
        WHERE id = %s
        """, (trang_thai, hang_p1, vao_hang, luot["id"]))
    phien.co_thay_doi = True


def lay_item(phien, luot_id):
    """Đọc lại một lượt khám trong ngày sau khi vừa đổi, kèm vị trí đang đứng."""
    cac_luot = doc.cac_luot_trong_ngay(phien.conn, phien.ngay)
    hang = doc.xep_cac_hang(cac_luot, phien.vi_tri_vong)
    luot = next(luot for luot in cac_luot if luot["id"] == luot_id)
    return doc.queue_item(luot, doc.tim_vi_tri(hang, luot_id))


# ---------- Quầy nhận bệnh ----------

def dang_ky(phien, data):
    """REGISTER_PATIENT: cấp số và đưa vào đúng hàng chờ."""
    if data.get("registrationType") not in ("APPOINTMENT", "WALK_IN"):
        raise TuChoi("INVALID_DATA", "Loại đăng ký phải là APPOINTMENT hoặc WALK_IN.")
    gio_hen = doc_thoi_diem(data, "appointmentTime")
    loai = phan_loai(data["registrationType"] == "APPOINTMENT", gio_hen, phien.bay_gio)

    benh_nhan_id = luu_benh_nhan(phien, data)
    dang_mo = phien.conn.execute("""
        SELECT id FROM luot_kham
        WHERE benh_nhan_id = %s AND ngay = %s AND trang_thai NOT IN ('HOAN_TAT', 'DA_HUY')
        """, (benh_nhan_id, phien.ngay)).fetchone()
    if dang_mo:
        return tra_loi_dang_ky(lay_item(phien, dang_mo["id"]), da_co_so=True)

    lich_hen_id = None
    if gio_hen:
        lich_hen_id = phien.conn.execute(
            "INSERT INTO lich_hen (benh_nhan_id, gio_hen) VALUES (%s, %s) RETURNING id",
            (benh_nhan_id, gio_hen)).fetchone()["id"]

    # Còn chỉ định treo từ lần khám trước thì vào thẳng phòng 2 hoặc 3.
    treo = phien.conn.execute(
        "SELECT loai FROM chi_dinh WHERE benh_nhan_id = %s AND trang_thai = 'TREO'", (benh_nhan_id,)).fetchall()
    lam_truoc = doc.chon_loai_lam_truoc([c["loai"] for c in treo])
    phong = PHONG[CAN_LAM_SANG[lam_truoc].phong if lam_truoc else 1]

    phien.so_cuoi += 1
    phien.conn.execute("UPDATE buoi_kham SET so_cuoi = %s WHERE ngay = %s", (phien.so_cuoi, phien.ngay))
    luot_id = phien.conn.execute("""
        INSERT INTO luot_kham (benh_nhan_id, lich_hen_id, ngay, so_thu_tu, loai_dang_ky,
                               trang_thai, hang_p1, dang_ky_luc)
        VALUES (%s, %s, %s, %s, %s, %s, %s, %s) RETURNING id
        """, (benh_nhan_id, lich_hen_id, phien.ngay, phien.so_cuoi, loai,
              phong.cho, loai, phien.bay_gio)).fetchone()["id"]
    phien.conn.execute("""
        UPDATE chi_dinh SET trang_thai = 'CAN_LAM', luot_thuc_hien_id = %s
        WHERE benh_nhan_id = %s AND trang_thai = 'TREO'
        """, (luot_id, benh_nhan_id))
    phien.co_thay_doi = True
    return tra_loi_dang_ky(lay_item(phien, luot_id), da_co_so=False)


def luu_benh_nhan(phien, data):
    """Có patientId thì cập nhật hồ sơ cũ, không có thì tạo hồ sơ mới. Trả về mã bệnh nhân."""
    ho_ten = doc_chu(data, "fullName")
    if not ho_ten:
        raise TuChoi("INVALID_DATA", "Chưa nhập họ tên bệnh nhân.")
    nam_sinh = data.get("birthYear")
    if not isinstance(nam_sinh, int) or not 1900 <= nam_sinh <= phien.ngay.year:
        raise TuChoi("INVALID_DATA", "Năm sinh không hợp lệ.")
    if data.get("gender") not in GIOI_TINH:
        raise TuChoi("INVALID_DATA", "Giới tính phải là Nam, Nữ hoặc Khác.")
    ho_so = (ho_ten, nam_sinh, GIOI_TINH[data["gender"]], doc_chu(data, "phone"), doc_chu(data, "address"))

    if not data.get("patientId"):
        return phien.conn.execute("""
            INSERT INTO benh_nhan (ho_ten, nam_sinh, gioi_tinh, so_dien_thoai, dia_chi)
            VALUES (%s, %s, %s, %s, %s) RETURNING id
            """, ho_so).fetchone()["id"]

    cu = phien.conn.execute("""
        UPDATE benh_nhan SET ho_ten = %s, nam_sinh = %s, gioi_tinh = %s, so_dien_thoai = %s, dia_chi = %s
        WHERE id = %s RETURNING id
        """, (*ho_so, doc_ma(data, "patientId"))).fetchone()
    if cu is None:
        raise TuChoi("PATIENT_NOT_FOUND", f"Không có bệnh nhân mã {data['patientId']}.")
    return cu["id"]


def tra_loi_dang_ky(item, da_co_so):
    stt = f"STT {item['queueNumber']}"
    return {
        "visitId": item["visitId"],
        "patientId": item["patientId"],
        "queueNumber": item["queueNumber"],
        "assignedRoom": item["currentRoom"],
        "queuePosition": item["queuePosition"],
        "isDuplicateRetry": da_co_so,
        "message": f"Bệnh nhân đang có lượt khám, giữ nguyên {stt}." if da_co_so else f"Đã cấp {stt}.",
    }


# ---------- Gọi số phòng 1, 2, 3 ----------

def goi_phong(phien, so_phong):
    """CALL_NEXT_ROOM1, 2, 3.

    Phòng đang có người thì trả lại đúng người đó, không gọi người mới. Nhờ vậy máy khách mất
    câu trả lời hoặc vừa mở lại chỉ cần bấm gọi lần nữa.
    """
    phong = PHONG[so_phong]
    cac_luot = doc.cac_luot_trong_ngay(phien.conn, phien.ngay)

    dang_o_trong = next((luot for luot in cac_luot if luot["trang_thai"] == phong.trong), None)
    if dang_o_trong:
        return tra_loi_goi(phien, dang_o_trong["id"], f"{mo_ta(dang_o_trong)}, chưa hoàn tất.")

    if so_phong == 1:
        thu_tu = doc.xep_phong_1(cac_luot, phien.vi_tri_vong)
        if thu_tu:
            ke_tiep, phien.vi_tri_vong = thu_tu[0]
            phien.conn.execute(
                "UPDATE buoi_kham SET vi_tri_vong = %s WHERE ngay = %s", (phien.vi_tri_vong, phien.ngay))
    else:
        thu_tu = [luot for luot in cac_luot if luot["trang_thai"] == phong.cho]
        if thu_tu:
            ke_tiep = thu_tu[0]

    if not thu_tu:
        return {"visit": None, "patient": None, "message": f"Hàng chờ {phong.ten} không còn ai."}
    chuyen(phien, ke_tiep, phong.trong)
    return tra_loi_goi(phien, ke_tiep["id"], f"Mời STT {ke_tiep['so_thu_tu']} vào {phong.ten}.")


def tra_loi_goi(phien, luot_id, loi_nhan):
    item = lay_item(phien, luot_id)
    return {
        "visit": item,
        "patient": doc.lay_benh_nhan(phien.conn, int(item["patientId"])),
        "message": loi_nhan,
    }


# ---------- Phòng 1 ----------

def chi_dinh(phien, data, loai):
    """ORDER_AUDIOMETRY, ORDER_ENDOSCOPY. Mỗi loại chỉ được một lần trong một lượt khám."""
    cls = CAN_LAM_SANG[loai]
    luot = lay_luot(phien.conn, data)
    phai_dang_o(luot, PHONG[1])

    da_lam = phien.conn.execute("""
        SELECT k.thuc_hien_luc FROM chi_dinh c JOIN ket_qua k ON k.chi_dinh_id = c.id
        WHERE c.luot_thuc_hien_id = %s AND c.loai = %s
        """, (luot["id"], loai)).fetchone()
    if da_lam:
        luc = da_lam["thuc_hien_luc"].astimezone().strftime("%H:%M")
        raise TuChoi("ALREADY_PERFORMED",
                     f"STT {luot['so_thu_tu']} đã {cls.ten} lúc {luc} trong lần khám này, không thể chỉ định thêm.")

    phien.conn.execute("""
        INSERT INTO chi_dinh (benh_nhan_id, luot_tao_id, luot_thuc_hien_id, loai, trang_thai)
        VALUES (%s, %s, %s, %s, 'CAN_LAM')
        """, (luot["benh_nhan_id"], luot["id"], luot["id"], loai))
    if ly_do := doc_chu(data, "reason"):
        luu_phieu_kham(phien, luot, ly_do, "")
    phong = PHONG[cls.phong]
    chuyen(phien, luot, phong.cho)
    return {"message": f"Đã chuyển STT {luot['so_thu_tu']} sang hàng chờ {phong.ten}."}


def hoan_tat_kham(phien, data):
    """COMPLETE_EXAM: lưu kết quả khám và toa thuốc, rồi chuyển sang quầy thuốc."""
    luot = lay_luot(phien.conn, data)
    phai_dang_o(luot, PHONG[1])
    chan_doan = doc_chu(data, "diagnosis")
    if not chan_doan:
        raise TuChoi("INVALID_DATA", "Chưa nhập chẩn đoán.")

    tai_kham = doc_thoi_diem(data, "followUpDate") if data.get("hasFollowUp") else None
    if tai_kham and tai_kham.date() < phien.ngay:
        raise TuChoi("INVALID_DATA", "Ngày tái khám không được ở trong quá khứ.")

    luu_phieu_kham(phien, luot, doc_chu(data, "symptoms"), chan_doan)
    toa_id = phien.conn.execute("""
        INSERT INTO toa_thuoc (luot_kham_id, chan_doan, ngay_tai_kham, ke_luc)
        VALUES (%s, %s, %s, %s) RETURNING id
        """, (luot["id"], chan_doan, tai_kham.date() if tai_kham else None, phien.bay_gio)).fetchone()["id"]
    for thuoc in data.get("prescriptionItems") or []:
        ten, so_luong = doc_chu(thuoc, "medicineName"), thuoc.get("quantity")
        if not ten or not isinstance(so_luong, int) or so_luong <= 0:
            raise TuChoi("INVALID_DATA", "Mỗi thuốc phải có tên và số lượng lớn hơn 0.")
        phien.conn.execute("""
            INSERT INTO toa_thuoc_chi_tiet (toa_id, ten_thuoc, so_luong, cach_dung) VALUES (%s, %s, %s, %s)
            """, (toa_id, ten, so_luong, doc_chu(thuoc, "dosage")))

    lan_sau = data.get("nextVisitOrder") or "NONE"
    if lan_sau != "NONE":
        if lan_sau not in LOAI_TU_MA:
            raise TuChoi("INVALID_DATA", "Chỉ định lần sau phải là NONE, AUDIOMETRY hoặc ENDOSCOPY.")
        phien.conn.execute("""
            INSERT INTO chi_dinh (benh_nhan_id, luot_tao_id, loai, trang_thai) VALUES (%s, %s, %s, 'TREO')
            """, (luot["benh_nhan_id"], luot["id"], LOAI_TU_MA[lan_sau]))

    chuyen(phien, luot, PHONG[4].cho)
    return {"message": f"Đã lưu toa thuốc, chuyển STT {luot['so_thu_tu']} sang quầy thuốc."}


def luu_phieu_kham(phien, luot, trieu_chung, chan_doan):
    phien.conn.execute("""
        INSERT INTO phieu_kham (luot_kham_id, trieu_chung, chan_doan, kham_luc) VALUES (%s, %s, %s, %s)
        """, (luot["id"], trieu_chung, chan_doan, phien.bay_gio))


# ---------- Phòng 2, phòng 3 ----------

def nop_ket_qua(phien, data, loai, ten_mo_ta):
    """SUBMIT_AUDIOMETRY, SUBMIT_ENDOSCOPY: lưu kết quả kèm ảnh, rồi cho quay lại phòng 1."""
    cls = CAN_LAM_SANG[loai]
    luot = lay_luot(phien.conn, data)
    phai_dang_o(luot, PHONG[cls.phong])

    chi_dinh_id = phien.conn.execute("""
        UPDATE chi_dinh SET trang_thai = 'DA_LAM'
        WHERE luot_thuc_hien_id = %s AND loai = %s RETURNING id
        """, (luot["id"], loai)).fetchone()["id"]
    ket_qua_id = phien.conn.execute(
        "INSERT INTO ket_qua (chi_dinh_id, mo_ta, thuc_hien_luc) VALUES (%s, %s, %s) RETURNING id",
        (chi_dinh_id, doc_chu(data, ten_mo_ta), phien.bay_gio)).fetchone()["id"]
    tep = phien.conn.execute("""
        UPDATE tep_anh SET ket_qua_id = %s
        WHERE id = %s AND luot_kham_id = %s AND loai = %s AND ket_qua_id IS NULL RETURNING id
        """, (ket_qua_id, doc_ma(data, "fileId"), luot["id"], loai)).fetchone()
    if tep is None:
        raise TuChoi("FILE_NOT_FOUND", f"Chưa có ảnh kết quả {cls.ten} của STT {luot['so_thu_tu']}.")

    con_lai = phien.conn.execute(
        "SELECT loai FROM chi_dinh WHERE luot_thuc_hien_id = %s AND trang_thai = 'CAN_LAM'",
        (luot["id"],)).fetchone()
    if con_lai:
        phong = PHONG[CAN_LAM_SANG[con_lai["loai"]].phong]
        chuyen(phien, luot, phong.cho)
    else:
        phong = PHONG[1]
        chuyen(phien, luot, phong.cho, hang_p1="Q")
    vi_tri = lay_item(phien, luot["id"])["queuePosition"]
    return {"message": f"Đã lưu kết quả. STT {luot['so_thu_tu']} đứng thứ {vi_tri} trong hàng chờ {phong.ten}."}


# ---------- Quầy thuốc ----------

def goi_lay_thuoc(phien, data):
    """CALL_PHARMACY: mời người đứng đầu hàng. Gọi lại người đã mời thì chỉ hiện lại toa."""
    quay = PHONG[4]
    luot = lay_luot(phien.conn, data)
    if luot["trang_thai"] == quay.cho:
        dau_hang = next(x for x in doc.cac_luot_trong_ngay(phien.conn, phien.ngay) if x["trang_thai"] == quay.cho)
        if dau_hang["id"] != luot["id"]:
            raise TuChoi("NOT_YOUR_TURN",
                         f"Chưa tới lượt STT {luot['so_thu_tu']}, STT {dau_hang['so_thu_tu']} đang đứng trước.")
        chuyen(phien, luot, quay.trong)
    elif luot["trang_thai"] != quay.trong:
        raise TuChoi("INVALID_STATE", f"{mo_ta(luot)}, không phải đang chờ lấy thuốc.")

    toa = phien.conn.execute("SELECT * FROM toa_thuoc WHERE luot_kham_id = %s", (luot["id"],)).fetchone()
    return {
        "visit": lay_item(phien, luot["id"]),
        "hasFollowUp": toa["ngay_tai_kham"] is not None,
        **doc.chi_tiet_toa(phien.conn, toa),
    }


def phat_thuoc(phien, data):
    """DISPENSE_MEDICINE: theo visitId hoặc theo số thứ tự hôm nay."""
    if data.get("visitId"):
        luot = lay_luot(phien.conn, data)
    else:
        luot = phien.conn.execute(
            "SELECT * FROM luot_kham WHERE ngay = %s AND so_thu_tu = %s",
            (phien.ngay, doc_ma(data, "queueNumber"))).fetchone()
        if luot is None:
            raise TuChoi("VISIT_NOT_FOUND", f"Hôm nay không có STT {data.get('queueNumber')}.")

    quay = PHONG[4]
    if luot["trang_thai"] == quay.cho:
        raise TuChoi("INVALID_STATE", f"{mo_ta(luot)}, phải gọi đến lấy thuốc trước khi phát.")
    if luot["trang_thai"] in ("HOAN_TAT", "DA_HUY"):
        raise TuChoi("INVALID_STATE", f"{mo_ta(luot)}, không thể phát thuốc.")
    if luot["trang_thai"] != quay.trong:
        raise TuChoi("NO_PRESCRIPTION", f"{mo_ta(luot)}, chưa có toa thuốc nên không thể phát thuốc.")

    phien.conn.execute(
        "UPDATE toa_thuoc SET phat_luc = %s WHERE luot_kham_id = %s", (phien.bay_gio, luot["id"]))
    chuyen(phien, luot, "HOAN_TAT")
    return {"message": f"Đã phát thuốc cho STT {luot['so_thu_tu']}."}


# ---------- Vắng mặt, hủy lượt ----------

def bao_vang(phien, data):
    """MARK_ABSENT: người được gọi mà vắng thì xuống cuối hàng của mình, vắng lần thứ ba thì hủy lượt."""
    luot = lay_luot(phien.conn, data)
    phong = next((p for p in PHONG.values() if p.trong == luot["trang_thai"]), None)
    if phong is None:
        raise TuChoi("INVALID_STATE", f"{mo_ta(luot)}, chỉ báo vắng được sau khi gọi.")

    so_lan = luot["so_lan_vang"] + 1
    phien.conn.execute("UPDATE luot_kham SET so_lan_vang = %s WHERE id = %s", (so_lan, luot["id"]))
    if so_lan >= SO_LAN_VANG_TOI_DA:
        huy(phien, luot)
        return {"message": f"STT {luot['so_thu_tu']} vắng {so_lan} lần, đã hủy lượt khám."}
    chuyen(phien, luot, phong.cho)
    return {"message": f"STT {luot['so_thu_tu']} vắng lần {so_lan}, chuyển xuống cuối hàng {phong.ten}."}


def huy_luot(phien, data):
    """CANCEL_VISIT: bệnh nhân bỏ về giữa chừng."""
    luot = lay_luot(phien.conn, data)
    if luot["trang_thai"] in ("HOAN_TAT", "DA_HUY"):
        raise TuChoi("INVALID_STATE", f"{mo_ta(luot)}, không thể hủy.")
    huy(phien, luot)
    return {"message": f"Đã hủy lượt khám của STT {luot['so_thu_tu']}."}


def huy(phien, luot):
    """Chỉ định chưa làm trở về trạng thái treo, để lần khám sau vẫn còn."""
    phien.conn.execute("""
        UPDATE chi_dinh c SET trang_thai = 'TREO', luot_thuc_hien_id = NULL
        WHERE c.luot_thuc_hien_id = %s AND c.trang_thai = 'CAN_LAM'
          AND NOT EXISTS (SELECT 1 FROM chi_dinh k
                          WHERE k.benh_nhan_id = c.benh_nhan_id AND k.loai = c.loai AND k.trang_thai = 'TREO')
        """, (luot["id"],))
    chuyen(phien, luot, "DA_HUY")
