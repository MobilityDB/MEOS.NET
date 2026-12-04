"""
Hold each port under Examples to the output of the C program it ports.

Examples/<name>.cs ports MobilityDB's meos/examples/<name>.c. For each port this builds the
C program against the installed libmeos (found through pkg-config), runs it and the port in
UTC from one copy of meos/examples (the directory whose data/ both read and write), and fails
when the two print anything different, the C program's elapsed-time line aside, since no two
runs share it.

No tool of this repository runs a program, so this one is laid out as its twin in PyMEOS,
tools/compare_examples.py, whose #printed and #main it mirrors; GoMEOS's
tools/compare-examples.sh holds the Go ports to the same C programs.

Usage: python3 tools/compare_examples.py <MobilityDB checkout>
The Examples project must be built first (dotnet build MEOS.NET.sln -c Release).
"""

import argparse
import difflib
import os
import re
import shutil
import subprocess
import sys
import tempfile
from pathlib import Path

ROOT = Path(__file__).resolve().parents[1]
PROJECT = ROOT / "Examples" / "Examples.csproj"
ELAPSED = re.compile(r"^The program took .* seconds to execute$")


def printed(cmd: list[str], cwd: Path) -> list[str] | None:
    """The lines a program prints in UTC from cwd, its elapsed-time line aside, or None when
    it fails, its error output then printed, as PyMEOS's #printed reads a program."""
    run = subprocess.run(cmd, cwd=cwd, env=dict(os.environ, TZ="UTC"), capture_output=True, text=True)
    if run.returncode != 0:
        print(f"::error::{' '.join(cmd)} exited with {run.returncode}:\n{run.stderr}")
        return None
    return [line for line in run.stdout.splitlines() if not ELAPSED.match(line)]


def main() -> int:
    """Compare every port with its C program, as PyMEOS's #main compares its ports."""
    ap = argparse.ArgumentParser(description=__doc__)
    ap.add_argument("mobilitydb", type=Path, help="the MobilityDB checkout whose meos/examples the ports port")
    mdb = ap.parse_args().mobilitydb.resolve()
    meos_flags = subprocess.run(
        ["pkg-config", "--cflags", "--libs", "meos"], capture_output=True, text=True, check=True
    ).stdout.split()
    ports = sorted(p for p in (ROOT / "Examples").glob("*.cs") if p.name != "Program.cs")
    if not ports:
        print(f"::error::no port under {ROOT / 'Examples'}")
        return 1

    failed = False
    with tempfile.TemporaryDirectory() as tmp:
        work = Path(tmp) / "examples"
        shutil.copytree(mdb / "meos" / "examples", work)
        for port in ports:
            name = port.stem
            program = Path(tmp) / name
            subprocess.run(
                ["cc", "-o", str(program), str(mdb / "meos" / "examples" / f"{name}.c"), *meos_flags, "-lm"],
                check=True,
            )
            c_lines = printed([str(program)], work)
            cs_lines = printed(
                ["dotnet", "run", "--project", str(PROJECT), "-c", "Release", "--no-build", "--", name], work
            )
            if c_lines is None or cs_lines is None:
                failed = True
            elif c_lines == cs_lines:
                print(f"same output: Examples/{name}.cs and meos/examples/{name}.c ({len(c_lines)} lines)")
            else:
                failed = True
                print(f"::error::Examples/{name}.cs prints what meos/examples/{name}.c does not:")
                diff = difflib.unified_diff(c_lines, cs_lines, f"{name}.c", f"{name}.cs", lineterm="")
                print("\n".join(list(diff)[:40]))
    return 1 if failed else 0


if __name__ == "__main__":
    sys.exit(main())
