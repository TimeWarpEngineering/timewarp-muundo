# Review framework

## Budget (by-diff)

- Lines changed: 862
- Effort: 3
- TCB hits: none
- Roster axes: general
- Turn cap: 200 (--max-turns; cursor uncapped)

## Round 1 setup

**Date:** 2026-12-03
**Host task:** kanban/in-progress/002-namespace-level-dependency-reader-over-roslyn-symbols/
**Diff scope:** branch `task/002-namespace-level-dependency-reader-over-roslyn` vs `master` (1d898e5..6df037c)
**Plan / brief:** task.md `## Requirements` and `## Goal (implementer restatement)`
**Effort:** 3 (by-diff), roster axes: general
**Reviewer roster:** general (review oracle, claude-opus-5-5)
**Session IDs:** not reported by the harness

## Ground rules

- Reviewers are read-only on product code; they write only under `review/round-N/`
- Severity: bug | suggestion | nit — Status starts as open
- Do not invent issues to fill space; zero issues is a valid outcome
- Re-verify falsifiable claims by reading the diff and the kitchen `## Results` record
- No full build, full test run, audit, or hooks; one targeted command per suspected bug, named
- A missing or thin recorded result is a finding, not a reason to run the gates
- Prior rounds are immutable; new work goes in `round-(N+1)/`

## Round 2 setup

**Date:** 2026-12-03
**Diff scope:** fix-pass delta `6df037c..4f3040f` (re-verify M1–M6, scan the delta for new defects)
**Effort:** 3 (by-diff, 862 lines), roster axes: general
**Reviewer roster:** general (review oracle, claude-opus-5-5)
**Session IDs:** not reported by the harness
**Ground rules:** as above; round 1 is frozen
