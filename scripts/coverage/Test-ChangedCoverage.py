"""Require hits on changed executable source lines and branch points."""
import argparse
import json
from pathlib import Path
import re
import subprocess


def git(root, *args):
    return subprocess.check_output(["git", "-C", str(root), *args])


def changed_lines(root, revision):
    base = git(root, "rev-parse", "--verify", "--end-of-options", f"{revision}^{{commit}}").decode().strip()
    files = git(root, "diff", "--no-renames", "--diff-filter=AM", "--name-only", "-z",
                base, "HEAD", "--", "src").decode().split("\0")
    changed = {}
    for name in files:
        if not name.endswith(".cs"):
            continue
        diff = git(root, "diff", "--no-ext-diff", "--no-renames", "--unified=0",
                   base, "HEAD", "--", f":(literal){name}").decode(errors="replace")
        lines = set()
        for first, count in re.findall(r"^@@ [^+]+\+(\d+)(?:,(\d+))? @@", diff, re.MULTILINE):
            start = int(first)
            lines.update(range(start, start + (int(count) if count else 1)))
        if lines:
            changed[name] = lines
    return changed


def relative_document(root, document):
    path = Path(document)
    if path.is_absolute():
        if path.is_relative_to(root):
            return path.relative_to(root).as_posix()
        # Deterministic build path for the repository root.
        return path.as_posix().removeprefix("/_/")
    return path.as_posix()


def report(root, coverage, changed):
    instrumented = set()
    source_documents = 0
    missing_lines = set()
    missing_branches = set()
    for documents in coverage.values():
        for document, types in documents.items():
            name = relative_document(root, document)
            if name.startswith("src/"):
                source_documents += 1
            if name not in changed:
                continue
            instrumented.add(name)
            for methods in types.values():
                for method in methods.values():
                    for line, hits in method["Lines"].items():
                        if int(line) in changed[name] and hits == 0:
                            missing_lines.add((name, int(line)))
                    for branch in method["Branches"]:
                        if branch["Line"] in changed[name] and branch["Hits"] == 0:
                            missing_branches.add((name, branch["Line"], branch["Ordinal"]))
    if not source_documents:
        raise ValueError("Coverage contains no repository source documents.")
    for name in sorted(changed.keys() - instrumented):
        print(f"No instrumented document for {name} in this run.")
    for name, line in sorted(missing_lines):
        print(f"{name}:{line} is uncovered.")
    for name, line, ordinal in sorted(missing_branches):
        print(f"{name}:{line} branch {ordinal} is uncovered.")
    print(f"Changed coverage: {len(missing_lines)} uncovered lines and "
          f"{len(missing_branches)} uncovered branches in {len(instrumented)} measured documents.")
    return bool(missing_lines or missing_branches)


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("coverage", type=Path)
    parser.add_argument("base")
    args = parser.parse_args()
    root = Path(git(Path.cwd(), "rev-parse", "--show-toplevel").decode().strip())
    coverage = json.loads(args.coverage.read_text(encoding="utf-8-sig"))
    return report(root, coverage, changed_lines(root, args.base))


if __name__ == "__main__":
    raise SystemExit(main())
