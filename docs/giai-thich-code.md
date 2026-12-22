# Giải thích code phần logic

Phần logic nằm trong `Clinic.Server/clinic_logic`, viết bằng Python, dữ liệu lưu ở PostgreSQL.

## 1. Tóm tắt trong một phút

- Phần mạng nhận gói tin, gọi một hàm duy nhất là `xu_ly(action, data, idempotency_key)`, rồi gửi kết quả về máy khách.
- Phần logic kiểm tra lệnh có hợp lệ không, đổi trạng thái bệnh nhân, lưu vào CSDL và trả kết quả.
- **Mọi trạng thái đều nằm trong CSDL, không giữ gì trong RAM.** Vì vậy tắt cứng máy chủ rồi bật lại, hàng chờ vẫn nguyên.
- **Mỗi lệnh là một transaction, commit xong mới trả lời.** Máy khách đã nhận được số nghĩa là số đó đã nằm trên đĩa.
- **Các lệnh làm đổi hàng đợi chạy lần lượt**, nhờ khóa một dòng trong CSDL. Vì vậy hai quầy bấm cùng lúc không trùng số.

## 2. Các file

| File | Nhiệm vụ |
|---|---|
| `phong_kham.py` | Cửa vào: nhận lệnh, mở transaction, khóa, chống xử lý trùng |
| `luat_goi_so.py` | Luật H, Q, H, V. Chỉ tính toán, không đụng CSDL |
| `ghi.py` | Các lệnh làm đổi dữ liệu: đăng ký, gọi số, chỉ định, ra toa, phát thuốc... |
| `doc.py` | Các lệnh chỉ đọc: hàng chờ, tìm bệnh nhân, hồ sơ |
| `chung.py` | Bảng phòng và trạng thái, kết quả trả về, lỗi từ chối |

Ngoài ra:

| File | Nhiệm vụ |
|---|---|
| `db/schema.sql` | Tạo các bảng |
| `db/kiem_tra.sql` | Các truy vấn chạy trước mặt giảng viên |
| `Clinic.Server/tao_du_lieu_mau.py` | Tạo dữ liệu demo |
| `Clinic.Server/tests/` | 48 test, trong đó `test_kich_ban.py` đi theo D1 đến D7 |

## 3. Một lệnh đi qua code như thế nào

Ví dụ quầy nhận bệnh bấm "Đăng ký", máy khách gửi `REGISTER_PATIENT`:

1. Phần mạng gọi `PhongKham.xu_ly("REGISTER_PATIENT", data, idempotency_key)`.
2. `_chay` mượn một kết nối CSDL và mở transaction.
3. `_ghi` gọi `_mo_phien`, khóa dòng của ngày hôm nay trong bảng `buoi_kham` bằng `SELECT ... FOR UPDATE`. Lệnh ghi khác phải đợi ở đây.
4. `_ghi` tìm `idempotency_key` trong bảng `yeu_cau`. Có rồi thì trả lại kết quả cũ và dừng.
5. Chưa có thì tra bảng `LENH_GHI` để biết hàm cần gọi, ở đây là `ghi.dang_ky`.
6. `dang_ky` cấp số, thêm lượt khám, tính vị trí trong hàng.
7. `_ghi` lưu kết quả vào `yeu_cau`, **trong cùng transaction**.
8. Ra khỏi khối `with` thì commit, sau đó `xu_ly` mới trả kết quả.

Nếu ở bước nào lệnh không hợp lệ, code ném `TuChoi("MÃ_LỖI", "lý do")`. Transaction bị hủy toàn bộ, lý do được trả về cho máy khách. Vì vậy không bao giờ có dữ liệu ghi dở.

Lệnh chỉ đọc đi đường ngắn hơn: không khóa, không ghi. Nó dùng mức cô lập `REPEATABLE READ` để mọi câu `SELECT` trong lệnh cùng nhìn thấy một thời điểm.

## 4. Giải thích từng file

### 4.1. `luat_goi_so.py`

`VONG = ("H", "Q", "H", "V")` là vòng gọi. H là có hẹn, Q là quay lại, V là vãng lai.

**`xep_thu_tu(dang_cho, hang_cua, vi_tri_vong)`** là hàm quan trọng nhất:

1. Chia những người đang chờ vào ba hàng đợi H, Q, V, giữ nguyên thứ tự đến.
2. Bắt đầu từ ô `vi_tri_vong`, đi vòng qua bốn ô.
3. Ô nào có người thì lấy người đứng đầu hàng đó. Ô trống thì bỏ qua.
4. Lặp tới khi hết người. Kết quả là danh sách theo đúng thứ tự sẽ được gọi.

Mỗi người đi kèm vị trí vòng ngay sau khi gọi họ, để lưu lại cho lần gọi sau.

Cùng một hàm này dùng cho hai việc: **chọn người kế tiếp** (lấy người đầu danh sách) và **hiện đang đứng thứ mấy** (vị trí trong danh sách). Do đó màn hình không thể lệch với thứ tự gọi thật.

**`phan_loai(co_hen, gio_hen, bay_gio)`** quyết định H hay V. Có gửi giờ hẹn thì kiểm tra lệch tối đa 15 phút. Không gửi giờ hẹn thì tin lựa chọn của nhân viên quầy.

### 4.2. `chung.py`

- **`PHONG`**: mỗi phòng có trạng thái *chờ* và trạng thái *đã được gọi*. Ví dụ phòng 1 là `CHO_P1` và `DANG_KHAM`. Nhờ bảng này, một hàm `goi_phong` dùng được cho cả ba phòng.
- **`TRANG_THAI`**: đổi tên trạng thái trong CSDL sang tên trong giao thức, kèm câu tiếng Việt để ghép vào lý do từ chối.
- **`CAN_LAM_SANG`**: đo thính lực ở phòng 2, nội soi ở phòng 3.
- **`KetQua`**: thứ trả về cho phần mạng. `co_thay_doi = True` nghĩa là cần phát trạng thái mới cho mọi máy khách.
- **`TuChoi`**: lỗi nghiệp vụ, gồm mã lỗi và lý do.

### 4.3. `phong_kham.py`

- **`LENH_DOC`, `LENH_GHI`**: hai bảng tra từ tên lệnh sang hàm xử lý. Thêm lệnh mới chỉ cần thêm một dòng.
- **`xu_ly`**: phân loại lệnh đọc hay ghi.
- **`_chay`**: nơi duy nhất mở transaction và bắt lỗi.
- **`_ghi`**: khóa, tìm mã cũ, chạy lệnh, lưu mã.
- **`_mo_phien`**: khóa dòng `buoi_kham` của hôm nay, đọc số cuối và vị trí vòng.
- **`luu_tep`**: phần mạng gọi sau khi nhận xong ảnh. Lưu đường dẫn, kích thước, mã băm.
- **`tim_tep`**: phần mạng gọi khi máy khách xin tải ảnh.

**Vì sao khóa trước rồi mới tìm mã cũ?** Nếu tìm trước, hai yêu cầu cùng mã đến một lúc sẽ cùng thấy "chưa có" và cấp hai số. Khóa trước thì yêu cầu thứ hai phải đợi yêu cầu thứ nhất commit, nên chắc chắn thấy mã đó.

### 4.4. `ghi.py`

| Hàm | Lệnh | Việc chính |
|---|---|---|
| `dang_ky` | `REGISTER_PATIENT` | Lưu hồ sơ, cấp số, chọn phòng đầu tiên |
| `goi_phong` | `CALL_NEXT_ROOM1`, `2`, `3` | Chọn người kế tiếp |
| `chi_dinh` | `ORDER_AUDIOMETRY`, `ORDER_ENDOSCOPY` | Kiểm tra chưa làm, rồi chuyển phòng |
| `nop_ket_qua` | `SUBMIT_AUDIOMETRY`, `SUBMIT_ENDOSCOPY` | Lưu kết quả, gắn ảnh, cho quay lại phòng 1 |
| `hoan_tat_kham` | `COMPLETE_EXAM` | Lưu toa, hẹn tái khám, chỉ định lần sau |
| `goi_lay_thuoc` | `CALL_PHARMACY` | Mời người đứng đầu hàng quầy thuốc |
| `phat_thuoc` | `DISPENSE_MEDICINE` | Kiểm tra có toa, hoàn tất lượt khám |
| `bao_vang` | `MARK_ABSENT` | Xuống cuối hàng, vắng ba lần thì hủy |
| `huy_luot` | `CANCEL_VISIT` | Bệnh nhân bỏ về |

Hai hàm nhỏ được dùng ở khắp nơi:

- **`phai_dang_o(luot, phong)`**: từ chối nếu bệnh nhân không ở đúng phòng.
- **`chuyen(phien, luot, trang_thai)`**: chỗ duy nhất đổi trạng thái của một lượt khám. Chuyển vào hàng chờ thì lấy số `thu_tu_vao_hang` mới, tức là đứng cuối hàng đó.

**Vì sao bấm gọi khi phòng đang có người lại trả về chính người đó?** Giả sử máy chủ đã gọi STT 5 nhưng mất mạng trước khi trả lời. Nếu lần bấm sau gọi người khác, STT 5 sẽ bị bỏ quên trong phòng. Trả lại đúng STT 5 thì bác sĩ làm tiếp được.

### 4.5. `doc.py`

- **`cac_luot_trong_ngay`**: đọc mọi lượt khám trong ngày bằng một câu truy vấn, theo thứ tự vào hàng.
- **`xep_cac_hang`**: chia thành bốn hàng chờ. Phòng 1 theo luật vòng, ba nơi còn lại theo thứ tự vào hàng.
- **`anh_chup`**: trả lời `SYNC_STATE`, gồm mọi hàng chờ và số liệu thống kê.
- **`tim_benh_nhan`**: tìm theo mã, số điện thoại hoặc họ tên. Khớp mã xếp trước.
- **`ho_so`**: toa thuốc, nội soi, thính lực của mọi lần khám, mới nhất trước.

## 5. Các bảng trong CSDL

| Bảng | Lưu gì | Điểm cần nhớ |
|---|---|---|
| `benh_nhan` | Hồ sơ | |
| `lich_hen` | Giờ hẹn | Chỉ có khi máy khách gửi giờ hẹn |
| `buoi_kham` | Mỗi ngày một dòng: số cuối đã cấp, vị trí vòng | Dòng dùng để khóa |
| `luot_kham` | Một lần đến khám: số thứ tự, trạng thái, hàng con | Bảng trung tâm |
| `chi_dinh` | Chỉ định đo hoặc nội soi | `TREO`, `CAN_LAM`, `DA_LAM` |
| `ket_qua` | Mô tả và thời gian thực hiện | |
| `tep_anh` | Đường dẫn, kích thước, SHA-256 | Ảnh nằm trên đĩa, không nằm trong CSDL |
| `phieu_kham` | Triệu chứng, chẩn đoán mỗi lần vào phòng 1 | |
| `toa_thuoc`, `toa_thuoc_chi_tiet` | Toa và từng thuốc | |
| `yeu_cau` | Mã yêu cầu và kết quả đã trả | Chống xử lý trùng |
| `nhat_ky` | Mọi lần đổi trạng thái | Trigger tự ghi |

CSDL tự chặn thêm một lớp, kể cả khi code có lỗi:

- `UNIQUE (ngay, so_thu_tu)`: không trùng số trong ngày.
- `UNIQUE (luot_thuc_hien_id, loai)`: mỗi loại chỉ làm một lần trong một lượt khám.
- `uq_mot_nguoi_mot_phong`: phòng 1, 2, 3 mỗi phòng một người.
- `uq_luot_dang_mo`: mỗi bệnh nhân một lượt đang mở trong ngày.

### Đường đi của trạng thái

| Từ | Đến | Khi nào |
|---|---|---|
| (mới đăng ký) | `CHO_P1` | Không có chỉ định cũ |
| (mới đăng ký) | `CHO_P2` hoặc `CHO_P3` | Còn chỉ định cũ |
| `CHO_P1` | `DANG_KHAM` | Bác sĩ phòng 1 gọi |
| `DANG_KHAM` | `CHO_P2` hoặc `CHO_P3` | Có chỉ định |
| `DANG_KHAM` | `CHO_THUOC` | Ra toa |
| `CHO_P2` | `DANG_DO` | Phòng 2 gọi |
| `CHO_P3` | `DANG_NOI_SOI` | Phòng 3 gọi |
| `DANG_DO`, `DANG_NOI_SOI` | `CHO_P1`, hàng Q | Lưu kết quả xong |
| `DANG_DO`, `DANG_NOI_SOI` | Phòng còn lại | Vẫn còn một chỉ định chưa làm |
| `CHO_THUOC` | `MOI_LAY_THUOC` | Quầy thuốc gọi |
| `MOI_LAY_THUOC` | `HOAN_TAT` | Phát thuốc |
| Đã được gọi mà vắng | Hàng chờ trước đó | Vắng lần 1, lần 2 |
| Mọi trạng thái chưa kết thúc | `DA_HUY` | Hủy lượt, hoặc vắng lần 3 |

Trạng thái nào cũng có đường ra, trừ `HOAN_TAT` và `DA_HUY` là đã kết thúc.

## 6. Từng kịch bản demo

### D1. Người có hẹn và người vãng lai

- **Code:** `xep_thu_tu` trong `luat_goi_so.py`.
- **Lượt một:** đăng ký xen kẽ H, V, H, V, H, V thì gọi theo STT **1, 3, 2, 5, 4, 6**.
- **Lượt hai:** hai người vãng lai và mười người có hẹn. Hai người vãng lai được gọi ở lượt **3 và 6**, trong cam kết là 4 và 8.
- **Lưu ý:** đăng ký xong hết rồi mới bấm gọi thì mới khớp cách tính trên giấy. Vòng phải đang ở ô đầu, tức là hôm đó chưa gọi ai.
- **Đối chiếu:** truy vấn D1 trong `db/kiem_tra.sql`.

### D2. Quay lại phòng 1

- **Code:** cuối hàm `nop_ket_qua`, chuyển về `CHO_P1` với `hang_p1 = "Q"`.
- **Nói:** người quay lại có hàng riêng nên không phải xếp sau người mới. Nhưng họ chỉ được một trong bốn ô, nên người mới không bị bỏ quên.
- **Con số cam kết:** người thứ k của hàng V hoặc Q được gọi sau tối đa 4k lượt, hàng H tối đa 2k lượt.
- **Thấy trên màn hình:** `queuePosition` trong danh sách, và câu trả lời khi lưu kết quả, ví dụ "STT 1 đứng thứ 2 trong hàng chờ phòng 1".

### D3. Chỉ định cũ và từ chối đo lần hai

- **Vào thẳng phòng 2 hoặc 3:** trong `dang_ky`, tìm chỉ định `TREO` của bệnh nhân, chuyển sang `CAN_LAM` và chọn phòng theo đó.
- **Từ chối lần hai:** trong `chi_dinh`, tìm kết quả cùng loại của chính lượt khám này. Có rồi thì từ chối kèm giờ đã làm, ví dụ "STT 1 đã đo thính lực lúc 14:05 trong lần khám này, không thể chỉ định thêm."
- Lần đo đến từ chỉ định cũ cũng được tính là đã làm trong lần khám này.

### D4. Tắt cứng máy chủ

- **Code:** không có đoạn "khôi phục" nào, vì không có gì trong RAM để mất. Máy khách nối lại gửi `SYNC_STATE`, `anh_chup` đọc thẳng từ CSDL.
- **Vị trí trong hàng** giữ nguyên nhờ `luot_kham.thu_tu_vao_hang` và `buoi_kham.vi_tri_vong`. Nếu chỉ lưu danh sách mà quên vị trí vòng, thứ tự gọi sẽ sai sau khi bật lại.
- Lệnh đang chạy dở lúc bị tắt thì PostgreSQL tự hủy, coi như chưa xảy ra.

### D5. Bấm nhiều lần và đúng một lần

- **Ba lần bấm một số:** máy khách giữ nguyên `idempotencyKey` khi bấm lại. `_ghi` tìm thấy mã trong `yeu_cau` nên trả lại số cũ, kèm `isDuplicateRetry = true`.
- **Tăng đúng 20 người:** lưu bệnh nhân và lưu mã nằm trong một transaction. Tắt máy lúc nào cũng chỉ có hai khả năng: có cả hai, hoặc không có gì. Gửi lại thì lần đầu trả số cũ, lần sau đăng ký mới. Cả hai đều ra đúng một người.
- **Test:** `test_d5_tat_cung_giua_chung_roi_gui_lai_tang_dung_hai_muoi` tắt cứng tiến trình thật giữa lúc đăng ký rồi gửi lại.

### D6. Ảnh nội soi

- Phần truyền ảnh thuộc phần mạng. Phần logic lưu đường dẫn, mã băm và ghép ảnh vào hồ sơ.
- **Gọi số không bị đứng:** trong lúc ảnh đang truyền, phần logic chưa được gọi nên không giữ khóa nào.
- **Không nhầm ảnh:** `nop_ket_qua` chỉ nhận ảnh đã tải lên cho đúng lượt khám và đúng loại đó.
- **Hồ sơ:** hàm `ho_so` trả kết quả lần này và các lần trước, kèm thời gian.

### D7. Quầy thuốc và tổng kết

- **Từ chối phát thuốc:** `phat_thuoc` chỉ chấp nhận trạng thái `MOI_LAY_THUOC`. Người đang chờ phòng 1 nhận câu "STT 1 đang chờ phòng 1, chưa có toa thuốc nên không thể phát thuốc."
- **Tổng kết:** ba truy vấn D7 trong `db/kiem_tra.sql`: đếm theo trạng thái kèm đường đi tiếp, tổng khớp với số đã cấp, và tìm người bị kẹt.

## 7. Câu hỏi giảng viên có thể hỏi

**Vì sao không cho người quay lại lên đầu hàng?**
Khi có dòng người quay lại liên tục, người mới sẽ không bao giờ tới lượt.

**Vì sao không cho họ xuống cuối hàng?**
Họ đã chờ một lần rồi. Xuống cuối là chờ hai lượt đầy đủ, dù đến từ sáng sớm.

**Luật này có điểm yếu không?**
Có. Khi cả ba hàng đều đông, hàng Q chỉ được 1 trong 4 lượt. Nếu hơn một phần ba số người khám lần đầu bị chỉ định đi đo, hàng Q sẽ dài dần. Cam kết 4k vẫn đúng nhưng k lớn hơn. Nhóm chấp nhận điều này để người mới không bị bỏ quên.

**Khóa cả buổi khám có chậm không?**
Khóa chỉ giữ trong lúc chạy vài câu SQL. Một phòng khám có năm máy khách nên không đáng kể. Đổi lại, code đơn giản và chắc chắn không trùng số.

**Vì sao không dùng khóa `threading.Lock` trong Python?**
Khóa đó chỉ có tác dụng trong một tiến trình. Khóa trong CSDL vẫn đúng khi có hai máy chủ cùng chạy.

**Vì sao không dùng `SERIAL` hoặc sequence để cấp số thứ tự?**
Sequence không trả lại số khi transaction bị hủy, nên số thứ tự sẽ bị thủng. Số lấy từ `buoi_kham.so_cuoi` thì liên tục.

**Còn `thu_tu_vao_hang` lại dùng sequence?**
Cột này chỉ cần tăng dần để so trước sau, thủng số không ảnh hưởng.

**Vì sao không lưu ảnh trong CSDL?**
Ảnh lớn làm CSDL phình to và chậm. Lưu trên đĩa thì chạy lệnh băm trực tiếp lên tệp được, đúng như D6 yêu cầu.

**Mất điện ngay sau khi commit thì sao?**
Ở chế độ mặc định, PostgreSQL ghi nhật ký giao dịch xuống đĩa trước khi báo commit xong.

**Làm sao chống SQL injection?**
Mọi giá trị đều truyền qua tham số `%s`, không nối chuỗi vào câu SQL.

## 8. Cách chạy

Các lệnh chạy trong PowerShell, từ thư mục gốc của repo.

Cài đặt một lần:

```powershell
cd Clinic.Server
py -3.12 -m venv .venv
.venv\Scripts\pip install -r requirements.txt
```

Tạo dữ liệu mẫu, dùng khi demo D3, D4 và D6. Script từ chối chạy nếu hôm nay đã có lượt khám:

```powershell
$env:CLINIC_DB = "host=localhost dbname=phongkham user=postgres password=MAT_KHAU"
.venv\Scripts\python tao_du_lieu_mau.py
```

Chạy test. Test tạo CSDL riêng rồi xóa, không đụng tới `phongkham`:

```powershell
$env:CLINIC_TEST_DB = "host=localhost dbname=postgres user=postgres password=MAT_KHAU"
.venv\Scripts\python -m pytest
```

Xóa sạch dữ liệu để demo lại từ đầu. Lệnh này **xóa toàn bộ** bệnh nhân và lượt khám:

```sql
TRUNCATE benh_nhan, lich_hen, buoi_kham, luot_kham, chi_dinh, ket_qua, tep_anh, phieu_kham,
         toa_thuoc, toa_thuoc_chi_tiet, yeu_cau, nhat_ky RESTART IDENTITY;
```

## 9. Phần mạng ghép vào như thế nào

```python
from clinic_logic import PhongKham

phong_kham = PhongKham("host=localhost dbname=phongkham user=postgres password=...")

ket_qua = phong_kham.xu_ly(tin["action"], tin.get("data"), tin.get("idempotencyKey"))
# Trả về máy khách: ok, data, errorCode, errorMessage lấy từ ket_qua
if ket_qua.co_thay_doi:
    anh = phong_kham.xu_ly("SYNC_STATE").data
    # Phát PUSH_STATE_UPDATED với dữ liệu anh cho mọi máy khách
```

- `xu_ly` gọi được từ nhiều luồng và không ném lỗi ra ngoài. Nếu máy chủ dùng `asyncio` thì gọi qua `asyncio.to_thread`.
- Nhận xong ảnh: kiểm tra SHA-256, ghi ra đĩa với tên không trùng, rồi gọi `luu_tep(...)`. Kết quả đúng dạng `FileUploadAckResponse`.
- Máy khách xin ảnh: gọi `tim_tep(file_id)`, lấy `path` để đọc tệp. Không gửi `path` về máy khách.
- `AUTH_STATION` và các lệnh `FILE_...` do phần mạng tự xử lý.

## 10. Giới hạn hiện tại

- Giao thức và giao diện chưa có giờ hẹn. Nếu máy khách gửi thêm `appointmentTime`, luật 15 phút tự có tác dụng. Hiện tại nhân viên quầy tự đối chiếu giờ rồi chọn "có hẹn".
- Giao thức và giao diện chưa có `MARK_ABSENT` và `CANCEL_VISIT`. Phần logic đã hỗ trợ.
- Đặc tả viết số dạng `H-007`, còn màn hình hiện số `7` và cột "Có hẹn" riêng.
- Lượt khám bỏ dở qua ngày hôm sau không tự hủy, phải gọi `CANCEL_VISIT`.
