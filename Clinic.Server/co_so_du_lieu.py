"""Transaction và chống xử lý trùng.

Mỗi lệnh ghi chạy trong đúng một transaction, gồm cả việc lưu request_id và câu
trả lời. Server chết trước commit: không có gì xảy ra. Chết sau commit: client
gửi lại cùng request_id và nhận đúng câu trả lời cũ.
"""
import hashlib
import json
import logging
import time

import psycopg
from psycopg.rows import dict_row

from giao_thuc import thanh_json
from hop_dong import KetQua, tu_choi

log = logging.getLogger("csdl")

BANG_PHAN_A = """
CREATE TABLE IF NOT EXISTS yeu_cau_da_xu_ly (
    request_id  uuid PRIMARY KEY,
    dau_van_tay text NOT NULL,
    tra_loi     json NOT NULL,
    tao_luc     timestamptz NOT NULL DEFAULT now()
);
CREATE TABLE IF NOT EXISTS tep (
    file_id    uuid PRIMARY KEY,
    ten_goc    text NOT NULL,
    duong_dan  text NOT NULL,
    kich_thuoc bigint NOT NULL,
    sha256     text NOT NULL,
    tao_luc    timestamptz NOT NULL DEFAULT now()
);
CREATE TABLE IF NOT EXISTS phien_ban_hang_cho (
    id        int PRIMARY KEY CHECK (id = 1),
    phien_ban bigint NOT NULL
);
INSERT INTO phien_ban_hang_cho VALUES (1, 0) ON CONFLICT DO NOTHING;
"""


# Client điền patientId vào form sau lần đăng ký đầu, nên lần bấm lại sẽ khác ở đúng
# trường này dù vẫn là một lần đăng ký.
KHONG_SO_SANH = {"REGISTER_PATIENT": {"patientId"}}


def _dau_van_tay(vai_tro: str, lenh: str, du_lieu: dict) -> str:
    bo = KHONG_SO_SANH.get(lenh, ())
    du_lieu = {k: v for k, v in du_lieu.items() if k not in bo}
    noi_dung = json.dumps([vai_tro, lenh, du_lieu], sort_keys=True, ensure_ascii=False)
    return hashlib.sha256(noi_dung.encode("utf-8")).hexdigest()


class CoSoDuLieu:
    """Chỉ được gọi từ một luồng duy nhất (luồng nghiệp vụ của server)."""

    SO_LAN_THU = 5

    def __init__(self, dsn: str, nghiep_vu):
        self._dsn = dsn
        self._nghiep_vu = nghiep_vu
        self._conn = None

    def khoi_tao(self) -> None:
        with self._ket_noi().transaction():
            self._conn.execute(BANG_PHAN_A)
            self._nghiep_vu.khoi_tao(self._conn)

    def _ket_noi(self) -> psycopg.Connection:
        if self._conn is None or self._conn.closed:
            self._conn = psycopg.connect(
                self._dsn, autocommit=True, row_factory=dict_row, connect_timeout=5)
        return self._conn

    def _chay(self, ham):
        """Chạy lại khi mất kết nối tới PostgreSQL.

        Chạy lại là an toàn kể cả khi không rõ commit đã xong chưa, vì lần sau
        sẽ thấy request_id đã lưu.
        """
        for lan in range(1, self.SO_LAN_THU + 1):
            try:
                return ham(self._ket_noi())
            except psycopg.OperationalError:
                con_song = self._conn is not None and not self._conn.closed
                if con_song or lan == self.SO_LAN_THU:
                    raise
                log.warning("Mất kết nối CSDL, thử lại lần %d", lan)
                time.sleep(0.5)

    # ---- các hàm server gọi ----

    def ghi(self, request_id: str, vai_tro: str, lenh: str, du_lieu: dict, ham=None) -> tuple[KetQua, dict | None]:
        """Chạy một lệnh ghi đúng một lần.

        Trả về (kết quả, hàng chờ mới hoặc None nếu hàng chờ không đổi).
        `ham(conn)` thay cho nghiep_vu.xu_ly với các lệnh của riêng phần A.
        """
        dau = _dau_van_tay(vai_tro, lenh, du_lieu)

        def mot_lan(conn):
            with conn.transaction() as tx:
                cu = conn.execute(
                    "SELECT dau_van_tay, tra_loi FROM yeu_cau_da_xu_ly WHERE request_id = %s",
                    (request_id,)).fetchone()
                if cu:
                    if cu["dau_van_tay"] != dau:
                        return tu_choi("IDEMPOTENCY_KEY_REUSED",
                                       "Mã yêu cầu này đã dùng cho thông tin khác. "
                                       "Nếu là bệnh nhân khác, hãy bấm 'BN mới' rồi đăng ký lại.")
                    if "isDuplicateRetry" in cu["tra_loi"]:
                        cu["tra_loi"]["isDuplicateRetry"] = True
                    return KetQua(True, du_lieu=cu["tra_loi"])

                kq = ham(conn) if ham else self._nghiep_vu.xu_ly(conn, vai_tro, lenh, du_lieu)
                if not kq.thanh_cong:
                    # Bỏ mọi thứ B đã ghi dở trước khi từ chối.
                    raise psycopg.Rollback(tx)

                tra_loi = thanh_json(kq.du_lieu or {})
                kq.du_lieu = json.loads(tra_loi)
                conn.execute(
                    "INSERT INTO yeu_cau_da_xu_ly (request_id, dau_van_tay, tra_loi) VALUES (%s, %s, %s)",
                    (request_id, dau, tra_loi))
                if kq.hang_cho_thay_doi:
                    conn.execute("UPDATE phien_ban_hang_cho SET phien_ban = phien_ban + 1")
            # Tới đây đã commit (hoặc đã rollback nếu bị từ chối).
            return kq

        kq = self._chay(mot_lan)
        hang_cho = None
        if kq.thanh_cong and kq.hang_cho_thay_doi:
            try:
                hang_cho = self.hang_cho()
            except Exception:
                # Lệnh đã commit: vẫn phải báo thành công dù chưa đọc được hàng chờ.
                log.exception("Đã commit nhưng không đọc được hàng chờ")
        return kq, hang_cho

    def doc(self, vai_tro: str, lenh: str, du_lieu: dict) -> KetQua:
        def mot_lan(conn):
            with conn.transaction():
                conn.execute("SET TRANSACTION READ ONLY")
                return self._nghiep_vu.xu_ly(conn, vai_tro, lenh, du_lieu)
        return self._chay(mot_lan)

    def hang_cho(self) -> dict:
        def mot_lan(conn):
            with conn.transaction():
                pb = conn.execute("SELECT phien_ban FROM phien_ban_hang_cho").fetchone()["phien_ban"]
                return {**self._nghiep_vu.lay_hang_cho(conn), "version": pb}
        return self._chay(mot_lan)

    def tim_tep(self, file_id: str) -> dict | None:
        return self._chay(lambda conn: conn.execute(
            "SELECT * FROM tep WHERE file_id = %s", (file_id,)).fetchone())
