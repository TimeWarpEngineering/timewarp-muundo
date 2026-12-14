# Disposition — task 014

**Date:** 2026-12-14
**Outcome:** clean
**Rounds:** 2
**Final open count:** 0

## Summary

Round 1 raised one bug, M1: diagnostics declared outside the `.slnx` carried that file's line, and the Diagrams source pane highlighted the line in the `.slnx`. The fix places those diagnostics on the `.slnx` at line 0 and names the declaring file and line. A diagnostic declared in the `.slnx` keeps its line. Round 2 re-checked that delta and found no new issues. Final counts: bug 1 fixed, 0 open.

## Exception log (if accepted-exceptions)

None.

## Escalations

None.
