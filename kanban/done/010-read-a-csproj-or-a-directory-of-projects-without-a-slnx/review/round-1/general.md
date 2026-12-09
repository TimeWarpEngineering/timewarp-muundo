# Round 1 — general
**Date:** 2026-12-09
**Scope reviewed:** branch `task/010-read-a-csproj-or-a-directory-of-projects-without-a` vs merge-base `3bdc348`

## Summary

`SolutionReader.ListProjects` resolves one `.slnx`, `.sln`, `.csproj`, or directory into a `ProjectSet`. `SolutionReader.Read`, `NamespaceReader.Read`, and `SolutionConformance.Check` all read that set, so the project list, the namespace graph, and the conformance join name the same projects. A csproj read follows `ProjectReference` transitively and records a missing file on `MissingProjects`. A directory with no top-level solution scans `*.csproj`, skipping `bin`, `obj`, dot directories, directory symlinks, and gitignore rules. A solution lists on-disk projects it does not name; conformance warns, and `UnlistedProjectsAreErrors` makes that an error. `Resolve` stays `.slnx`-only. The readme states the Swahili meaning and shows a call with no `.slnx`. Both `Directory.Build.props` files are `1.0.0-beta.4`.

The recorded gates cover the build and the runfiles that touch this code, and they assign the full `./bin/dev test` to PR CI and `ganda repo audit` to the host audit node. No product defect showed up in the diff.

## Issues

None.
