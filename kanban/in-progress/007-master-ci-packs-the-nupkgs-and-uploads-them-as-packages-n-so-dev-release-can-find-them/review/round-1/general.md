# Round 1 — general
**Date:** 2026-12-07
**Scope reviewed:** branch `task/007-master-ci-packs-the-nupkgs-and-uploads-them-as` vs merge-base `64889305`. Product diff: `.github/workflows/workflow.yml`, `source/Directory.Build.props`, `tools/dev-cli/endpoints/workflow-command.cs`. Compared with `## Goal (implementer restatement)` and the original task. No screenshots were listed.

## Summary

A Release build now packs `TimeWarp.Muundo`, `TimeWarp.Muundo.Conformance`, `TimeWarp.Muundo.Pele`, and `TimeWarp.Muundo.Roslyn` into `artifacts/packages/`. The workflow uploads that directory as `Packages-<run number>` only after a green push to `master`, and it fails when no nupkg is there. That is the heroicons 018 / multiavatar 016 pattern, and it matches both the original checklist and the implementer restatement. No misread. The recorded `./bin/dev build` result covers the pack (four `1.0.0-beta.1` nupkgs, Debug rebuild left the hashes unchanged). Audit stays with the host audit node. The master-push artifact and `dev release --dry-run` stay unchecked until after merge, which the restatement and the open checklist items already say.

The upload step still uses `actions/upload-artifact@v4`. The job keeps `actions: read`. Multiavatar 016 established that v4 uploads with the runner runtime token and must not be given `actions: write`. `actions: read` was already on this job so the release path can list and download artifacts. Leaving it is consistent with that finding.

`dev build` and `dev workflow`'s build step are Release (`build-command.cs` passes `--configuration Release`). `PackagesDirectory` is `artifacts/packages/`. The solution lists exactly the four packable projects, each with `IsPackable` true. Test projects import `tests/Directory.Build.props`, which sets `IsPackable` false and does not import the source packaging props. `GeneratePackageOnBuild` is conditioned on Release, so a Debug build of a test project does not rewrite the nupkgs.

## Issues

None.
