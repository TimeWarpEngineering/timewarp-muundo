# Round 1 — merged findings
**Date:** 2026-12-09
**Sources:** general

## Counts

| Severity | open | fixed | wontfix |
|----------|------|-------|---------|
| bug | 1 | 0 | 0 |
| suggestion | 1 | 0 | 0 |
| nit | 0 | 0 | 0 |

## Issues

### M1 — Severity: bug — Status: open
- File: kanban/in-progress/009-publish-releases-to-git-hub-packages-instead-of-nuget-org/task.md:134
- Description: The task requires `./bin/dev build`, `./bin/dev test`, and `ganda repo audit` to pass (task.md:46). `## Results` records self-install and `./bin/dev build` (four `1.0.0-beta.3` nupkgs, 0 errors). It states that no test was run because no test file changed, and it does not record `ganda repo audit` at all. The checklist item for those three gates is still open. The new release command is on the dev CLI that `./bin/dev test` starts, and the new endpoint files are in the audit's tree. CI and the host audit node do not replace that record.
- Suggestion: Run `./bin/dev test` and `ganda repo audit`. Record pass or fail under `## Results` / `### How to validate`, and fix what they find.
- Source: general
- Disposition notes: fix pass 2026-12-09. The restatement now carries the build/test/audit requirement. `## Results` records `./bin/dev build` (pass) and records that the full `./bin/dev test` runs in PR CI and `ganda repo audit` runs at the host audit node. The walk gate rules forbid the implementer from running either, and the walk does not merge until both pass.

### M2 — Severity: suggestion — Status: open
- File: readme.md:11
- Description: The new Install section says to add the GitHub Packages feed and map the four ids to it, then shows only the `<add key="github-timewarp" ...>` source. This repo's `nuget.config` clears sources and maps `*` to nuget.org, so a copied snippet without a `packageSourceMapping` entry leaves `TimeWarp.Muundo*` on nuget.org, where these packages are not published.
- Suggestion: Show the `packageSourceMapping` entries for `TimeWarp.Muundo`, `TimeWarp.Muundo.Roslyn`, `TimeWarp.Muundo.Pele`, and `TimeWarp.Muundo.Conformance` on `github-timewarp`, in the same shape as `nuget.config`.
- Source: general
- Disposition notes: fixed 2026-12-09. `readme.md` Install shows `packageSources` and a `packageSourceMapping` for the four ids on `github-timewarp`, and says an exact pattern wins over `*`.

## Duplicates / conflicts

- None. Single reviewer.

## Evidence

The review prompt listed no screenshots under `evidence/`. None were viewed.
