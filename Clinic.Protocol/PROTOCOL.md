# Đặc tả giao thức TCP — Phòng khám Tai Mũi Họng (Đề B)

Tài liệu này dùng chung giữa **Client (`Clinic.Client`)** và **Server (`Clinic.Server`)**. Toàn bộ giao tiếp chạy trực tiếp trên TCP Socket, không dùng SignalR / gRPC / WebSocket.

## 1. Cấu trúc đóng khung (Wire Framing)

Mỗi frame trên `NetworkStream` có cấu trúc:

```text
[4 byte Big-Endian PayloadLength][1 byte FrameType][PayloadBytes]
```

| `FrameType` | Giá trị | Nội dung `PayloadBytes` |
|---|---:|---|
| `Json` | `0x01` | Chuỗi UTF-8 JSON theo cấu trúc `ProtocolMessage` |
| `BinaryChunk` | `0x02` | `[16 byte TransferId GUID][4 byte Big-Endian ChunkIndex][Dữ liệu file <= 65536 byte]` |
| `Ping` | `0x03` | Rỗng (0 byte) |
| `Pong` | `0x04` | Rỗng (0 byte) |

- Giới hạn an toàn tối đa mỗi frame: `16 MB`.
- Client gửi `Ping` mỗi 5 giây; nếu không nhận được frame/`Pong` trong 12 giây sẽ tự ngắt socket và reconnect.

## 2. Envelope JSON (`ProtocolMessage`)

Tất cả các key JSON dùng `camelCase`, không phân biệt hoa thường khi deserialize.

```json
{
  "messageId": "guid-hex",
  "correlationId": "guid-hex",
  "idempotencyKey": "guid-hex-optional",
  "type": "request | response | push",
  "action": "REGISTER_PATIENT",
  "ok": true,
  "errorCode": null,
  "errorMessage": null,
  "data": {}
}
```

- `response` **bắt buộc** giữ nguyên `correlationId` của `request` tương ứng.
- Khi server từ chối nghiệp vụ (VD: chỉ định đo thính lực lần 2 ở D3, phát thuốc khi chưa có toa ở D7), trả `ok: false`, `errorCode`, và `errorMessage` rõ ràng bằng tiếng Việt để Client hiển thị.

## 3. Danh sách Actions

| Nhóm | Action | Request DTO | Response DTO | Kịch bản |
|---|---|---|---|---|
| Kết nối | `AUTH_STATION` | `AuthStationRequest` | `AuthStationResponse` | D4 |
| Đồng bộ | `SYNC_STATE` | `{}` | `ClinicStateSnapshotDto` | D4 |
| Quầy nhận bệnh | `SEARCH_PATIENT` | `SearchPatientRequest` | `SearchPatientResponse` | D3 |
| Quầy nhận bệnh | `REGISTER_PATIENT` | `RegisterPatientRequest` (+ `idempotencyKey`) | `RegisterPatientResponse` | D1, D3, D5 |
| Phòng 1 | `CALL_NEXT_ROOM1` | `{}` | `CallNextResponse` | D1, D2 |
| Phòng 1 | `GET_PATIENT_HISTORY` | `PatientHistoryRequest` | `PatientHistoryResponse` | D6 |
| Phòng 1 | `ORDER_AUDIOMETRY` | `OrderSubclinicalRequest` | `GenericOkResponse` | D2, D3 |
| Phòng 1 | `ORDER_ENDOSCOPY` | `OrderSubclinicalRequest` | `GenericOkResponse` | D3 |
| Phòng 1 | `COMPLETE_EXAM` | `CompleteExamRequest` | `GenericOkResponse` | D7 |
| Phòng 2 | `CALL_NEXT_ROOM2` | `{}` | `CallNextResponse` | D2 |
| Phòng 2 | `SUBMIT_AUDIOMETRY` | `SubmitAudiometryRequest` | `GenericOkResponse` | D2 |
| Phòng 3 | `CALL_NEXT_ROOM3` | `{}` | `CallNextResponse` | D3 |
| Phòng 3 | `SUBMIT_ENDOSCOPY` | `SubmitEndoscopyRequest` | `GenericOkResponse` | D3, D6 |
| Quầy thuốc | `CALL_PHARMACY` | `CallPharmacyRequest` | `CallPharmacyResponse` | D7 |
| Quầy thuốc | `DISPENSE_MEDICINE` | `DispenseMedicineRequest` | `GenericOkResponse` | D7 |
| Truyền file | `FILE_UPLOAD_START` | `FileUploadStartRequest` | `GenericOkResponse` | D6 |
| Truyền file | `FILE_UPLOAD_END` | `FileUploadEndRequest` | `FileUploadAckResponse` | D6 |
| Truyền file | `FILE_DOWNLOAD_REQUEST` | `FileDownloadRequest` | `GenericOkResponse` | D6 |

## 4. Server Push Events (`type = "push"`)

- `PUSH_STATE_UPDATED` — `data`: `ClinicStateSnapshotDto`
- `PUSH_QUEUE_UPDATED` — `data`: `ClinicStateSnapshotDto`
- `PUSH_NOTIFICATION` — `data`: `PushNotificationPayload`
- `FILE_DOWNLOAD_START` — `data`: `FileDownloadStartPush`
- `FILE_DOWNLOAD_END` — `data`: `FileDownloadEndPush`

## 5. Hợp đồng cho các kịch bản quan trọng

- **D4 (Tắt cứng Server):** Khi Client tự kết nối lại thành công, Client tự động gửi `AUTH_STATION` rồi `SYNC_STATE`. Server trả toàn bộ trạng thái hàng chờ được khôi phục từ CSDL.
- **D5 (Idempotency):** Với `REGISTER_PATIENT`, Server **bắt buộc** lưu `idempotencyKey` (unique constraint trong CSDL). Nếu nhận lại cùng `idempotencyKey`, trả `ok: true`, `isDuplicateRetry: true` cùng đúng `queueNumber` đã cấp trước đó.
- **D6 (Upload/Download file >= 2MB):**
  - Upload: Client gửi `FILE_UPLOAD_START` (kèm `transferId`, `fileSize`, `sha256`) -> gửi nhiều frame `BinaryChunk` (64KB/chunk) -> gửi `FILE_UPLOAD_END` -> Server verify SHA-256 và trả `FileUploadAckResponse` (`fileId`, `sha256`).
  - Download: Client gửi `FILE_DOWNLOAD_REQUEST` (`fileId`) -> Server push `FILE_DOWNLOAD_START` -> gửi các frame `BinaryChunk` -> push `FILE_DOWNLOAD_END`. Client verify SHA-256 trước khi hiển thị ảnh.
