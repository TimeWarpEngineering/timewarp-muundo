# Round 1 — general
**Date:** 2026-12-14
**Scope reviewed:** branch `task/014-diagrams-provider-for-the-observed-package-diagram` against `master` (merge-base), product commit `249b2ff`

## Summary

`TimeWarp.Muundo.DevTools` is a packable provider. `ObservedPackageReader` keeps the kind `observed-package` / "Observed Package Diagram" / order 0, returns one reading named "Observed packages" at line 1, draws with `OmitPackageNodes = true`, and maps each host project path to `DiagramReferences.Format(repo-relative csproj, 1, name)`. A read or draw failure in the same exception filter as the deleted reader becomes an error with no Svg and empty elements, so the catalog can keep the last good drawing. `AddMuundoDiagrams` registers that reader once. The core and Pele projects gain no DevTools reference. The root readme names `devtools.AddDiagrams()` and `services.AddMuundoDiagrams()`.

The implementer's `## Results` record `./bin/dev build` (nupkg packed) and the new runfile at 7/7. That record covers this change. This review did not re-run build, test, or audit.

The risk is diagnostic placement. The deleted reader (timewarp-dev-tools `2453496`, `reading/observed-package-reader.cs`) put missing-project warnings and unresolved-reference infos on the solution path at line 0. This port points them at the declaring file and line. The Diagrams source pane shows the `.slnx` and highlights every diagnostic line in that text, so a line from `Directory.Build.props` or a csproj is painted onto the solution.

## Issues

### Issue 1 — Severity: bug
- File: source/timewarp-muundo-dev-tools/observed-package-reader.cs:45
- Description: Missing-project warnings and unresolved-reference infos are built from `missingProject.SolutionFile` and `unresolvedReference.File`, combined with the solution directory, and from those records' lines (`observed-package-reader.cs:45-65`). `DiagramDiagnostic` treats line 0 as the whole file and a positive line as a line in `RelativePath`. For a solution diagram the catalog's source is the `.slnx` (`ISolutionDiagramReader` design; `DiagramCatalogBuilder.ReadSolution` reads that file into the entry). `DiagramSourcePane` highlights `diagnostic.Line` in that source with no check that the diagnostic's path is the entry path, and the diagnostic row shows that line number under the `.slnx` path. The unresolved fixture's solution is six lines. The package include is `Directory.Build.props` line 3 and the project include is `app/app.csproj` line 6. Those lines exist in `unresolved.slnx` (the app project entry, and `</Solution>`), so the pane marks the wrong lines. A missing project named by a `ProjectReference` takes the same path (`project-set-reader.cs` builds `MissingProject` from the declaring file). A missing project named by the `.slnx` itself, as in the missing fixture at line 4, is a line of the file the pane shows. `UnresolvedReference_Should_BeInfoAtItsDeclaringLine` (`observed-package-reader.read.cs:80-96`) asserts the other-file references, and `readme.md:86` says each diagnostic is at the line that declared it. The deleted reader passed the solution relative path and line 0, with the declaring place in the message.
- Suggestion: When the resolved declaring file is the solution file, keep that path and line. Otherwise emit the diagnostic on `solutionFile.RelativePath` at line 0 and name the declaring file and line in the message. Update `UnresolvedReference_Should_BeInfoAtItsDeclaringLine` and the readme sentence so they follow that rule. Keep the missing-fixture assertion: that warning's file is the `.slnx`.
- Status: open
