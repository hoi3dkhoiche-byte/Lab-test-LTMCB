# Server phòng khám tai mũi họng

Cần Python 3.10 trở lên. Nếu dùng Anaconda, `python3` có thể là bản cũ: kiểm tra bằng `python3 --version`, và gọi thẳng bản mới như `python3.14`.

| Tệp | Người | Nội dung |
|---|---|---|
| `hop_dong.py` | chung | Hợp đồng giữa phần A và phần B |
| `giao_thuc.py` | A | Đóng khung gói tin |
| `may_chu.py` | A | Kết nối, chuyển lệnh, broadcast, heartbeat |
| `co_so_du_lieu.py` | A | Transaction, chống trùng `request_id` |
| `tep_tin.py` | A | Nhận ảnh, kiểm tra SHA-256 |
| `nghiep_vu_gia.py` | A | Bản giả của phần B, chỉ để thử |
| `nghiep_vu.py` | **B, chưa có** | Phần của Dũng, theo `hop_dong.py` |

Giao thức dùng chung với client: `Clinic.Protocol/PROTOCOL.md`. Cổng mặc định **5000**.

## Chạy thử (macOS/Linux)

```bash
python3.14 -m venv .venv && .venv/bin/pip install -r requirements-dev.txt
.venv/bin/python cong_cu/pg_tam.py
```

Cửa sổ khác:

```bash
PHONGKHAM_DSN=postgresql://postgres@127.0.0.1:55432/postgres .venv/bin/python may_chu.py --nghiep-vu nghiep_vu_gia
```

Cửa sổ khác nữa:

```bash
.venv/bin/python cong_cu/client_thu.py RECEPTION
```

## Chạy trên máy Windows khi demo

1. Cài PostgreSQL, tạo CSDL `phongkham`.
2. `py -m venv .venv`, rồi `.venv\Scripts\pip install -r requirements.txt`.
3. PowerShell: `$env:PHONGKHAM_DSN = "postgresql://postgres:MAT_KHAU@127.0.0.1/phongkham"`
4. `.venv\Scripts\python may_chu.py`, và cho phép cổng 5000 qua Windows Firewall.

## Kiểm thử

```bash
.venv/bin/python -m unittest discover -s kiem_thu
```

## Mẹo demo

- **D5, phần ngắt mạng:** chạy server với `--tre-tra-loi 5`. Server commit xong giữ câu trả lời 5 giây, đủ để rút mạng.
- **D6, so mã băm trên Windows:** `Get-FileHash uploads\<file_id>.jpg`. Mã mặc định là SHA-256.

## Sự cố thường gặp

- **Cổng 5000 đang bận trên macOS:** tắt AirPlay Receiver trong System Settings, hoặc chạy server với `--cong 5001` và đổi cổng ở màn hình mở đầu của client.
- **Lỗi thiếu cột hoặc bảng sau khi đổi code:** CSDL tạm còn cấu trúc cũ. Tắt server và PostgreSQL tạm, xóa thư mục `.pg_tam` rồi bật lại. Mọi dữ liệu thử sẽ mất.
