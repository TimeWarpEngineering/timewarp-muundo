# Round 2 — general
**Date:** 2026-11-29
**Scope reviewed:** fix delta `af97cf2..ec3db76`, re-verifying round 1 M1–M7, plus the updated `## Results` record in `task.md`.

## Summary

The fix pass addresses all seven round 1 findings. It swaps in the org logo, records a
`./bin/dev test` run (it adds `global.json` to select the Microsoft.Testing.Platform runner),
dedupes a repeated project path, and fails a repeated project name with a message that names
both paths. It also documents that `NamePairs` includes `SourcePackage` edges, names the audit
that needs the root fixture versions, moves `NuGet` to Terms, and adds fixtures and tests for
`PackageAbsent`, `AssetsFileUnreadable`, and a reference declared twice. The runfile
`#:project` now uses `$(SourceDirectory)`, which `msbuild/repository.props:6` defines and the
test csproj already uses. The fix is low risk. One small coverage loss came in with the
fixture change.

## Re-verification of round 1

- M1 fixed: `assets/logo.png` is 4778 bytes. Its sha256 matches the `assets/logo.png` in 25 sibling org repos.
- M2 fixed: Results Gates records `./bin/dev test`: passed, 12 succeeded, 0 failed, on the `dotnet test` / `JARIBU_MULTI` / Microsoft.Testing.Platform path. The test file has 12 test methods, which matches.
- M3 fixed: `DistinctProjects` (`source/timewarp-muundo/solution-reader.cs:179`) skips a repeated `FullPath`. `SlnxDocument` builds that path with `Path.GetFullPath`, so `./app/app.csproj` and `app/app.csproj` collapse to one. A repeated name with a different path throws `InvalidOperationException` that names both relative paths. The XML doc and Design region say so, and two fixtures plus tests cover it.
- M4 fixed: the `NamePairs` XML doc, the Design region, and the readme all say that every edge kind is included and that a caller filters `Edges` by `Kind` first.
- M5 fixed: the `Directory.Packages.props` comment and the Session note name `cpm-consistency` as the check that needs root entries, and explain why a fixture-local file would not satisfy it.
- M6 fixed: `NuGet` is in Terms.
- M7 fixed: `PackageAbsent_Should_StayAPackageReference`, `AssetsFileUnreadable_Should_StayAPackageReference`, and `ReferenceDeclaredTwice_Should_KeepTheEarliestEvidence` were added. `UnknownPackageKinds` is deduped by (project, package) in `solution-read-result.cs:38`, so declaring a package three times in `twice` gives one unknown entry.

## Issues

### Issue 1 — Severity: nit
- File: tests/timewarp-muundo-tests/solution-reader.read.cs:106
- Description: The source-package fixture now carries `Absent.Package` and `broken`, so
  `SourcePackage_Should_BeDistinctFromANormalPackage` dropped
  `result.UnknownPackageKinds.ShouldBeEmpty()`. The new tests select their entries with
  `Single(predicate)`. As a result, no test checks that a resolved package (`Normal.Library`,
  `Source.Only`, `Content.Files`) stays off `UnknownPackageKinds`. This is not a silent
  weakening: the fixture change is stated in Results, and the old assertion no longer held
  by design. But that guard is gone.
- Suggestion: Assert `result.UnknownPackageKinds.Count.ShouldBe(2)`, or assert that the
  set of (project, package) pairs is exactly `{(app, Absent.Package), (broken, Absent.Package)}`.
- Status: open
