# Round 2 — general
**Date:** 2026-12-14
**Scope reviewed:** fix delta since round 1, commit `eaee51e` against `e769796`. Product files: `source/timewarp-muundo-dev-tools/observed-package-reader.cs`, `tests/timewarp-muundo-dev-tools-tests/observed-package-reader.read.cs`, `readme.md`.

## Summary

`ObservedPackageReader.Diagnostic` keeps `solutionFile.RelativePath` and the declaring line when `Path.GetFullPath` of the declaring file equals `Path.GetFullPath` of `solutionFile.FilePath`. Otherwise it emits the diagnostic on `solutionFile.RelativePath` at line 0 and appends `(declared at <repo-relative file>:<line>)`. `MissingProject.SolutionFile` and `UnresolvedReference.File` are paths relative to the solution directory, and the caller combines them with that directory before the comparison, so an `.slnx` entry round-trips to the solution file. `DiagramReferences.Format` (used by `DiagramDiagnostic.Reference`) prints a location only when the line is greater than 0, so line 0 is the path alone. The unresolved fixture declares both infos in other files (`Directory.Build.props` line 3, `app/app.csproj` line 6). The missing fixture still expects the warning on `missing.slnx` at the `gone/gone.csproj` line, with the message unchanged. The readme states the same rule.

The implementer's `## Results` record the fix-pass `./bin/dev build` and the runfile at 7/7. That record covers this delta. This review did not re-run build, test, or audit.

M1 is fixed. No new issues.

## Prior findings

### M1 — Severity: bug — Status: fixed
- File: source/timewarp-muundo-dev-tools/observed-package-reader.cs:90
- Description: Re-checked on the fix delta. Other-file diagnostics are on the `.slnx` at line 0 and name the declaring file and line. A diagnostic whose declaring file is the `.slnx` keeps that path and line. The unresolved test and the readme follow that rule. The missing-project assertions are unchanged.
- Suggestion: none
- Status: fixed
