# Review framework — task 009

**Date:** 2026-12-09
**Host task:** kanban/in-progress/009-publish-releases-to-git-hub-packages-instead-of-nuget-org/
**Diff scope:** branch `task/009-publish-releases-to-git-hub-packages-instead-of` vs merge-base `a17bf6f` (`master`). Commits `d83c200`, `ba7162e`, `688670b`. Product paths: `.github/workflows/workflow.yml`, `.timewarp/dev.jsonc`, `readme.md`, `source/Directory.Build.props`, `tools/dev-cli/source/Directory.Build.props`, `tools/dev-cli/endpoints/workflow-command.cs`, `tools/dev-cli/endpoints/workflow-command.release.cs`, `tools/dev-cli/endpoints/workflow-command.release-steps.cs`.
**Plan / brief:** Publish Muundo releases to the org GitHub Packages feed and stop the workflow and the dev CLI from pushing to nuget.org. Pele is the model. Version `1.0.0-beta.3`. No tag and no `dev release`.
**Effort:** 3
**Reviewer roster:** general
**Session IDs:** grok `01a25a0c-65bd-7df0-8b0c-9061ec28a744`

## Budget (by-diff)

- Lines changed: 980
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
