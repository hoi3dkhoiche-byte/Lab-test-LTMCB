# Server phòng khám tai mũi họng

Cần Python 3.10 trở lên. Nếu dùng Anaconda, `python3` có thể là bản cũ: kiểm tra bằng `python3 --version`, và gọi thẳng bản mới như `python3.14`.

| Tệp | Nội dung |
|---|---|
| `may_chu.py` | Kết nối, phân quyền trạm, chuyển lệnh, broadcast, heartbeat |
| `giao_thuc.py` | Đóng khung gói tin theo `Clinic.Protocol/PROTOCOL.md` |
| `tep_tin.py` | Nhận ảnh, kiểm tra SHA-256 |
| `clinic_logic/` | Quy tắc khám, xếp hàng, transaction, chống trùng (xem `docs/giai-thich-code.md`) |
| `tao_du_lieu_mau.py` | Tạo dữ liệu demo |

`may_chu.py` chỉ gọi ba hàm của `PhongKham`: `xu_ly`, `luu_tep`, `tim_tep`. Lần đầu nối vào một CSDL trống, server tự chạy `db/schema.sql`.

## Chạy thử (macOS/Linux)

```bash
python3.14 -m venv .venv && .venv/bin/pip install -r requirements-dev.txt
.venv/bin/python cong_cu/pg_tam.py
```

Cửa sổ khác:

```bash
CLINIC_DB=postgresql://postgres@127.0.0.1:55432/postgres .venv/bin/python may_chu.py
```

Cửa sổ khác nữa:

```bash
.venv/bin/python cong_cu/client_thu.py RECEPTION
```

Muốn có sẵn 20 bệnh nhân và hồ sơ cũ để demo D3, D4, D6 thì chạy lệnh này **sau khi server đã chạy lần đầu và trước khi đăng ký ai**:

```bash
CLINIC_DB=postgresql://postgres@127.0.0.1:55432/postgres .venv/bin/python tao_du_lieu_mau.py
```

## Chạy trên máy Windows khi demo

1. Cài PostgreSQL, tạo CSDL `phongkham`.
2. `py -m venv .venv`, rồi `.venv\Scripts\pip install -r requirements.txt`.
3. PowerShell: `$env:CLINIC_DB = "host=localhost dbname=phongkham user=postgres password=MAT_KHAU"`
4. `.venv\Scripts\python may_chu.py`, và cho phép cổng 5000 qua Windows Firewall.

## Kiểm thử

```bash
.venv/bin/python -m unittest discover -s kiem_thu
```

Bộ này chạy server thật qua TCP và tự bật PostgreSQL tạm. Bộ kiểm thử riêng của `clinic_logic` cần một PostgreSQL đang chạy, và tự tạo rồi xóa CSDL riêng:

```bash
CLINIC_TEST_DB=postgresql://postgres@127.0.0.1:55432/postgres .venv/bin/python -m pytest
```

## Mẹo demo

- **D5, phần ngắt mạng:** chạy server với `--tre-tra-loi 5`. Server commit xong giữ câu trả lời 5 giây, đủ để rút mạng.
- **D6, so mã băm trên Windows:** lấy cột `duong_dan` trong `db/kiem_tra.sql`, rồi `Get-FileHash uploads\<duong_dan>`. Mã mặc định là SHA-256.

## Sự cố thường gặp

- **Cổng 5000 đang bận trên macOS:** tắt AirPlay Receiver trong System Settings, hoặc chạy server với `--cong 5001` và đổi cổng ở màn hình mở đầu của client.
