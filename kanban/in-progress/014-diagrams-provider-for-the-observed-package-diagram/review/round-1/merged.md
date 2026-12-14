# Round 1 — merged findings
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
- File: source/timewarp-muundo-dev-tools/observed-package-reader.cs:45
- Description: Missing-project warnings and unresolved-reference infos are built from `missingProject.SolutionFile` and `unresolvedReference.File`, combined with the solution directory, and from those records' lines (`observed-package-reader.cs:45-65`). `DiagramDiagnostic` treats line 0 as the whole file and a positive line as a line in `RelativePath`. For a solution diagram the catalog's source is the `.slnx` (`ISolutionDiagramReader` design; `DiagramCatalogBuilder.ReadSolution` reads that file into the entry). `DiagramSourcePane` highlights `diagnostic.Line` in that source with no check that the diagnostic's path is the entry path, and the diagnostic row shows that line number under the `.slnx` path. The unresolved fixture's solution is six lines. The package include is `Directory.Build.props` line 3 and the project include is `app/app.csproj` line 6. Those lines exist in `unresolved.slnx` (the app project entry, and `</Solution>`), so the pane marks the wrong lines. A missing project named by a `ProjectReference` takes the same path (`project-set-reader.cs` builds `MissingProject` from the declaring file). A missing project named by the `.slnx` itself, as in the missing fixture at line 4, is a line of the file the pane shows. `UnresolvedReference_Should_BeInfoAtItsDeclaringLine` (`observed-package-reader.read.cs:80-96`) asserts the other-file references, and `readme.md:86` says each diagnostic is at the line that declared it. The deleted reader (timewarp-dev-tools `2453496`, `reading/observed-package-reader.cs`) passed the solution relative path and line 0, with the declaring place in the message.
- Suggestion: When the resolved declaring file is the solution file, keep that path and line. Otherwise emit the diagnostic on `solutionFile.RelativePath` at line 0 and name the declaring file and line in the message. Update `UnresolvedReference_Should_BeInfoAtItsDeclaringLine` and the readme sentence so they follow that rule. Keep the missing-fixture assertion: that warning's file is the `.slnx`.
- Source: general
- Disposition notes: Fixed (implement-fix-2, 2026-12-14). `ObservedPackageReader.Diagnostic` keeps the declaring path and line only when the declaring file is the `.slnx`; otherwise the diagnostic is on `solutionFile.RelativePath` at line 0 and the message ends `(declared at <file>:<line>)`. `UnresolvedReference_InAnotherFile_Should_BeInfoOnTheSolutionNamingItsDeclaringLine` replaces the old test; the missing-fixture assertion is unchanged. The readme sentence follows the rule.

## Duplicates / conflicts

- One reviewer. Nothing to collapse.

## Evidence

No screenshots were listed under `evidence/`. None were viewed.
