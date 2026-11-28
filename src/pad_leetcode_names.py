#!/usr/bin/env python3
"""Pad numbered LeetCode class and file names to five digits."""

import re
import sys
from pathlib import Path


def pad_name(name):
    return re.sub(r"^N([0-9]{1,4})(?=_)", lambda m: "N" + m[1].zfill(5), name)


def main(directory):
    files = [path for path in directory.iterdir() if path.is_file()]
    class_pattern = re.compile(r"\bclass\s+(N[0-9]{1,4}_[A-Za-z0-9_]+)")
    contents = {path: path.read_bytes() for path in files if path.suffix == ".cs"}
    names = {}
    for data in contents.values():
        for match in class_pattern.finditer(data.decode("utf-8")):
            name = match[1]
            names[name] = pad_name(name)

    destinations = {path: path.with_name(pad_name(path.name)) for path in files}
    for path, target in destinations.items():
        if target != path and target.exists():
            raise FileExistsError(f"Destination already exists: {target}")
    if len(set(destinations.values())) != len(destinations):
        raise ValueError("Multiple files would have the same destination")

    if names:
        identifiers = re.compile(r"\b(?:" + "|".join(map(re.escape, names)) + r")\b")
        for path, data in contents.items():
            text = data.decode("utf-8")
            updated = identifiers.sub(lambda m: names[m[0]], text).encode("utf-8")
            if updated != data:
                path.write_bytes(updated)

    renamed = 0
    for path, target in destinations.items():
        if path != target:
            path.rename(target)
            renamed += 1
    print(f"Updated {len(names)} class names and renamed {renamed} files.")


if __name__ == "__main__":
    main(Path(sys.argv[1]))