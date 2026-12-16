#!/usr/bin/env python3
"""Создать синтетические MAVLink-кадры для автономных проверок Masha Pilot."""

import argparse
import struct
import sys
from pathlib import Path

try:
    from pymavlink import mavutil
    from pymavlink.dialects.v20 import ardupilotmega as mavlink
except ImportError as error:
    raise SystemExit("Нужен pymavlink версии 2.4.49: " + str(error))


def writer(system, component=1):
    """Создать независимый тестовый отправитель без транспорта."""
    return mavlink.MAVLink(None, srcSystem=system, srcComponent=component)


def save(folder, frames):
    """Записать новые файлы; существующие не перезаписывать."""
    for name, payload in frames.items():
        with (folder / name).open("xb") as output:
            output.write(payload)


def telemetry(folder):
    """Создать кадры состояния и повреждённый или подписанный образец."""
    main = writer(42)
    other = writer(8)
    hb = main.heartbeat_encode(2, 3, 0, 0, 3)
    armed = main.heartbeat_encode(2, 3, 128, 0, 4)
    mask = 0x1001002F
    status = main.sys_status_encode(mask, mask, mask & ~4, 500, 11800, -1, 50, 0, 0, 0, 0, 0, 0)
    hud = main.vfr_hud_encode(15.1, 12.5, 50, 25, 123.4, 1.0)
    hb1 = hb.pack(main, force_mavlink1=True)
    hb2 = hb.pack(main)
    damaged = bytearray(hb1)
    damaged[7] ^= 1
    # Подписанный флаг и фиктивная подпись без секретных ключей: кадр должен отклоняться.
    signed = bytearray(hb2)
    signed[2] |= 1
    checksum = mavutil.x25crc(bytes(signed[1:-2]))
    checksum.accumulate(bytes([50]))
    signed[-2:] = struct.pack("<H", checksum.crc)
    signed.extend(bytes(13))
    save(folder, {
        "hb1.bin": hb1, "hb2.bin": hb2, "armed.bin": armed.pack(main),
        "sys.bin": status.pack(main), "hud.bin": hud.pack(main),
        "other.bin": other.heartbeat_encode(2, 3, 0, 0, 3).pack(other),
        "bad.bin": bytes(damaged), "signed.bin": bytes(signed),
    })


def messages(folder):
    """Создать тексты, фрагменты UTF-8 и сообщения второго компонента."""
    main, other, child = writer(42), writer(8), writer(42, 154)
    long_text = ("PreArm: " + "a" * 41 + "Ж - compass calibration needed").encode("utf-8")
    child_text = ("Peripheral: " + "z" * 45 + " second component message").encode("utf-8")
    if long_text[49:51] != "Ж".encode("utf-8"):
        raise ValueError("Граница UTF-8 тестового сообщения изменилась")
    save(folder, {
        "hb.bin": main.heartbeat_encode(2, 3, 0, 0, 3).pack(main),
        "short.bin": main.statustext_encode(4, b"PreArm: GPS fix required").pack(main),
        "info.bin": main.statustext_encode(6, b"Calibration complete").pack(main, force_mavlink1=True),
        "other.bin": other.statustext_encode(3, b"PreArm: wrong system").pack(other),
        "long0.bin": main.statustext_encode(3, long_text[:50], id=7, chunk_seq=0).pack(main),
        "long1.bin": main.statustext_encode(3, long_text[50:], id=7, chunk_seq=1).pack(main),
        "missing1.bin": main.statustext_encode(4, b"missing first chunk", id=8, chunk_seq=1).pack(main),
        "child-short.bin": child.statustext_encode(6, b"Camera connected").pack(child),
        "child0.bin": child.statustext_encode(4, child_text[:50], id=7, chunk_seq=0).pack(child),
        "child1.bin": child.statustext_encode(4, child_text[50:], id=7, chunk_seq=1).pack(child),
    })


def main():
    """Создать две новые папки внутри указанного пустого каталога."""
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("output", type=Path, help="существующий пустой каталог для кадров")
    args = parser.parse_args()
    if not args.output.is_dir() or any(args.output.iterdir()):
        parser.error("укажите существующий пустой каталог; файлы не перезаписываются")
    try:
        first, second = args.output / "telemetry", args.output / "messages"
        first.mkdir()
        second.mkdir()
        telemetry(first)
        messages(second)
        print("Созданы синтетические кадры в:", first, "и", second)
    except (OSError, ValueError) as error:
        print("Не удалось создать кадры:", error, file=sys.stderr)
        return 1
    return 0


if __name__ == "__main__":
    raise SystemExit(main())
