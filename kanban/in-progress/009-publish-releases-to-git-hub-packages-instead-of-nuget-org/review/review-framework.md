# Review framework — task 009

**Date:** 2026-12-09
**Host task:** kanban/in-progress/009-publish-releases-to-git-hub-packages-instead-of-nuget-org/
**Diff scope:** Round 1 reviewed branch `task/009-publish-releases-to-git-hub-packages-instead-of` vs merge-base `a17bf6f` (`master`), commits `d83c200`, `ba7162e`, `688670b`. Round 2 reviews the delta since `688670b`: `27e6583` and `39e1882`. Product path in that delta: `readme.md`.
**Plan / brief:** Publish Muundo releases to the org GitHub Packages feed and stop the workflow and the dev CLI from pushing to nuget.org. Pele is the model. Version `1.0.0-beta.3`. No tag and no `dev release`. Round 2 checks the M1 gate record and the M2 install mapping.
**Effort:** round 1 was 3 (general); round 2 is 1 (general)
**Reviewer roster:** general
**Session IDs:** round 1 grok `01a25a0c-65bd-7df0-8b0c-9061ec28a744`; round 2 grok `01a25a15-2da2-79f1-b406-17be0b2e12c0`

## Budget (by-diff)

- Lines changed: 133
- Effort: 1
- TCB hits: none
- Roster axes: general
- Turn cap: 80 (--max-turns; cursor uncapped)

## Ground rules

- Reviewers are read-only on product code; they write only under `review/round-N/`
- Severity: bug | suggestion | nit — Status starts as open
- Do not invent issues to fill space; zero issues is a valid outcome
- Address the diff and surrounding call sites; re-verify falsifiable claims by reading the diff and the kitchen `## Results` and `### How to validate` record
- Do not re-run a full build, a full test run, an audit, or the hooks; those belong to the implementer's recorded results, the host audit node, and CI
- Exception: one targeted command may check one suspected bug; the finding names the command and the reason. A full build, full test run, or audit is never that command
- A missing or thin recorded result is a finding, not a reason to run the gates
- Prior rounds are immutable; new work goes in `round-(N+1)/`
