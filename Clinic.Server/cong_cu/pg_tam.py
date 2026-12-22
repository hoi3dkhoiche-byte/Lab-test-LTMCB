"""Bật một PostgreSQL tạm để phát triển, không cần cài vào máy.

    python cong_cu/pg_tam.py        # chạy tới khi bấm Ctrl+C

Dữ liệu nằm trong .pg_tam/ và còn nguyên ở lần bật sau. Chỉ nghe trên máy này.
Khi demo hãy dùng PostgreSQL cài chính thức.
"""
import subprocess
import sys
from pathlib import Path

import pixeltable_pgserver

BIN = Path(pixeltable_pgserver.__file__).parent / "pginstall" / "bin"
GOC = Path(__file__).resolve().parent.parent


def tao_dsn(cong: int) -> str:
    return f"postgresql://postgres@127.0.0.1:{cong}/postgres"


def bat(thu_muc: Path, cong: int) -> subprocess.Popen:
    if not (thu_muc / "PG_VERSION").exists():
        subprocess.run([BIN / "initdb", "-D", thu_muc, "-U", "postgres", "-A", "trust", "-E", "UTF8", "--no-locale"],
                       check=True, stdout=subprocess.DEVNULL)
    return subprocess.Popen([BIN / "postgres", "-D", thu_muc, "-p", str(cong),
                             "-c", "listen_addresses=127.0.0.1", "-c", "unix_socket_directories="])


if __name__ == "__main__":
    cong = int(sys.argv[1]) if len(sys.argv) > 1 else 55432
    pg = bat(GOC / ".pg_tam", cong)
    print(f"PHONGKHAM_DSN={tao_dsn(cong)}", flush=True)
    try:
        sys.exit(pg.wait())
    except KeyboardInterrupt:
        pg.wait()
