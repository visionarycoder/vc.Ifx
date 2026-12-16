"""Print the vc.Ifx entry point for harness session-start hooks."""
import json
import sys

MESSAGE = (
    "vc.Ifx entry point: read AGENTS.md and .agents/README.md. Before implementation, "
    "read docs/planning/framework-upgrade-parallel-plan.md and follow its ownership and claim rules. "
    "Use the serialized framework test runner for builds and tests."
)

if __name__ == "__main__":
    if "--copilot" in sys.argv[1:]:
        print(json.dumps({'additionalContext': MESSAGE}))
    elif "--gemini" in sys.argv[1:]:
        print(json.dumps({"hookSpecificOutput": {"additionalContext": MESSAGE}}))
    else:
        print(MESSAGE)
