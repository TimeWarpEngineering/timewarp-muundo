# Round 4 — general
**Date:** 2026-11-29
**Scope reviewed:** fix delta `d4b8862..0d59714` (commit 0d59714, "fix: leave an unevaluated property include off the observed graph"). Product files: `Directory.Packages.props`, `readme.md`, `source/timewarp-muundo/{project-file-reader,solution-read-result,solution-reader,unresolved-reference,unresolved-reference-kind}.cs`, `tests/timewarp-muundo-tests/fixtures/unresolved/**`, `tests/timewarp-muundo-tests/solution-reader.read.cs`. M9 is re-verified, and M1–M8 are carried.

## Summary

The fix adds `UnresolvedReference` and `UnresolvedReferenceKind` and a new `UnresolvedReferences` list on `SolutionReadResult`. `SolutionReader.ReadProject` checks the node name for `$(` after `ProjectName` or `Trim` and before `AddReferencedProject` or `ClassifyPackage`. A property include no longer becomes a node, and it no longer gets the wrong `PackageAbsent` reason. This matches the M9 suggestion: a package include is the Include text, and a project include is judged on its file name, so `$(SourceDirectory)x/x.csproj` keeps its edge. The repo's own `timewarp-muundo-tests.csproj:11` uses that form, and the repo-root test now asserts `UnresolvedReferences` is empty. The new fixture covers a package include in props, a project include that is a bare property, and a project path with a property directory. The test checks nodes, the one kept edge and its line, `NamePairs`, an empty `UnknownPackageKinds`, and both unresolved entries with kind, include, file, and line. The props include is reached from both `app` and `lib`. The `DistinctBy` on (file, line, include, kind) collapses it to one entry, and the `Count.ShouldBe(2)` assertion checks that. The ordinal order (`Directory.Build.props` before `app/app.csproj`) matches the index the test reads. The fixture's empty `Directory.Build.targets` stops the reader's walk-up before it reaches the repo-root targets. The readme, both Design regions, and the Notes state the rule and that PropertyGroups are not read.

The root `Directory.Packages.props` gains `<PackageVersion Include="$(MuundoUnresolvedFixturePackageId)">` and a property that sets the id. This follows the fixture-version pattern already accepted under M5. The fixture still says what it is meant to say. It does not silence `cpm-consistency`: the check asks for a version entry for each discovered reference, and one is supplied. Setting the property keeps MSBuild from evaluating an empty include. The Session note records this.

The recorded gates cover the change. `./bin/dev build` passed with 0 warnings. The test runfile passed 13 tests: 12 before, plus the new one. `solution-reader.read.cs` is the only test file in the project, so that run is the whole suite. `ganda repo audit` passed. The `SolutionReadResult` constructor gains a required parameter. The package has not been released, so that is not a breaking-change concern.

## Issues

None.

## Targeted commands

Both are read-only. Neither is a build, a test run, an audit, or a hook.

- `ls tests/timewarp-muundo-tests/*.cs`: checks that the 13-test runfile run in Results is the whole suite. It is the only test file.
- `rg '\$\('` over this repo's `.csproj`, `.props`, `.targets`, leaving out fixtures: checks that the repo-root test's `UnresolvedReferences.ShouldBeEmpty()` holds. The only property include is `$(SourceDirectory)timewarp-muundo/timewarp-muundo.csproj`, whose file name is literal.
