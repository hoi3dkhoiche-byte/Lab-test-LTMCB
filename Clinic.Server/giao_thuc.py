"""Lớp đóng khung trên TCP.

TCP là luồng byte: một lần đọc có thể ra nửa gói hoặc nhiều gói dính nhau.
Mỗi khung vì vậy tự ghi độ dài của mình:

    [4 byte độ dài payload, big-endian][1 byte loại][payload]
"""
import asyncio
import json
import struct

PHIEN_BAN = 1

LOAI_JSON = 1
LOAI_MANH = 2

DAU_KHUNG = struct.Struct(">IB")   # độ dài payload, loại
DAU_MANH = struct.Struct(">IQ")    # transfer_id, offset

KICH_THUOC_MANH = 64 * 1024
TOI_DA_PAYLOAD = {
    LOAI_JSON: 1024 * 1024,
    LOAI_MANH: DAU_MANH.size + KICH_THUOC_MANH,
}


class LoiGiaoThuc(Exception):
    """Khung sai định dạng. Không thể đọc tiếp luồng, phải đóng kết nối."""


def dong_khung(loai: int, payload: bytes) -> bytes:
    if len(payload) > TOI_DA_PAYLOAD[loai]:
        raise ValueError(f"Payload {len(payload)} byte vượt giới hạn của loại {loai}")
    return DAU_KHUNG.pack(len(payload), loai) + payload


def khung_json(tin: dict) -> bytes:
    return dong_khung(LOAI_JSON, json.dumps(tin, ensure_ascii=False, default=str).encode("utf-8"))


def khung_manh(transfer_id: int, offset: int, du_lieu: bytes) -> bytes:
    return dong_khung(LOAI_MANH, DAU_MANH.pack(transfer_id, offset) + du_lieu)


def tach_manh(payload: bytes) -> tuple[int, int, bytes]:
    if len(payload) < DAU_MANH.size:
        raise LoiGiaoThuc("Mảnh tệp quá ngắn")
    transfer_id, offset = DAU_MANH.unpack_from(payload)
    return transfer_id, offset, payload[DAU_MANH.size:]


async def doc_khung(reader: asyncio.StreamReader) -> tuple[int, bytes]:
    """Đọc đúng một khung. Ném IncompleteReadError khi bên kia đóng kết nối."""
    do_dai, loai = DAU_KHUNG.unpack(await reader.readexactly(DAU_KHUNG.size))
    if loai not in TOI_DA_PAYLOAD:
        raise LoiGiaoThuc(f"Loại khung không hợp lệ: {loai}")
    # Kiểm tra trước khi đọc, để một độ dài sai không làm server cấp phát hàng GB.
    if do_dai > TOI_DA_PAYLOAD[loai]:
        raise LoiGiaoThuc(f"Khung {do_dai} byte vượt giới hạn của loại {loai}")
    return loai, await reader.readexactly(do_dai)
