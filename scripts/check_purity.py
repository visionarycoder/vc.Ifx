"""Reject project-instance references so the governance framework stays stand-alone.

Implements the stand-alone framework principle (vc.Governance invariant I-38):
the framework names no consuming project, embeds no machine-specific paths, and
carries no denylisted names. The structural patterns below are deterministic;
domain wording and example quality stay under human review. Documented
exceptions live in scripts/purity-allowlist.json; denylisted names live in
scripts/purity-denylist.json. Both configuration files are skipped when scanning.

Usage: python scripts/check_purity.py
Exit 0 when clean; 1 on violations; 2 on repository errors.
"""

import json
import re
import subprocess
import sys
from pathlib import Path

ROOT = Path(__file__).resolve().parents[1]
CONFIG_FILES = {"scripts/purity-allowlist.json", "scripts/purity-denylist.json"}

# Assembled at runtime so this file does not match its own deny patterns.
_INSTANCE = "G" + "amer"

DENY = [
    (re.compile(r"vc\.App\b"), "project-instance repository or name reference"),
    (re.compile(rf"\b{_INSTANCE}\b"), "project-instance name reference"),
    (re.compile(r"[A-Za-z]:[\\/](?:Users|dev)(?:[\\/]|$)"), "machine-specific absolute path"),
]

SKIP_TOP_LEVEL = {"obj", "bin", "TestResults", "test-results", "artifacts", ".git"}


def denylist_patterns():
    path = ROOT / "scripts" / "purity-denylist.json"
    if not path.exists():
        return []
    data = json.loads(path.read_text(encoding="utf-8"))
    return [(re.compile(re.escape(name)), f"denylisted name: {name}")
            for name in data.get("names", [])]


def load_allowlist():
    path = ROOT / "scripts" / "purity-allowlist.json"
    if not path.exists():
        return []
    data = json.loads(path.read_text(encoding="utf-8"))
    return [{"path": entry["path"], "patterns": [re.compile(p) for p in entry.get("patterns", [])]}
            for entry in data.get("entries", [])]


def tracked_files(root):
    result = subprocess.run(["git", "ls-files"], cwd=root, capture_output=True, text=True,
                            timeout=60, check=True)
    return [line for line in result.stdout.splitlines() if line]


def scan(root):
    """Return one message per violation. An empty list means clean."""
    allowlist = load_allowlist()
    deny = DENY + denylist_patterns()
    violations = []
    for rel in tracked_files(root):
        if rel in CONFIG_FILES or Path(rel).parts[0] in SKIP_TOP_LEVEL:
            continue
        try:
            text = (root / rel).read_text(encoding="utf-8")
        except (UnicodeDecodeError, OSError):
            continue  # binary or unreadable content is not framework prose
        for number, line in enumerate(text.splitlines(), start=1):
            for pattern, reason in deny:
                for match in pattern.finditer(line):
                    excused = any(entry["path"] == rel
                                  and any(allowed.search(match.group(0)) for allowed in entry["patterns"])
                                  for entry in allowlist)
                    if not excused:
                        violations.append(f"{rel}:{number}: {reason}: {match.group(0)}")
    return violations


def main():
    try:
        violations = scan(ROOT)
    except subprocess.CalledProcessError as error:
        print(f"git ls-files failed: {error}", file=sys.stderr)
        return 2
    if violations:
        print("\n".join(violations))
        print(f"{len(violations)} purity violation(s) of the stand-alone framework principle "
              "(vc.Governance invariant I-38). The framework names no consuming project and "
              "embeds no machine-specific paths; see scripts/purity-allowlist.json and "
              "scripts/purity-denylist.json.")
        return 1
    print("Purity check passed: invariant I-38 holds.")
    return 0


if __name__ == "__main__":
    sys.exit(main())