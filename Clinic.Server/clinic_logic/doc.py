"""Các câu đọc dữ liệu: hàng chờ, ảnh chụp trạng thái, tìm bệnh nhân, hồ sơ."""
from collections import Counter

from .chung import CAN_LAM_SANG, PHONG, TEN_GIOI_TINH, TRANG_THAI, TuChoi, doc_chu, doc_ma
from .luat_goi_so import xep_thu_tu


def cac_luot_trong_ngay(conn, ngay):
    """Mọi lượt khám trong ngày, theo thứ tự vào hàng."""
    return conn.execute("""
        SELECT l.*, b.ho_ten,
               EXISTS (SELECT 1 FROM chi_dinh c WHERE c.luot_thuc_hien_id = l.id
                       AND c.loai = 'THINH_LUC' AND c.trang_thai = 'DA_LAM') AS da_thinh_luc,
               EXISTS (SELECT 1 FROM chi_dinh c WHERE c.luot_thuc_hien_id = l.id
                       AND c.loai = 'NOI_SOI' AND c.trang_thai = 'DA_LAM') AS da_noi_soi
        FROM luot_kham l JOIN benh_nhan b ON b.id = l.benh_nhan_id
        WHERE l.ngay = %s
        ORDER BY l.thu_tu_vao_hang
        """, (ngay,)).fetchall()


def xep_phong_1(cac_luot, vi_tri_vong):
    """Hàng chờ phòng 1 theo luật H, Q, H, V. Trả về danh sách (lượt khám, vị trí vòng sau khi gọi)."""
    cho = [luot for luot in cac_luot if luot["trang_thai"] == "CHO_P1"]
    return xep_thu_tu(cho, lambda luot: luot["hang_p1"], vi_tri_vong)


def xep_cac_hang(cac_luot, vi_tri_vong):
    """Hàng chờ của từng phòng, đúng thứ tự sẽ gọi. Hàng quầy thuốc gồm cả người đã được mời."""
    hang = {1: [luot for luot, _ in xep_phong_1(cac_luot, vi_tri_vong)]}
    for so, phong in PHONG.items():
        if so != 1:
            hien = (phong.cho, phong.trong) if so == 4 else (phong.cho,)
            hang[so] = [luot for luot in cac_luot if luot["trang_thai"] in hien]
    return hang


def tim_vi_tri(hang, luot_id):
    """Đứng thứ mấy trong hàng của mình, 0 nếu không đứng trong hàng nào."""
    for cac_luot in hang.values():
        for vi_tri, luot in enumerate(cac_luot, start=1):
            if luot["id"] == luot_id:
                return vi_tri
    return 0


def phong_hien_tai(trang_thai):
    return next((p.ma for p in PHONG.values() if trang_thai in (p.cho, p.trong)), "")


def queue_item(luot, vi_tri):
    """Đổi một lượt khám sang QueueItemDto."""
    da_quay_lai = luot["trang_thai"] == "CHO_P1" and luot["hang_p1"] == "Q"
    return {
        "visitId": str(luot["id"]),
        "queueNumber": luot["so_thu_tu"],
        "registrationType": "APPOINTMENT" if luot["loai_dang_ky"] == "H" else "WALK_IN",
        "patientId": str(luot["benh_nhan_id"]),
        "patientName": luot["ho_ten"],
        "currentRoom": phong_hien_tai(luot["trang_thai"]),
        "status": "RETURNED_ROOM1" if da_quay_lai else TRANG_THAI[luot["trang_thai"]][0],
        "queuePosition": vi_tri,
        "registeredAt": luot["dang_ky_luc"].isoformat(),
        "hasAudiometry": luot["da_thinh_luc"],
        "hasEndoscopy": luot["da_noi_soi"],
    }


def anh_chup(conn, ngay, _data):
    """SYNC_STATE: toàn bộ trạng thái trong ngày, dùng khi máy khách nối lại và khi phát cập nhật."""
    buoi = conn.execute("SELECT vi_tri_vong FROM buoi_kham WHERE ngay = %s", (ngay,)).fetchone()
    cac_luot = cac_luot_trong_ngay(conn, ngay)
    hang = xep_cac_hang(cac_luot, buoi["vi_tri_vong"] if buoi else 0)
    item = {luot["id"]: queue_item(luot, tim_vi_tri(hang, luot["id"])) for luot in cac_luot}
    dem = Counter(i["status"] for i in item.values())

    return {
        "allVisits": sorted(item.values(), key=lambda i: i["queueNumber"]),
        "room1Queue": [item[luot["id"]] for luot in hang[1]],
        "room2Queue": [item[luot["id"]] for luot in hang[2]],
        "room3Queue": [item[luot["id"]] for luot in hang[3]],
        "pharmacyQueue": [item[luot["id"]] for luot in hang[4]],
        "stats": {
            "totalRegistered": len(item),
            "waitingRoom1": dem["WAITING_ROOM1"],
            "inExamRoom1": dem["IN_EXAM_ROOM1"],
            "waitingRoom2": dem["WAITING_ROOM2"],
            "waitingRoom3": dem["WAITING_ROOM3"],
            "returnedRoom1": dem["RETURNED_ROOM1"],
            "waitingPharmacy": dem["WAITING_PHARMACY"],
            "completed": dem["COMPLETED"],
        },
    }


CAU_BENH_NHAN = """
    SELECT b.*,
           (SELECT array_agg(c.loai) FROM chi_dinh c
            WHERE c.benh_nhan_id = b.id AND c.trang_thai = 'TREO') AS chi_dinh_treo,
           (SELECT h.gio_hen FROM lich_hen h
            LEFT JOIN luot_kham l ON l.lich_hen_id = h.id
            WHERE h.benh_nhan_id = b.id
              AND l.id IS NULL
              AND h.gio_hen::date = CURRENT_DATE
            ORDER BY ABS(EXTRACT(EPOCH FROM (h.gio_hen - now())))
            LIMIT 1) AS gio_hen_hom_nay
    FROM benh_nhan b
    """


def chon_loai_lam_truoc(cac_loai):
    """Phải làm cả hai thì đo thính lực trước. Không có gì phải làm thì trả None."""
    return next((loai for loai in CAN_LAM_SANG if loai in (cac_loai or [])), None)


def patient_dto(benh_nhan):
    treo = chon_loai_lam_truoc(benh_nhan["chi_dinh_treo"])
    gio_hen = benh_nhan.get("gio_hen_hom_nay")
    return {
        "patientId": str(benh_nhan["id"]),
        "fullName": benh_nhan["ho_ten"],
        "birthYear": benh_nhan["nam_sinh"] or 0,
        "gender": TEN_GIOI_TINH.get(benh_nhan["gioi_tinh"], ""),
        "phone": benh_nhan["so_dien_thoai"] or "",
        "address": benh_nhan["dia_chi"] or "",
        "pendingOrderType": CAN_LAM_SANG[treo].ma if treo else "NONE",
        "hasAppointment": bool(gio_hen),
        "appointmentTime": gio_hen.isoformat() if gio_hen else None,
        "suggestedRegistrationType": "APPOINTMENT" if gio_hen else "WALK_IN",
    }


def lay_benh_nhan(conn, benh_nhan_id):
    benh_nhan = conn.execute(CAU_BENH_NHAN + "WHERE b.id = %s", (benh_nhan_id,)).fetchone()
    if benh_nhan is None:
        raise TuChoi("PATIENT_NOT_FOUND", "Không tìm thấy bệnh nhân.")
    return patient_dto(benh_nhan)


def tim_benh_nhan(conn, _ngay, data):
    """SEARCH_PATIENT: khớp mã hoặc số điện thoại xếp trước, rồi tới họ tên."""
    tu_khoa = doc_chu(data, "keyword")
    if not tu_khoa:
        raise TuChoi("INVALID_DATA", "Chưa nhập từ khóa tìm kiếm.")
    ds = conn.execute(CAU_BENH_NHAN + """
        WHERE b.id::text = %(tk)s OR b.so_dien_thoai = %(tk)s
              OR strpos(lower(b.ho_ten), lower(%(tk)s)) > 0
        ORDER BY (b.id::text = %(tk)s) DESC, (b.so_dien_thoai IS NOT DISTINCT FROM %(tk)s) DESC, b.id DESC
        LIMIT 50
        """, {"tk": tu_khoa}).fetchall()
    return {"patients": [patient_dto(b) for b in ds]}


def ho_so(conn, _ngay, data):
    """GET_PATIENT_HISTORY: toa thuốc, nội soi và thính lực của mọi lần khám, mới nhất trước."""
    benh_nhan_id = doc_ma(data, "patientId")
    toa = conn.execute("""
        SELECT t.* FROM toa_thuoc t JOIN luot_kham l ON l.id = t.luot_kham_id
        WHERE l.benh_nhan_id = %s ORDER BY t.ke_luc DESC, t.id DESC
        """, (benh_nhan_id,)).fetchall()
    return {
        "patient": lay_benh_nhan(conn, benh_nhan_id),
        "visits": [{
            "visitId": str(t["luot_kham_id"]),
            "visitDate": t["ke_luc"].isoformat(),
            **chi_tiet_toa(conn, t),
        } for t in toa],
        "endoscopyRecords": cac_ket_qua(conn, benh_nhan_id, "NOI_SOI", "description"),
        "audiometryRecords": cac_ket_qua(conn, benh_nhan_id, "THINH_LUC", "conclusion"),
    }


def chi_tiet_toa(conn, toa):
    """Phần toa thuốc dùng chung cho hồ sơ (phòng 1) và quầy thuốc."""
    thuoc = conn.execute(
        "SELECT * FROM toa_thuoc_chi_tiet WHERE toa_id = %s ORDER BY id", (toa["id"],)).fetchall()
    # Chỉ định cho lần sau là chỉ định không thực hiện trong chính lượt đã tạo ra nó.
    lan_sau = conn.execute("""
        SELECT loai FROM chi_dinh
        WHERE luot_tao_id = %s AND luot_thuc_hien_id IS DISTINCT FROM luot_tao_id
        """, (toa["luot_kham_id"],)).fetchone()
    tai_kham = toa["ngay_tai_kham"]
    return {
        "diagnosis": toa["chan_doan"],
        "followUpDate": f"{tai_kham.isoformat()}T00:00:00" if tai_kham else None,
        "nextVisitOrder": CAN_LAM_SANG[lan_sau["loai"]].ma if lan_sau else None,
        "prescriptionItems": [
            {"medicineName": t["ten_thuoc"], "dosage": t["cach_dung"], "quantity": t["so_luong"]}
            for t in thuoc],
    }


def cac_ket_qua(conn, benh_nhan_id, loai, ten_mo_ta):
    ds = conn.execute("""
        SELECT k.id, k.thuc_hien_luc, k.mo_ta, t.id AS tep_id, t.ten_goc, t.kich_thuoc, t.sha256
        FROM ket_qua k
        JOIN chi_dinh c ON c.id = k.chi_dinh_id
        JOIN tep_anh t ON t.ket_qua_id = k.id
        WHERE c.benh_nhan_id = %s AND c.loai = %s
        ORDER BY k.thuc_hien_luc DESC, k.id DESC
        """, (benh_nhan_id, loai)).fetchall()
    return [{
        "recordId": str(k["id"]),
        "performedAt": k["thuc_hien_luc"].isoformat(),
        ten_mo_ta: k["mo_ta"],
        "fileId": str(k["tep_id"]),
        "fileName": k["ten_goc"],
        "fileSize": k["kich_thuoc"],
        "sha256": k["sha256"],
    } for k in ds]
