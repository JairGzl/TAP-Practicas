"""Validate native ARM32 libraries in SIGA Android APKs."""
import sys
import struct
import argparse
from zipfile import ZipFile

def inspect(path, requires_sqlite=False):
    failures = []
    with ZipFile(path) as apk:
        libraries = [
            name for name in apk.namelist()
            if name.startswith("lib/") and name.endswith(".so")
        ]

        if not libraries:
            failures.append("No native libraries found")

        for name in libraries:
            if not name.startswith("lib/armeabi-v7a/"):
                failures.append(f"Unexpected ABI: {name}")
                continue

            data = apk.read(name)

            if len(data) < 52 or data[:6] != b"\x7fELF\x01\x01":
                failures.append(f"Expected ELF32: {name}")
                continue

            machine = struct.unpack_from("<H", data, 18)[0]

            if machine != 40:
                failures.append(f"Expected ARM machine: {name}")



        if requires_sqlite and not any(
            name.endswith("/libe_sqlite3.so") for name in libraries
        ):
            failures.append("SQLite native library missing")

    for failure in failures:
        print("FAIL:", failure)

    print(f"{path}: {len(libraries)} libraries, {len(failures)} findings")
    return not failures

if __name__ == "__main__":
    parser = argparse.ArgumentParser()
    parser.add_argument("--sqlite", action="store_true")
    parser.add_argument("apk", nargs="+")
    args = parser.parse_args()
    raise SystemExit(0 if all([inspect(p, args.sqlite) for p in args.apk]) else 1)