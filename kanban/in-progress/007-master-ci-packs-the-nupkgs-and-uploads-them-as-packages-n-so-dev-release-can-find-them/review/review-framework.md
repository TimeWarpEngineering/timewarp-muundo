# Review framework — task 007

**Date:** 2026-12-07
**Host task:** kanban/in-progress/007-master-ci-packs-the-nupkgs-and-uploads-them-as-packages-n-so-dev-release-can-find-them/
**Diff scope:** branch `task/007-master-ci-packs-the-nupkgs-and-uploads-them-as` vs merge-base `64889305` (master). Product files: `.github/workflows/workflow.yml`, `source/Directory.Build.props`, `tools/dev-cli/endpoints/workflow-command.cs`. Kitchen: the task move and `task.md`.
**Plan / brief:** Master CI must pack the four libraries into `artifacts/packages/` and upload them as `Packages-<run number>` on a green push to master, so `dev release` can find them. Same approach as timewarp-heroicons 018 and timewarp-multiavatar 016.
**Effort:** 1 (general only)
**Reviewer roster:** general
**Session IDs:** review oracle grok session `01a250e5-3f5a-7b91-923c-b5b48aac26b6` (2026-12-07). Implementer session `b561655d-2192-42bb-bc77-66af52c28ae7`.

## Budget (by-diff)

- Lines changed: 172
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
