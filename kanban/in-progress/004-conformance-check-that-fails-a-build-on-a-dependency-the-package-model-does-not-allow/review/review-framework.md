# Review framework

## Budget (by-diff)

- Lines changed: 1112
- Effort: 3
- TCB hits: none
- Roster axes: general
- Turn cap: 200 (--max-turns; cursor uncapped)

## Scope — task 004

**Date:** 2026-12-03
**Host task:** kanban/in-progress/004-conformance-check-that-fails-a-build-on-a-dependency-the-package-model-does-not-allow/
**Diff scope:** branch `task/004-conformance-check-that-fails-a-build-on-a` vs `master` (merge base), commit ff0770d plus kanban commits
**Plan / brief:** `task.md` Requirements and `## Goal (implementer restatement)`; new package `TimeWarp.Muundo.Conformance` (`SolutionConformance.Check`), self-check test, `nuget.config` GitHub Packages source, dev-cli credential fill, CI `packages: read`
**Effort:** 3, roster axis general only
**Reviewer roster:** general (review oracle, Claude Opus 5.5)
**Session IDs:** review oracle session not exposed to the oracle

## Ground rules

- Reviewers are read-only on product code; they write only under `review/round-N/`
- Severity: bug | suggestion | nit — Status starts as open
- Do not invent issues to fill space; zero issues is a valid outcome
- Address the diff and surrounding call sites; re-verify falsifiable claims by reading
  the diff and the kitchen `## Results` and `### How to validate` record
- Do not re-run a full build, a full test run, an audit, or the hooks; those belong to
  the implementer's recorded results, the host audit node, and CI
- Exception: one targeted command may check one suspected bug; the finding names the
  command and the reason. A full build, full test run, or audit is never that command
- A missing or thin recorded result is a finding, not a reason to run the gates
- Prior rounds are immutable; new work goes in `round-(N+1)/`
