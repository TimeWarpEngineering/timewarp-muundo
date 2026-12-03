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
- File: kanban/in-progress/003-pele-adapter-that-draws-an-observed-graph-as-a-package-diagram/task.md (`## Results` → Gates)
- Description: Requirements list `./bin/dev test`. The record has the build, the audit, and the two new runfiles run alone. It has no full `./bin/dev test` run, which would cover the new test project in JARIBU_MULTI mode. The restatement narrowed the requirement without saying so.
- Suggestion: Record a `./bin/dev test` run, or rely on CI.
- Source: general
- Disposition notes: wontfix. Decided by the review oracle (orchestrator). CI's `workflow` command runs `./bin/dev clean|build|test` (`.github/workflows/workflow.yml:3-5`). The plain `ganda task work` walk merges only after CI is green, so the full suite still gates the merge. Each new file was run on its own and passed (14 and 9). The test project follows `timewarp-muundo-conformance-tests` (JARIBU_MULTI, same `Using` setup), and both classes in the shared namespace have different names. A fix pass would only add a record. The narrowed restatement is under `## Learnings` in task.md.

## Duplicates / conflicts

- None (single reviewer).

## Evidence

- No screenshots were listed under `evidence/` for this task, so none were viewed. The committed SVG snapshots in `tests/timewarp-muundo-pele-tests/snapshots/` were checked as text. `clean-violation` has one violation edge and one observed edge, `clean-without-packages` has no `Shouldly` node, and `source-package` has merge and import edges.
