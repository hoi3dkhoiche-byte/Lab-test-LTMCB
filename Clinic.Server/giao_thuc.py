"""Lớp đóng khung trên TCP.

TCP là luồng byte: một lần đọc có thể ra nửa gói hoặc nhiều gói dính nhau.
Mỗi khung vì vậy tự ghi độ dài của mình:

    [4 byte độ dài payload, big-endian][1 byte loại][payload]

Đặc tả chung với client: Clinic.Protocol/PROTOCOL.md.
"""
import asyncio
import json
import struct
import uuid
from datetime import date

LOAI_JSON = 1
LOAI_MANH = 2
LOAI_PING = 3
LOAI_PONG = 4

DAU_KHUNG = struct.Struct(">IB")   # độ dài payload, loại
DAU_MANH = struct.Struct(">16sI")  # transferId (GUID), chunkIndex

KICH_THUOC_MANH = 64 * 1024
TOI_DA_PAYLOAD = {
    LOAI_JSON: 16 * 1024 * 1024,
    LOAI_MANH: DAU_MANH.size + KICH_THUOC_MANH,
    LOAI_PING: 0,
    LOAI_PONG: 0,
}


class LoiGiaoThuc(Exception):
    """Khung sai định dạng. Không thể đọc tiếp luồng, phải đóng kết nối."""


def dong_khung(loai: int, payload: bytes) -> bytes:
    if len(payload) > TOI_DA_PAYLOAD[loai]:
        raise ValueError(f"Payload {len(payload)} byte vượt giới hạn của loại {loai}")
    return DAU_KHUNG.pack(len(payload), loai) + payload


def thanh_json(gia_tri) -> str:
    """Ngày giờ phải theo ISO 8601 có chữ T, nếu không DateTime của C# không đọc được."""
    return json.dumps(gia_tri, ensure_ascii=False,
                      default=lambda x: x.isoformat() if isinstance(x, date) else str(x))


def khung_json(tin: dict) -> bytes:
    return dong_khung(LOAI_JSON, thanh_json(tin).encode("utf-8"))


def khung_manh(transfer_id: uuid.UUID, chi_so: int, du_lieu: bytes) -> bytes:
    # bytes_le: thứ tự byte mà Guid.TryWriteBytes của .NET ghi ra.
    return dong_khung(LOAI_MANH, DAU_MANH.pack(transfer_id.bytes_le, chi_so) + du_lieu)


def tach_manh(payload: bytes) -> tuple[uuid.UUID, int, bytes]:
    if len(payload) < DAU_MANH.size:
        raise LoiGiaoThuc("Mảnh tệp quá ngắn")
    guid, chi_so = DAU_MANH.unpack_from(payload)
    return uuid.UUID(bytes_le=guid), chi_so, payload[DAU_MANH.size:]


async def doc_khung(reader: asyncio.StreamReader) -> tuple[int, bytes]:
    """Đọc đúng một khung. Ném IncompleteReadError khi bên kia đóng kết nối."""
    do_dai, loai = DAU_KHUNG.unpack(await reader.readexactly(DAU_KHUNG.size))
    if loai not in TOI_DA_PAYLOAD:
        raise LoiGiaoThuc(f"Loại khung không hợp lệ: {loai}")
    # Kiểm tra trước khi đọc, để một độ dài sai không làm server cấp phát hàng GB.
    if do_dai > TOI_DA_PAYLOAD[loai]:
        raise LoiGiaoThuc(f"Khung {do_dai} byte vượt giới hạn của loại {loai}")
    return loai, await reader.readexactly(do_dai)
