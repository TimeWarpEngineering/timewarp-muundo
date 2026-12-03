# Round 1 — merged findings
**Date:** 2026-12-03
**Sources:** general

## Counts

| Severity | open | fixed | wontfix |
|----------|------|-------|---------|
| bug | 0 | 0 | 0 |
| suggestion | 0 | 0 | 1 |
| nit | 0 | 0 | 0 |

## Issues

### M1 — Severity: suggestion — Status: wontfix
- File: kanban/in-progress/005-update-microsoft-build-framework-and-microsoft-net-string-tools-to-18-12-2/task.md (`### How to validate`)
- Description: The requirements name `./bin/dev test` as a gate. The record shows four Roslyn reader test files run one by one, not a full `./bin/dev test` run.
- Suggestion: Record a full suite run, or let CI stand in for it.
- Source: general
- Disposition notes: wontfix (review oracle, 2026-12-03). The only product change is a compile-only reference used by `timewarp-muundo-roslyn`. The tests that use MSBuild at run time (read, failures, generator, source-package) passed, including under the CI RC3 SDK, and the build passed. CI runs `./bin/dev test` on the PR, and the plain walk merges only when CI is green, so CI covers the full suite. A fix pass just to re-record a run that CI does anyway would cost more than it buys.

## Duplicates / conflicts

- None (single reviewer).

## Evidence

- No screenshots were listed under `evidence/`. This change has no UI.
- No targeted command was run. The claims were checked by reading the diff, the csproj, and the `task.md` record.
