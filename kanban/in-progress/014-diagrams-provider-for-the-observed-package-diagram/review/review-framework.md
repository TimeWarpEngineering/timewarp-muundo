# Review framework — task 014

**Date:** 2026-12-14
**Host task:** kanban/in-progress/014-diagrams-provider-for-the-observed-package-diagram/
**Diff scope:** branch `task/014-diagrams-provider-for-the-observed-package-diagram` against `master` (merge-base). Product commit `249b2ff`. 555 lines changed (503 insertions, 52 deletions) across the new `TimeWarp.Muundo.DevTools` project, its test runfile, the solution, the root readme, and `Directory.Packages.props`.
**Plan / brief:** `task.md` — ship the observed package diagram reader that timewarp-dev-tools deleted at RFC 017, as a Muundo provider for `TimeWarp.DevTools.Diagrams` 1.0.0-beta.6.
**Effort:** 2 (by-diff). Roster axes: general. Turn cap: 120.
**Reviewer roster:** general
**Session IDs:** review oracle grok, 2026-12-14 (the harness did not expose a vendor session id). Implementer sessions are on `task.md`.

## Budget (by-diff)

- Lines changed: 555
- Effort: 2
- TCB hits: none
- Roster axes: general
- Turn cap: 120 (--max-turns; cursor uncapped)

## Ground rules

- Reviewers are read-only on product code; they write only under `review/round-N/`
- Severity: bug | suggestion | nit — Status starts as open
- Do not invent issues to fill space; zero issues is a valid outcome
- Address the diff and surrounding call sites; re-verify falsifiable claims by reading the diff and the kitchen `## Results` and `### How to validate` record
- Do not re-run a full build, a full test run, an audit, or the hooks; those belong to the implementer's recorded results, the host audit node, and CI
- Exception: one targeted command may check one suspected bug; the finding names the command and the reason. A full build, full test run, or audit is never that command
- A missing or thin recorded result is a finding, not a reason to run the gates
- Prior rounds are immutable; new work goes in `round-(N+1)/`
