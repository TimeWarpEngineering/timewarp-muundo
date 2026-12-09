# Round 1 — merged findings
**Date:** 2026-12-09
**Sources:** general

## Counts

| Severity | open | fixed | wontfix |
|----------|------|-------|---------|
| bug | 0 | 0 | 0 |
| suggestion | 0 | 0 | 1 |
| nit | 0 | 0 | 0 |

## Evidence

No screenshots were listed under `evidence/`. None were viewed. The change has no page or UI.

## Issues

### M1 — Severity: suggestion — Status: wontfix
- File: kanban/in-progress/008-update-outdated-time-warp-packages-and-bump-version-to-1-0-0-beta-2/task.md (`### How to validate`)
- Description: The task requires `./bin/dev test` to pass. The record shows `./bin/dev build`
  and the two Pele runfiles, not a full `./bin/dev test` run. The SourceGenerators and
  Build.Tasks bumps reach every project.
- Suggestion: Run `./bin/dev test` and record it, or rely on the PR CI.
- Source: general
- Disposition notes: wontfix, decided by the review oracle. `.github/workflows/workflow.yml`
  runs clean → build → test on every pull request, and a plain `ganda task work` waits for
  green CI before it merges, so the full suite gates this change before it lands. A fix pass
  that only reruns the suite adds no coverage CI does not already give. The recorded build
  (0 errors) covers compile-level effects of the generator and build-task bumps, and the two
  Pele runfiles (14 and 9 passed) cover the only API change.

## Duplicates / conflicts

- None. One reviewer, one finding.
