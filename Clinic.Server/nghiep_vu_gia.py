"""BẢN GIẢ của phần B, để thử mạng và để nhóm client có server mà nối vào.

KHÔNG dùng khi demo. Khác bản thật:
- mọi phòng gọi theo thứ tự vào trước ra trước, chưa có vòng H -> Q -> H -> V;
- chưa có hồ sơ bệnh nhân, lịch hẹn, chỉ định cũ, nội dung kết quả.
"""
from hop_dong import PHONG_1, PHONG_2, PHONG_3, QUAY_THUOC, TIEP_NHAN, VAI_TRO, KetQua, tu_choi

LENH_GHI = {
    "DANG_KY": {TIEP_NHAN},
    "GOI_SO": {PHONG_1, PHONG_2, PHONG_3, QUAY_THUOC},
    "CHI_DINH": {PHONG_1},
    "HOAN_THANH": {PHONG_2, PHONG_3},
    "RA_TOA": {PHONG_1},
    "PHAT_THUOC": {QUAY_THUOC},
}
LENH_DOC = {"XEM_LUOT": VAI_TRO}

DANG_CHO = {PHONG_1: "CHO_P1", PHONG_2: "CHO_P2", PHONG_3: "CHO_P3", QUAY_THUOC: "CHO_THUOC"}
DANG_LAM = {PHONG_1: "DANG_KHAM", PHONG_2: "DANG_DO", PHONG_3: "DANG_NOI_SOI", QUAY_THUOC: "MOI_LAY_THUOC"}


def khoi_tao(conn):
    conn.execute("""
        CREATE SEQUENCE IF NOT EXISTS gia_vao_hang;
        CREATE TABLE IF NOT EXISTS gia_luot (
            luot_id    serial PRIMARY KEY,
            so_thu_tu  text NOT NULL UNIQUE,
            ho_ten     text NOT NULL,
            trang_thai text NOT NULL,
            vao_hang   bigint NOT NULL DEFAULT nextval('gia_vao_hang'),
            da_do      boolean NOT NULL DEFAULT false,
            da_noi_soi boolean NOT NULL DEFAULT false
        )""")


def xu_ly(conn, vai_tro, lenh, dl):
    if lenh == "DANG_KY":
        if not dl.get("ho_ten"):
            return tu_choi("THIEU_HO_TEN", "Chưa nhập họ tên")
        so = conn.execute("SELECT count(*) + 1 AS n FROM gia_luot").fetchone()["n"]
        luot = conn.execute(
            "INSERT INTO gia_luot (so_thu_tu, ho_ten, trang_thai) VALUES (%s, %s, 'CHO_P1') RETURNING *",
            (f"{'H' if dl.get('co_hen') else 'V'}{so:03d}", dl["ho_ten"])).fetchone()
        return KetQua(True, du_lieu=luot, hang_cho_thay_doi=True)

    if lenh == "GOI_SO":
        if conn.execute("SELECT 1 FROM gia_luot WHERE trang_thai = %s", (DANG_LAM[vai_tro],)).fetchone():
            return tu_choi("PHONG_DANG_BAN", "Hãy hoàn tất bệnh nhân hiện tại trước khi gọi người tiếp")
        luot = conn.execute(
            "SELECT luot_id FROM gia_luot WHERE trang_thai = %s ORDER BY vao_hang LIMIT 1",
            (DANG_CHO[vai_tro],)).fetchone()
        if luot is None:
            return tu_choi("HANG_CHO_TRONG", "Không còn ai trong hàng chờ")
        return _chuyen(conn, luot["luot_id"], DANG_LAM[vai_tro])

    luot = conn.execute("SELECT * FROM gia_luot WHERE luot_id = %s", (dl.get("luot_id"),)).fetchone()
    if luot is None:
        return tu_choi("KHONG_CO_LUOT", "Không tìm thấy lượt khám")
    if lenh == "XEM_LUOT":
        return KetQua(True, du_lieu=luot)
    if lenh == "PHAT_THUOC" and luot["trang_thai"] != "MOI_LAY_THUOC":
        return tu_choi("CHUA_CO_TOA_HOAC_CHUA_GOI", f"Không phát thuốc được khi đang ở {luot['trang_thai']}")
    if luot["trang_thai"] != DANG_LAM[vai_tro]:
        return tu_choi("SAI_TRANG_THAI", f"Bệnh nhân đang ở {luot['trang_thai']}, không ở phòng này")

    if lenh == "CHI_DINH":
        cot, dich = {"do_thinh_luc": ("da_do", "CHO_P2"), "noi_soi": ("da_noi_soi", "CHO_P3")}.get(
            dl.get("loai"), (None, None))
        if cot is None:
            return tu_choi("LOAI_SAI", "loai phải là do_thinh_luc hoặc noi_soi")
        if luot[cot]:
            return tu_choi("CHI_DINH_TRUNG", "Lần khám này đã thực hiện chỉ định đó rồi")
        return _chuyen(conn, luot["luot_id"], dich)
    if lenh == "HOAN_THANH":
        conn.execute("UPDATE gia_luot SET da_do = da_do OR %s, da_noi_soi = da_noi_soi OR %s WHERE luot_id = %s",
                     (vai_tro == PHONG_2, vai_tro == PHONG_3, luot["luot_id"]))
        return _chuyen(conn, luot["luot_id"], "CHO_P1")
    return _chuyen(conn, luot["luot_id"], {"RA_TOA": "CHO_THUOC", "PHAT_THUOC": "XONG"}[lenh])


def _chuyen(conn, luot_id, trang_thai):
    luot = conn.execute(
        "UPDATE gia_luot SET trang_thai = %s, vao_hang = nextval('gia_vao_hang') WHERE luot_id = %s RETURNING *",
        (trang_thai, luot_id)).fetchone()
    return KetQua(True, du_lieu=luot, hang_cho_thay_doi=True)


def lay_hang_cho(conn):
    hang = {t: [] for t in (*DANG_CHO.values(), *DANG_LAM.values())}
    for luot in conn.execute("SELECT * FROM gia_luot WHERE trang_thai <> 'XONG' ORDER BY vao_hang"):
        hang[luot["trang_thai"]].append(
            {"luot_id": luot["luot_id"], "so_thu_tu": luot["so_thu_tu"], "ho_ten": luot["ho_ten"],
             "vi_tri": len(hang[luot["trang_thai"]]) + 1})
    return hang
