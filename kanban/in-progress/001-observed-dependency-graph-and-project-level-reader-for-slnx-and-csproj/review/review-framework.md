# Review framework

## Budget (by-diff)

- Lines changed: 345
- Effort: 2
- TCB hits: none
- Roster axes: general
- Turn cap: 120 (--max-turns; cursor uncapped)

## Scope (review oracle, round 1)

**Date:** 2026-11-29
**Host task:** kanban/in-progress/001-observed-dependency-graph-and-project-level-reader-for-slnx-and-csproj/
**Diff scope:** branch `task/001-observed-dependency-graph-and-project-level-reader` vs `master` (`git diff master...HEAD`, commits 5346f58..af97cf2)
**Plan / brief:** task.md Requirements and `## Goal (implementer restatement)`: `TimeWarp.Muundo` library, `ObservedGraph`, `SolutionReader.Read` (XML, not MSBuild evaluation), source-only package detection from `obj/project.assets.json`, fixtures and Jaribu tests, readme.
**Effort:** 3. The roster axis is `general` only, so one general reviewer reads deeper.
**Reviewer roster:** general
**Session IDs:** review oracle, Claude Code (claude-opus-5-5), headless, session id not exposed

## Ground rules

- Reviewers are read-only on product code; they write only under `review/round-N/`
- Severity: bug | suggestion | nit. Status starts as open
- Do not invent issues to fill space; zero issues is a valid outcome
- Address the diff and surrounding call sites; re-verify falsifiable claims by reading
  the diff and the kitchen `## Results` and `### How to validate` record
- Do not re-run a full build, a full test run, an audit, or the hooks; those belong to
  the implementer's recorded results, the host audit node, and CI
- Exception: one targeted command may check one suspected bug; the finding names the
  command and the reason. A full build, full test run, or audit is never that command
- A missing or thin recorded result is a finding, not a reason to run the gates
- Prior rounds are immutable; new work goes in `round-(N+1)/`

## Scope (review oracle, round 2)

**Date:** 2026-11-29
**Diff scope:** fix delta `af97cf2..ec3db76` (commit ec3db76, "fix: fail a repeated project name with both paths"). Prior round findings M1–M7 are re-verified against it.
**Effort:** 2 (by-diff budget above). Roster axis `general`, one general reviewer.
**Reviewer roster:** general
**Session IDs:** review oracle, Claude Code (claude-opus-5-5), headless, session id not exposed
**Ground rules:** as round 1. Round 1 files are frozen.

## Scope (review oracle, round 3)

**Date:** 2026-11-29
**Diff scope:** the whole branch, `git diff master...HEAD` (2348 lines). No product file changed after ec3db76; later commits touch only the kitchen. M1–M8 are carried, and the full diff is read again for new defects.
**Effort:** 3 (by-diff budget above). Roster axis `general`, one general reviewer.
**Reviewer roster:** general
**Session IDs:** review oracle, Claude Code (claude-opus-5-5), headless, session id not exposed
**Ground rules:** as round 1. Round 1 and round 2 files are frozen.

## Scope (review oracle, round 4)

**Date:** 2026-11-29
**Diff scope:** fix delta `d4b8862..0d59714` (commit 0d59714, "fix: leave an unevaluated property include off the observed graph"). M9 is re-verified, and M1–M8 are carried. Written under `review/round-4/`, as the host asked. This is the second re-review after the round 3 fix pass.
**Effort:** 2 (by-diff budget above, 345 lines). Roster axis `general`, one general reviewer.
**Reviewer roster:** general
**Session IDs:** review oracle, Claude Code (claude-opus-5-5), headless, session id not exposed, max-turns 120
**Ground rules:** as round 1. Rounds 1–3 are frozen.
