# Giao thức TCP (gửi nhóm client)

Cổng mặc định **9000**. Phiên bản giao thức: **1**.

## Khung

```
[4 byte độ dài payload, big-endian][1 byte loại][payload]
```

| Loại | Payload | Tối đa |
|---|---|---|
| 1 | JSON, UTF-8 | 1 MB |
| 2 | Mảnh tệp: `[4 byte transfer_id][8 byte offset][dữ liệu]`, big-endian | 64 KB dữ liệu |

Độ dài **không** tính 5 byte đầu. Khung sai thì server đóng kết nối.

## Tin JSON

```json
{"kind":"req","id":"<uuid>","cmd":"DANG_KY","data":{"ho_ten":"Nguyễn Văn A"}}
{"kind":"res","id":"<uuid>","ok":true,"data":{"so_thu_tu":"V001"}}
{"kind":"res","id":"<uuid>","ok":false,"error":{"code":"CHI_DINH_TRUNG","message":"..."}}
{"kind":"event","cmd":"HANG_CHO","data":{"phien_ban":12,"hang_cho":{}}}
```

- Ghép câu trả lời với yêu cầu bằng `id`. `HANG_CHO` có thể đến bất cứ lúc nào, kể cả trước câu trả lời.
- `HANG_CHO` chứa **toàn bộ** hàng chờ: vẽ lại cả màn hình, không cộng dồn.
- `ok:false` thì hiện `message` cho người dùng.

## Bốn việc client bắt buộc làm

1. **Gửi `HELLO` đầu tiên** sau mỗi lần nối: `{"vai_tro":"phong1","phien_ban":1}`.
   Vai trò: `tiep_nhan`, `phong1`, `phong2`, `phong3`, `quay_thuoc`. Câu trả lời là hàng chờ hiện tại.
2. **Gửi `PING` mỗi 5 giây.** Server ngắt client im lặng quá 15 giây.
3. **Tạo `id` một lần cho mỗi thao tác**, giữ lại tới khi có câu trả lời. Quá 5 giây chưa có trả lời hoặc mất mạng: nối lại, `HELLO`, rồi gửi lại **đúng `id` và `data` cũ**. Bấm lại nút khi chưa có trả lời cũng dùng `id` cũ. "Đăng ký 10 bệnh nhân" là 10 `id`.
4. **Tự nối lại** khi mất kết nối, 1 giây thử một lần.

Lỗi `LOI_HE_THONG` cũng gửi lại với `id` cũ. Các lỗi khác là từ chối, không tự gửi lại.

## Lệnh của phần mạng

| Lệnh | Vai trò | `data` gửi | `data` nhận |
|---|---|---|---|
| `HELLO` | mọi | `vai_tro`, `phien_ban` | `phien_ban`, `hang_cho` |
| `PING` | mọi | | |
| `LAY_HANG_CHO` | mọi | | `phien_ban`, `hang_cho` |
| `GUI_ANH_BAT_DAU` | phong2, phong3 | `ten_tep`, `kich_thuoc`, `sha256` (hex) | `transfer_id`, `kich_thuoc_manh` |
| `GUI_ANH_KET_THUC` | phong2, phong3 | `transfer_id` | `file_id`, `sha256` |
| `TAI_ANH` | phong1, 2, 3 | `file_id` | `transfer_id`, `file_id`, `ten_tep`, `kich_thuoc`, `sha256` |

**Gửi ảnh:** `BAT_DAU` → các mảnh theo thứ tự, offset từ 0 → `KET_THUC` → gửi `file_id` kèm lệnh nghiệp vụ. Mảnh không có câu trả lời; mọi lỗi báo ở `KET_THUC`. Mất mạng giữa chừng: gửi lại `KET_THUC` nếu đã gửi nó; nếu nhận `KHONG_CO_TEP` thì làm lại từ `BAT_DAU` với `id` mới.

**Tải ảnh:** sau câu trả lời, server gửi các mảnh cùng `transfer_id`, xen kẽ với tin khác. Đủ `kich_thuoc` byte là xong, rồi so `sha256`.

Khi gửi ảnh, client nên chạy nền và không khóa giao diện. Mỗi khung phải được ghi trọn vẹn: dùng một `SemaphoreSlim` quanh mỗi lần ghi khung, để `PING` không chen vào giữa một mảnh.

## Lệnh nghiệp vụ (đang là BẢN GIẢ, Dũng sẽ chốt)

| Lệnh | Vai trò | `data` gửi |
|---|---|---|
| `DANG_KY` | tiep_nhan | `ho_ten`, `co_hen` |
| `GOI_SO` | phong1, 2, 3, quay_thuoc | |
| `CHI_DINH` | phong1 | `luot_id`, `loai`: `do_thinh_luc` / `noi_soi` |
| `HOAN_THANH` | phong2, phong3 | `luot_id` |
| `RA_TOA` | phong1 | `luot_id` |
| `PHAT_THUOC` | quay_thuoc | `luot_id` |
| `XEM_LUOT` | mọi | `luot_id` |

## Mẫu C# (.NET 7 trở lên)

```csharp
static async Task GuiKhung(Stream s, SemaphoreSlim khoa, byte loai, byte[] payload)
{
    var khung = new byte[5 + payload.Length];
    BinaryPrimitives.WriteUInt32BigEndian(khung, (uint)payload.Length);
    khung[4] = loai;
    payload.CopyTo(khung, 5);
    await khoa.WaitAsync();
    try { await s.WriteAsync(khung); } finally { khoa.Release(); }
}

static async Task<(byte loai, byte[] payload)> DocKhung(Stream s)
{
    var dau = new byte[5];
    await s.ReadExactlyAsync(dau);
    var payload = new byte[BinaryPrimitives.ReadUInt32BigEndian(dau)];
    await s.ReadExactlyAsync(payload);
    return (dau[4], payload);
}
```
