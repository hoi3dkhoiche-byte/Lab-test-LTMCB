"""BẢN GIẢ của phần B: đủ mọi action trong Clinic.Protocol để client C# chạy thông.

KHÔNG dùng khi demo. Khác bản thật:
- phòng 1 gọi theo thứ tự vào trước ra trước, chưa có vòng H -> Q -> H -> V;
- chưa đưa bệnh nhân có chỉ định cũ vào thẳng phòng 2/3 (D3);
- chưa chặn một bệnh nhân có hai lượt khám đang mở;
- bảng gộp cho gọn, chưa phải thiết kế CSDL cuối cùng.
"""
from psycopg.types.json import Json

from hop_dong import PHONG_1, PHONG_2, PHONG_3, QUAY_THUOC, TIEP_NHAN, VAI_TRO, KetQua, tu_choi

LENH_GHI = {
    "REGISTER_PATIENT": {TIEP_NHAN},
    "CALL_NEXT_ROOM1": {PHONG_1},
    "CALL_NEXT_ROOM2": {PHONG_2},
    "CALL_NEXT_ROOM3": {PHONG_3},
    "ORDER_AUDIOMETRY": {PHONG_1},
    "ORDER_ENDOSCOPY": {PHONG_1},
    "COMPLETE_EXAM": {PHONG_1},
    "SUBMIT_AUDIOMETRY": {PHONG_2},
    "SUBMIT_ENDOSCOPY": {PHONG_3},
    "CALL_PHARMACY": {QUAY_THUOC},
    "DISPENSE_MEDICINE": {QUAY_THUOC},
}
LENH_DOC = {"SEARCH_PATIENT": {TIEP_NHAN}, "GET_PATIENT_HISTORY": VAI_TRO}

# trạng thái -> phòng
PHONG = {
    "WAITING_ROOM1": PHONG_1, "RETURNED_ROOM1": PHONG_1, "IN_EXAM_ROOM1": PHONG_1,
    "WAITING_ROOM2": PHONG_2, "IN_ROOM2": PHONG_2,
    "WAITING_ROOM3": PHONG_3, "IN_ROOM3": PHONG_3,
    "WAITING_PHARMACY": QUAY_THUOC, "CALLED_PHARMACY": QUAY_THUOC, "COMPLETED": "",
}
DANG_LAM = {PHONG_1: "IN_EXAM_ROOM1", PHONG_2: "IN_ROOM2", PHONG_3: "IN_ROOM3"}


def khoi_tao(conn):
    conn.execute("""
        CREATE SEQUENCE IF NOT EXISTS gia_vao_hang;
        CREATE TABLE IF NOT EXISTS gia_benh_nhan (
            id serial PRIMARY KEY, ho_so jsonb NOT NULL
        );
        CREATE TABLE IF NOT EXISTS gia_luot (
            id         serial PRIMARY KEY,
            so         int NOT NULL UNIQUE,
            bn         int NOT NULL REFERENCES gia_benh_nhan,
            loai       text NOT NULL,
            trang_thai text NOT NULL DEFAULT 'WAITING_ROOM1',
            vao_hang   bigint NOT NULL DEFAULT nextval('gia_vao_hang'),
            luc        timestamptz NOT NULL DEFAULT now(),
            kham       jsonb
        );
        CREATE TABLE IF NOT EXISTS gia_ket_qua (
            id      serial PRIMARY KEY,
            luot    int NOT NULL REFERENCES gia_luot,
            loai    text NOT NULL,
            file_id uuid NOT NULL REFERENCES tep,
            mo_ta   text NOT NULL,
            luc     timestamptz NOT NULL DEFAULT now(),
            UNIQUE (luot, loai)
        )""")


# ---- đọc ----

def _luot(conn, dieu_kien="true", *ts):
    ds = conn.execute(f"""
        SELECT l.*, b.ho_so->>'fullName' AS ten,
               EXISTS (SELECT 1 FROM gia_ket_qua k WHERE k.luot = l.id AND k.loai = 'AUDIOMETRY') AS da_do,
               EXISTS (SELECT 1 FROM gia_ket_qua k WHERE k.luot = l.id AND k.loai = 'ENDOSCOPY') AS da_soi
        FROM gia_luot l JOIN gia_benh_nhan b ON b.id = l.bn
        WHERE {dieu_kien} ORDER BY l.vao_hang""", ts).fetchall()
    return ds


def _dto(l, vi_tri=0):
    return {"visitId": str(l["id"]), "queueNumber": l["so"], "registrationType": l["loai"],
            "patientId": f"BN{l['bn']:04d}", "patientName": l["ten"], "currentRoom": PHONG[l["trang_thai"]],
            "status": l["trang_thai"], "queuePosition": vi_tri, "registeredAt": l["luc"],
            "hasAudiometry": l["da_do"], "hasEndoscopy": l["da_soi"]}


def _benh_nhan(conn, ma):
    so = str(ma or "").upper().removeprefix("BN")
    b = conn.execute("SELECT * FROM gia_benh_nhan WHERE id = %s", (int(so),)).fetchone() if so.isdecimal() else None
    return b and _bn_dto(b)


def _bn_dto(b):
    return {**b["ho_so"], "patientId": f"BN{b['id']:04d}", "pendingOrderType": "NONE"}


def lay_hang_cho(conn):
    hang = {p: [] for p in (PHONG_1, PHONG_2, PHONG_3, QUAY_THUOC)}
    tat_ca, dem = [], {}
    for l in _luot(conn):
        dem[l["trang_thai"]] = dem.get(l["trang_thai"], 0) + 1
        trong_hang = l["trang_thai"] not in (*DANG_LAM.values(), "COMPLETED")
        phong = hang.get(PHONG[l["trang_thai"]])
        d = _dto(l, len(phong) + 1 if trong_hang else 0)
        tat_ca.append(d)
        if trong_hang:
            phong.append(d)
    tat_ca.sort(key=lambda d: d["queueNumber"])
    return {
        "allVisits": tat_ca, "room1Queue": hang[PHONG_1], "room2Queue": hang[PHONG_2],
        "room3Queue": hang[PHONG_3], "pharmacyQueue": hang[QUAY_THUOC],
        "stats": {
            "totalRegistered": len(tat_ca), "waitingRoom1": dem.get("WAITING_ROOM1", 0),
            "inExamRoom1": dem.get("IN_EXAM_ROOM1", 0), "waitingRoom2": dem.get("WAITING_ROOM2", 0),
            "waitingRoom3": dem.get("WAITING_ROOM3", 0), "returnedRoom1": dem.get("RETURNED_ROOM1", 0),
            "waitingPharmacy": dem.get("WAITING_PHARMACY", 0), "completed": dem.get("COMPLETED", 0)}}


# ---- xử lý ----

def xu_ly(conn, vai_tro, lenh, dl):
    if lenh == "REGISTER_PATIENT":
        return _dang_ky(conn, dl)
    if lenh == "SEARCH_PATIENT":
        tu = f"%{dl.get('keyword') or ''}%"
        ds = conn.execute("""
            SELECT * FROM gia_benh_nhan
            WHERE ho_so->>'fullName' ILIKE %s OR ho_so->>'phone' LIKE %s
               OR 'BN' || lpad(id::text, 4, '0') ILIKE %s
            ORDER BY id DESC LIMIT 20""", (tu, tu, tu)).fetchall()
        return KetQua(True, du_lieu={"patients": [_bn_dto(b) for b in ds]})
    if lenh == "GET_PATIENT_HISTORY":
        return _lich_su(conn, dl)
    if lenh.startswith("CALL_NEXT_ROOM"):
        return _goi_so(conn, vai_tro)

    # Các lệnh còn lại đều nhắm vào một lượt khám.
    if dl.get("visitId"):
        ds = _luot(conn, "l.id = %s", int(dl["visitId"])) if str(dl["visitId"]).isdecimal() else []
    else:
        ds = _luot(conn, "l.so = %s", dl.get("queueNumber"))
    if not ds:
        return tu_choi("VISIT_NOT_FOUND", "Không tìm thấy lượt khám này")
    l = ds[0]
    ten, tt = f"STT {l['so']}", l["trang_thai"]

    if lenh in ("ORDER_AUDIOMETRY", "ORDER_ENDOSCOPY"):
        do = lenh == "ORDER_AUDIOMETRY"
        if tt != "IN_EXAM_ROOM1":
            return tu_choi("INVALID_STATE", f"{ten} không đang khám ở phòng 1")
        if l["da_do" if do else "da_soi"]:
            return tu_choi("ORDER_ALREADY_DONE",
                           f"{ten} đã {'đo thính lực' if do else 'nội soi'} trong lần khám này, không chỉ định lại được")
        return _chuyen(conn, l, "WAITING_ROOM2" if do else "WAITING_ROOM3")

    if lenh in ("SUBMIT_AUDIOMETRY", "SUBMIT_ENDOSCOPY"):
        if tt != DANG_LAM[vai_tro]:
            return tu_choi("INVALID_STATE", f"{ten} không đang ở phòng này")
        if not conn.execute("SELECT 1 FROM tep WHERE file_id::text = %s", (dl.get("fileId"),)).fetchone():
            return tu_choi("FILE_NOT_FOUND", "Chưa nhận được tệp kết quả")
        conn.execute("INSERT INTO gia_ket_qua (luot, loai, file_id, mo_ta) VALUES (%s, %s, %s, %s)",
                     (l["id"], lenh.removeprefix("SUBMIT_"), dl["fileId"],
                      dl.get("conclusion") or dl.get("description") or ""))
        return _chuyen(conn, l, "RETURNED_ROOM1")

    if lenh == "COMPLETE_EXAM":
        if tt != "IN_EXAM_ROOM1":
            return tu_choi("INVALID_STATE", f"{ten} không đang khám ở phòng 1")
        conn.execute("UPDATE gia_luot SET kham = %s WHERE id = %s", (Json(dl), l["id"]))
        return _chuyen(conn, l, "WAITING_PHARMACY")

    if l["kham"] is None:
        return tu_choi("NO_PRESCRIPTION", f"{ten} chưa có toa thuốc, chưa thể phục vụ ở quầy thuốc")
    if lenh == "CALL_PHARMACY":
        if tt == "WAITING_PHARMACY":
            _chuyen(conn, l, "CALLED_PHARMACY", giu_cho=True)
        elif tt != "CALLED_PHARMACY":
            return tu_choi("INVALID_STATE", f"{ten} đã nhận thuốc")
        k = l["kham"]
        return KetQua(True, hang_cho_thay_doi=True, du_lieu={
            "visit": _dto(_luot(conn, "l.id = %s", l["id"])[0]), "diagnosis": k.get("diagnosis", ""),
            "prescriptionItems": k.get("prescriptionItems", []), "hasFollowUp": k.get("hasFollowUp", False),
            "followUpDate": k.get("followUpDate"), "nextVisitOrder": k.get("nextVisitOrder")})
    if tt != "CALLED_PHARMACY":     # DISPENSE_MEDICINE
        return tu_choi("INVALID_STATE", f"{ten} chưa được mời lấy thuốc" if tt == "WAITING_PHARMACY"
                       else f"{ten} đã nhận thuốc")
    return _chuyen(conn, l, "COMPLETED")


def _dang_ky(conn, dl):
    if not dl.get("fullName"):
        return tu_choi("MISSING_NAME", "Chưa nhập họ tên bệnh nhân")
    ho_so = {k: dl.get(k) for k in ("fullName", "birthYear", "gender", "phone", "address") if dl.get(k) is not None}
    bn = _benh_nhan(conn, dl.get("patientId"))
    if bn:
        bn = int(bn["patientId"][2:])
        conn.execute("UPDATE gia_benh_nhan SET ho_so = %s WHERE id = %s", (Json(ho_so), bn))
    else:
        bn = conn.execute("INSERT INTO gia_benh_nhan (ho_so) VALUES (%s) RETURNING id", (Json(ho_so),)).fetchone()["id"]
    l = conn.execute(
        "INSERT INTO gia_luot (so, bn, loai) SELECT coalesce(max(so), 0) + 1, %s, %s FROM gia_luot RETURNING *",
        (bn, dl.get("registrationType") or "WALK_IN")).fetchone()
    cho = conn.execute("SELECT count(*) AS n FROM gia_luot WHERE trang_thai IN ('WAITING_ROOM1', 'RETURNED_ROOM1')")
    return KetQua(True, hang_cho_thay_doi=True, du_lieu={
        "visitId": str(l["id"]), "patientId": f"BN{bn:04d}", "queueNumber": l["so"], "assignedRoom": PHONG_1,
        "queuePosition": cho.fetchone()["n"], "isDuplicateRetry": False, "message": "Đăng ký thành công"})


def _goi_so(conn, phong):
    dang = _luot(conn, "l.trang_thai = %s", DANG_LAM[phong])
    doi = not dang
    if doi:
        cho = _luot(conn, "l.trang_thai = ANY(%s)",
                    [t for t, p in PHONG.items() if p == phong and t != DANG_LAM[phong]])
        if not cho:
            return KetQua(True, du_lieu={"visit": None, "patient": None, "message": "Hàng chờ đang trống"})
        _chuyen(conn, cho[0], DANG_LAM[phong])
        dang = _luot(conn, "l.id = %s", cho[0]["id"])
    return KetQua(True, hang_cho_thay_doi=doi, du_lieu={
        "visit": _dto(dang[0]), "patient": _benh_nhan(conn, f"BN{dang[0]['bn']}"),
        "message": None if doi else "Bệnh nhân này đang ở trong phòng"})


def _chuyen(conn, luot, trang_thai, giu_cho=False):
    conn.execute("UPDATE gia_luot SET trang_thai = %s, "
                 "vao_hang = CASE WHEN %s THEN vao_hang ELSE nextval('gia_vao_hang') END WHERE id = %s",
                 (trang_thai, giu_cho, luot["id"]))
    return KetQua(True, du_lieu={"message": "Thành công"}, hang_cho_thay_doi=True)


def _lich_su(conn, dl):
    bn = _benh_nhan(conn, dl.get("patientId"))
    if not bn:
        return tu_choi("PATIENT_NOT_FOUND", "Không tìm thấy hồ sơ bệnh nhân")
    so = int(bn["patientId"][2:])
    kham = conn.execute("SELECT * FROM gia_luot WHERE bn = %s AND kham IS NOT NULL ORDER BY luc DESC", (so,))
    kq = {"AUDIOMETRY": [], "ENDOSCOPY": []}
    for k in conn.execute("""
            SELECT k.*, t.ten_goc, t.kich_thuoc, t.sha256
            FROM gia_ket_qua k JOIN gia_luot l ON l.id = k.luot JOIN tep t USING (file_id)
            WHERE l.bn = %s ORDER BY k.luc DESC""", (so,)):
        kq[k["loai"]].append({
            "recordId": str(k["id"]), "performedAt": k["luc"],
            "conclusion" if k["loai"] == "AUDIOMETRY" else "description": k["mo_ta"], "fileId": str(k["file_id"]),
            "fileName": k["ten_goc"], "fileSize": k["kich_thuoc"], "sha256": k["sha256"]})
    return KetQua(True, du_lieu={
        "patient": bn, "audiometryRecords": kq["AUDIOMETRY"], "endoscopyRecords": kq["ENDOSCOPY"],
        "visits": [{"visitId": str(l["id"]), "visitDate": l["luc"], "diagnosis": l["kham"].get("diagnosis", ""),
                    "nextVisitOrder": l["kham"].get("nextVisitOrder"), "followUpDate": l["kham"].get("followUpDate"),
                    "prescriptionItems": l["kham"].get("prescriptionItems", [])} for l in kham]})
