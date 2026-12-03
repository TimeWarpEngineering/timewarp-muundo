# Round 1 — general
**Date:** 2026-12-03
**Scope reviewed:** branch vs `master`: `Directory.Packages.props` (two version attributes), the kanban move and `task.md` record. Surrounding call sites: `source/timewarp-muundo-roslyn/timewarp-muundo-roslyn.csproj`, `msbuild-registration.cs`, and the reader tests under `tests/timewarp-muundo-roslyn-tests/`.

## Summary

The change moves `Microsoft.Build.Framework` and `Microsoft.NET.StringTools` from 18.7.1 to 18.12.2 together in `Directory.Packages.props`. Nothing else in product code changed. `timewarp-muundo-roslyn.csproj` still references both with `ExcludeAssets="runtime" PrivateAssets="all"`, and no other project references either package. The Notes answer the "why 18.7.1" requirement: 18.7.1 is only the minimum that `Microsoft.CodeAnalysis.Workspaces.MSBuild` 5.12.0 declares, the assembly identity (15.1.0.0 / 1.0.0.0) is unchanged, and the CI RC3 SDK ships MSBuild 18.12.0, one patch behind the compile reference with the same identity. The reader was run under that RC3 SDK. The pack check shows no MSBuild assemblies and no dependency on either package. Risk is low. The goal restatement matches the task.

## Issues

### Issue 1 — Severity: suggestion
- File: kanban/in-progress/005-update-microsoft-build-framework-and-microsoft-net-string-tools-to-18-12-2/task.md (`### How to validate`)
- Description: The requirements list `./bin/dev test` as a gate that must pass. The record does not show a full `./bin/dev test` run. It shows four of the five Roslyn reader test files run one by one with `dotnet run --file`. The reason given ("`./bin/dev test` takes no file argument") explains why the files were run on their own, not why the suite was not run with no argument. Not run: `source-package-files.try-get-id.cs`, the conformance, core, and Pele test projects. Those do not touch MSBuild at run time, and CI runs `./bin/dev test` and gates the merge.
- Suggestion: Record a full `./bin/dev test` run in `### How to validate`, or let the CI result stand in for it.
- Status: open
