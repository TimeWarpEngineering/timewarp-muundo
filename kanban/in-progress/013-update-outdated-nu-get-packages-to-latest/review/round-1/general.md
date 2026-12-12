# Round 1 — general
**Date:** 2026-12-12
**Scope reviewed:** branch vs master: `Directory.Packages.props`, `source/Directory.Build.props`, `tools/dev-cli/source/Directory.Build.props`, `tools/dev-cli/endpoints/workflow-command.release.cs`, plus the kanban move of `task.md`.

## Summary

The change moves the nine outdated `PackageVersion` pins in the single central `Directory.Packages.props` to the versions in the task table:
- Microsoft.Build.Framework and Microsoft.NET.StringTools to 18.13.1
- Amuru and Amuru.Tools to 3.0.0-beta.14
- Jaribu and Jaribu.TestingPlatform to 1.0.0-beta.22
- Nuru and Nuru.DevCli to 4.0.0-beta.22
- Ramani.Packages to 1.0.0-beta.30

No second pin was added. The six fixture ids and every other pin are unchanged. The repo `<Version>` moves from `1.0.0-beta.6` to `1.0.0-beta.7` in both `source/Directory.Build.props` and `tools/dev-cli/source/Directory.Build.props`, consistently. A Design comment that names the pinned DevCli version was updated to match. Risk is low.

## Checks performed

- The goal restatement matches the task. It names the same nine pins, the same targets, the fixture exclusion, and the conditional version bump. No misread.
- `rg` over the tree (excluding kanban, .git, and artifacts) for the old versions 18.12.2, 3.0.0-beta.12, 1.0.0-beta.20, 4.0.0-beta.21, 1.0.0-beta.29, and repo 1.0.0-beta.6 found no stale references.
- Targeted check of the updated Design comment in `workflow-command.release.cs`. It still says the pinned DevCli "ships the pieces … but no workflow command and no push-source setting." The command was `ls`/`rg` over `~/.nuget/packages/timewarp.nuru.devcli/4.0.0-beta.22/content/any`. The reason was to confirm that beta.22 did not add a workflow command or a push-source setting, which would make the comment wrong. Result: beta.22 ships the same release endpoints as beta.21 (`release-command.cs`, `release-command.guards.cs`) and has no workflow or push-source file. The comment is still correct.
- Recorded gates: the implementer recorded `./bin/dev build` (0 errors), two runfiles that cover the updated packages (conformance against Ramani 1.0.0-beta.30, and namespace-reader against MSBuild Framework 18.13.1), the packed nuspec dependency, and `ganda nuget outdated` clean. The full `./bin/dev test` and `ganda repo audit` are explicitly left to CI and the host audit node, so the record covers this change.

## Issues

None.
