"""Regression tests for the changed line and branch gate."""
import json
from pathlib import Path
import subprocess
import sys
import tempfile
import unittest


GATE = Path(__file__).resolve().parents[3] / "scripts/coverage/Test-ChangedCoverage.py"


class ChangedCoverageTests(unittest.TestCase):
    def setUp(self):
        workspace = tempfile.TemporaryDirectory()
        self.addCleanup(workspace.cleanup)
        self.root = Path(workspace.name)
        self.git("init", "--quiet")
        self.git("config", "user.email", "fixture@example.net")
        self.git("config", "user.name", "Coverage fixture")
        source = self.root / "src" / "Fixture.cs"
        source.parent.mkdir()
        source.write_text("old debt\nbefore\nunchanged\n")
        self.git("add", ".")
        self.git("commit", "-qm", "base")
        self.base = self.git("rev-parse", "HEAD").strip()
        source.write_text("old debt\nafter\nunchanged\n")
        self.git("commit", "-qam", "candidate")

    def git(self, *args):
        return subprocess.check_output(["git", "-C", str(self.root), *args], text=True)

    def check(self, line_hits, branch_hits):
        report = self.root / "coverage.json"
        report.write_text(json.dumps({
            "Fixture.dll": {
                "/_/src/Fixture.cs": {"Fixture": {"Run": {
                    "Lines": {"1": 0, "2": line_hits, "3": 1},
                    "Branches": [{"Line": 2, "Hits": branch_hits, "Ordinal": 1}],
                }}},
            },
        }))
        return subprocess.run(
            [sys.executable, str(GATE), str(report), self.base],
            cwd=self.root, capture_output=True, text=True,
        )

    def test_existing_debt_does_not_block_a_covered_change(self):
        result = self.check(1, 1)
        self.assertEqual(0, result.returncode, result.stderr)
        self.assertIn("1 measured documents", result.stdout)

    def test_changed_line_requires_a_hit(self):
        result = self.check(0, 1)
        self.assertEqual(1, result.returncode)
        self.assertIn("src/Fixture.cs:2 is uncovered.", result.stdout)

    def test_changed_branch_requires_a_hit(self):
        result = self.check(1, 0)
        self.assertEqual(1, result.returncode)
        self.assertIn("src/Fixture.cs:2 branch 1 is uncovered.", result.stdout)


if __name__ == "__main__":
    unittest.main()
