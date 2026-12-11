"""Verify 16 KiB ELF and ZIP alignment in signed Android APKs using stdlib."""
import argparse
import struct
from zipfile import ZIP_STORED, ZipFile

PAGE = 16384


def inspect(path):
    failures = []
    sqlite = False
    checked = 0
    with ZipFile(path) as apk, open(path, 'rb') as raw:
        for entry in apk.infolist():
            native = entry.filename.startswith('lib/') and entry.filename.endswith('.so')
            if entry.is_dir():
                continue
            if entry.compress_type == ZIP_STORED:
                raw.seek(entry.header_offset)
                header = raw.read(30)
                name_len, extra_len = struct.unpack_from('<HH', header, 26)
                offset = entry.header_offset + 30 + name_len + extra_len
                if offset % (PAGE if native else 4):
                    failures.append(f'{entry.filename}: ZIP offset {offset} unaligned')
            if not native:
                continue
            checked += 1
            b = apk.read(entry)
            if b[:6] != b'\x7fELF\x02\x01':
                failures.append(f'{entry.filename}: expected little-endian ELF64')
                continue
            phoff = struct.unpack_from('<Q', b, 32)[0]
            width, count = struct.unpack_from('<HH', b, 54)
            loads = []
            for i in range(count):
                kind, _, offset, vaddr, _, _, _, align = struct.unpack_from('<IIQQQQQQ', b, phoff + i * width)
                if kind == 1:
                    loads.append(align)
                    if align < PAGE or (vaddr - offset) % PAGE:
                        failures.append(f'{entry.filename}: PT_LOAD #{i} align={align:#x}, offset={offset:#x}, vaddr={vaddr:#x}')
            if not loads:
                failures.append(f'{entry.filename}: no PT_LOAD')
            if entry.filename.endswith('/libe_sqlite3.so'):
                sqlite = True
                print(f'{entry.filename}: PT_LOAD align={[hex(n) for n in loads]}')
    if not sqlite:
        failures.append('libe_sqlite3.so missing')
    for failure in failures:
        print(failure)
    print(f'{path}: {checked} native libraries, {len(failures)} findings')
    return not failures


if __name__ == '__main__':
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument('apk', nargs='+')
    args = parser.parse_args()
    raise SystemExit(0 if all([inspect(path) for path in args.apk]) else 1)
