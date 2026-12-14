# Review framework — task 014

**Date:** 2026-12-14
**Host task:** kanban/in-progress/014-diagrams-provider-for-the-observed-package-diagram/
**Diff scope:** Round 2 reviews the fix delta since round 1: `eaee51e` against its parent `e769796` (kitchen land `4c70c94` has no product change). Product files: `source/timewarp-muundo-dev-tools/observed-package-reader.cs`, `tests/timewarp-muundo-dev-tools-tests/observed-package-reader.read.cs`, `readme.md`. Round 1 reviewed the branch against `master` at product commit `249b2ff` (555 lines: the new `TimeWarp.Muundo.DevTools` project, its test runfile, the solution, the root readme, and `Directory.Packages.props`).
**Plan / brief:** `task.md` — ship the observed package diagram reader that timewarp-dev-tools deleted at RFC 017, as a Muundo provider for `TimeWarp.DevTools.Diagrams` 1.0.0-beta.6. Round 2 re-checks review round 1 M1.
**Effort:** 1 (by-diff, this round). Roster axes: general. Turn cap: 80. Round 1 was effort 2, turn cap 120.
**Reviewer roster:** general
**Session IDs:** review oracle grok, round 2, 2026-12-14 (the harness did not expose a vendor session id). Round 1 and implementer sessions are on `task.md`.

## Budget (by-diff)

- Lines changed: 162
- Effort: 1
- TCB hits: none
- Roster axes: general
- Turn cap: 80 (--max-turns; cursor uncapped)

Round 1 budget, kept for the record: 555 lines, effort 2, turn cap 120. The list above is the round 2 by-diff budget.

## Round 2 scope

Re-review of the fix since round 1. Prior round files stay under `review/round-1/`.

## Ground rules

- Reviewers are read-only on product code; they write only under `review/round-N/`
- Severity: bug | suggestion | nit — Status starts as open
- Do not invent issues to fill space; zero issues is a valid outcome
- Address the diff and surrounding call sites; re-verify falsifiable claims by reading the diff and the kitchen `## Results` and `### How to validate` record
- Do not re-run a full build, a full test run, an audit, or the hooks; those belong to the implementer's recorded results, the host audit node, and CI
- Exception: one targeted command may check one suspected bug; the finding names the command and the reason. A full build, full test run, or audit is never that command
- A missing or thin recorded result is a finding, not a reason to run the gates
- Prior rounds are immutable; new work goes in `round-(N+1)/`
