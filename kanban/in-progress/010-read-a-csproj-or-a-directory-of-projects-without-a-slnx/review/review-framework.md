# Review framework — task 010

**Date:** 2026-12-09
**Host task:** kanban/in-progress/010-read-a-csproj-or-a-directory-of-projects-without-a-slnx/
**Diff scope:** branch `task/010-read-a-csproj-or-a-directory-of-projects-without-a` vs merge-base `3bdc348` (`master`), commits `022681f`, `67da01f`, `e649005`. 73 files, +1883 / −354. The branch is 1 commit behind `master` (`d925cfd`, kanban land only).
**Plan / brief:** `SolutionReader`, `NamespaceReader`, and `SolutionConformance` read a `.slnx`, a `.sln`, a `.csproj` (transitive `ProjectReference`), or a directory of projects. A solution lists csproj files it does not name. Version `1.0.0-beta.4`. No release.
**Effort:** 3 (general only)
**Reviewer roster:** general
**Session IDs:** grok `01a25a32-d0eb-7793-8623-9f82c85c8c9c`

## Budget (by-diff)

- Lines changed: 2237
- Effort: 3
- TCB hits: none
- Roster axes: general
- Turn cap: 200 (--max-turns; cursor uncapped)

## Ground rules

- Reviewers are read-only on product code; they write only under `review/round-N/`
- Severity: bug | suggestion | nit — Status starts as open
- Do not invent issues to fill space; zero issues is a valid outcome
- Address the diff and surrounding call sites; re-verify falsifiable claims by reading the diff and the kitchen `## Results` and `### How to validate` record
- Do not re-run a full build, a full test run, an audit, or the hooks; those belong to the implementer's recorded results, the host audit node, and CI
- Exception: one targeted command may check one suspected bug; the finding names the command and the reason. A full build, full test run, or audit is never that command
- A missing or thin recorded result is a finding, not a reason to run the gates
- Prior rounds are immutable; new work goes in `round-(N+1)/`
