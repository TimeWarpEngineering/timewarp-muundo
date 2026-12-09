# Round 1 — general
**Date:** 2026-12-09
**Scope reviewed:** branch vs `master`: `Directory.Packages.props`, `source/Directory.Build.props`,
`tools/dev-cli/source/Directory.Build.props`, `source/timewarp-muundo-pele/observed-package-diagram.cs`,
`source/timewarp-muundo-pele/package-diagram-writer.cs`,
`tests/timewarp-muundo-pele-tests/observed-package-diagram.to-diagram.cs`, and the task's `## Results`.

## Summary

The change moves the four TimeWarp pins in `Directory.Packages.props` (the repo uses central
package management, so the pins live there rather than in the `Directory.Build.props` files
the task table names), sets `<Version>` to `1.0.0-beta.2` in both props files, and renames the
Pele property uses to beta.5's type-stem names. Risk is low. The goal restatement matches the
task. The one gap is that the recorded results do not include the full `./bin/dev test` run
the task's requirements name.

Verification done without running gates:

- `rg` over the tree (excluding kanban, bin, obj, artifacts) finds no remaining
  `1.0.0-beta.1`, old pin versions, `VersionOverride`, or old Pele property names
  (`.Measurer`, `.Icons`, `.Config`).
- Targeted check (`ilspycmd -t TimeWarp.Pele.RenderOptions` on the restored beta.5 dll). Reason:
  `PinFont` must copy every `RenderOptions` property, and beta.5 renamed several, so a new
  property could have been dropped without a compile error. Result: beta.5 `RenderOptions` has
  20 init properties, and `PinFont` copies all 20 (`FontFamily` is the one it overrides).
- `ilspycmd -t TimeWarp.Pele.Diagrams.Package.PackageEdge` shows `FromId`, `ToId`,
  `PackageEdgeKind`, `PackageEdgeStatus`, `Label`. The writer sets the first four, as it did
  before (it never set `Label`). No new required member.
- `.github/workflows/workflow.yml` runs clean → build → test on every pull request.

## Issues

### Issue 1 — Severity: suggestion
- File: kanban/in-progress/008-update-outdated-time-warp-packages-and-bump-version-to-1-0-0-beta-2/task.md (`### How to validate`)
- Description: The requirements say `./bin/dev test` passes. The record lists `./bin/dev build`
  and the two Pele runfiles run with `dotnet run --file`, but no full `./bin/dev test` run. The
  SourceGenerators and Build.Tasks bumps reach every project, so the Pele runfiles alone do not
  cover them. The checklist line "build, test, audit pass" is also still unchecked.
- Suggestion: Run `./bin/dev test` and record the result, or rely on the PR CI job, which runs
  `./bin/dev test` before the walk can merge.
- Status: open
