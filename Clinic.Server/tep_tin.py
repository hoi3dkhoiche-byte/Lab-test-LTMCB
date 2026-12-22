"""Nhận tệp theo từng mảnh, kiểm tra SHA-256, rồi mới đặt vào kho.

Tệp đang nhận có đuôi .part. Chỉ khi đủ byte và đúng mã băm mới đổi sang tên
thật, nên trong kho không bao giờ có tệp dở dang.
"""
import hashlib
import os
import re
import uuid
from pathlib import Path

TOI_DA_TEP = 200 * 1024 * 1024


class LoiTep(Exception):
    def __init__(self, ma_loi: str, ly_do: str):
        super().__init__(ly_do)
        self.ma_loi = ma_loi
        self.ly_do = ly_do


class KhoTep:
    def __init__(self, thu_muc: str):
        self.thu_muc = Path(thu_muc)
        self.thu_muc.mkdir(parents=True, exist_ok=True)
        # Phần còn sót lại từ lần server bị tắt cứng; client sẽ gửi lại từ đầu.
        for sot in self.thu_muc.glob("*.part"):
            sot.unlink()

    def duong_dan(self, ten: str) -> Path:
        return self.thu_muc / ten


class TepDangNhan:
    def __init__(self, kho: KhoTep, ten_goc: str, kich_thuoc: int, sha256: str):
        if not isinstance(kich_thuoc, int) or not 0 < kich_thuoc <= TOI_DA_TEP:
            raise LoiTep("INVALID_FILE_SIZE", f"Kích thước tệp phải từ 1 đến {TOI_DA_TEP} byte")
        if not isinstance(sha256, str) or not re.fullmatch(r"[0-9a-fA-F]{64}", sha256):
            raise LoiTep("INVALID_HASH", "sha256 phải gồm 64 ký tự hex")
        if not isinstance(ten_goc, str) or not ten_goc:
            raise LoiTep("INVALID_FILE_NAME", "Thiếu tên tệp")
        self.ten_goc = re.split(r"[\\/]", ten_goc)[-1][:200]
        self.kich_thuoc = kich_thuoc
        self.sha256 = sha256.lower()
        # Tên trên đĩa do server đặt; chỉ giữ phần đuôi an toàn của tên client gửi.
        duoi = re.search(r"\.[A-Za-z0-9]{1,8}$", self.ten_goc)
        ten = uuid.uuid4().hex
        self.ten_luu = ten + (duoi.group().lower() if duoi else "")
        self._dich = kho.duong_dan(self.ten_luu)
        self._tam = kho.duong_dan(ten + ".part")
        self._f = open(self._tam, "wb")
        self._bam = hashlib.sha256()
        self._da_nhan = 0
        self._so_manh = 0
        self._loi: LoiTep | None = None

    def them_manh(self, chi_so: int, du_lieu: bytes) -> None:
        """Lỗi được giữ lại và báo khi kết thúc, vì mảnh tệp không có câu trả lời."""
        if self._loi:
            return
        if chi_so != self._so_manh:
            self._loi = LoiTep("INVALID_CHUNK", f"Đang chờ mảnh {self._so_manh}, nhận mảnh {chi_so}")
            return
        if self._da_nhan + len(du_lieu) > self.kich_thuoc:
            self._loi = LoiTep("INVALID_CHUNK", "Nhận nhiều dữ liệu hơn kích thước đã báo")
            return
        try:
            self._f.write(du_lieu)
        except OSError as e:
            self._loi = LoiTep("STORAGE_ERROR", f"Server không ghi được tệp: {e.strerror}")
            return
        self._bam.update(du_lieu)
        self._da_nhan += len(du_lieu)
        self._so_manh += 1

    def hoan_tat(self) -> None:
        try:
            if self._loi:
                raise self._loi
            if self._da_nhan != self.kich_thuoc:
                raise LoiTep("INCOMPLETE_FILE", f"Mới nhận {self._da_nhan}/{self.kich_thuoc} byte")
            if self._bam.hexdigest() != self.sha256:
                raise LoiTep("HASH_MISMATCH", "Tệp bị hỏng khi truyền, hãy gửi lại")
            self._f.flush()
            os.fsync(self._f.fileno())
            self._f.close()
            os.replace(self._tam, self._dich)
        except BaseException:
            self.huy()
            raise

    def huy(self) -> None:
        self._f.close()
        self._tam.unlink(missing_ok=True)

    def xoa(self) -> None:
        """Bỏ tệp đã nhận xong nhưng CSDL không ghi nhận."""
        self._dich.unlink(missing_ok=True)
