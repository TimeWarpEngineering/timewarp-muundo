# Round 2 — merged findings
**Date:** 2026-12-14
**Sources:** general

## Counts

| Severity | open | fixed | wontfix |
|----------|------|-------|---------|
| bug | 0 | 1 | 0 |
| suggestion | 0 | 0 | 0 |
| nit | 0 | 0 | 0 |

## Issues

### M1 — Severity: bug — Status: fixed
- File: source/timewarp-muundo-dev-tools/observed-package-reader.cs:90
- Description: Missing-project warnings and unresolved-reference infos whose declaring file is not the `.slnx` were painted onto the `.slnx` at that other file's line. The Diagrams source pane shows the `.slnx` and highlights `diagnostic.Line` in it. `ObservedPackageReader.Diagnostic` now keeps the declaring path and line only when that file is the `.slnx`. Otherwise the diagnostic is on `solutionFile.RelativePath` at line 0 and the message ends `(declared at <repo-relative file>:<line>)`. `DiagramReferences.Format` omits the line when it is 0, and the unresolved test expects that reference text. The missing fixture still asserts the `.slnx` line and the original message.
- Suggestion: none remaining
- Source: general
- Disposition notes: Fixed in `eaee51e` (implement-fix-2). Round 2 re-read the helper, the two fixtures, `DiagramDiagnostic.Reference`, and `SolutionFile.RelativePathOf`. The recorded fix-pass build and the 7/7 runfile cover the delta. Stays fixed.

## Duplicates / conflicts

- One reviewer. M1 carried forward from round 1. No new findings.

## Evidence

No screenshots were listed under `evidence/`. None were viewed.
