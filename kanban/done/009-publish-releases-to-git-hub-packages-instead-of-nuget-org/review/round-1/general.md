# Round 1 — general
**Date:** 2026-12-09
**Scope reviewed:** branch `task/009-publish-releases-to-git-hub-packages-instead-of` vs merge-base `a17bf6f`: `.github/workflows/workflow.yml`, `.timewarp/dev.jsonc`, `readme.md`, both `<Version>` props files, `tools/dev-cli/endpoints/workflow-command*.cs`, and `## Results` / `### How to validate`. Cross-checked `CiModeDetector`, `PackageFeedsResolver`, and `CheckVersionCommand` in TimeWarp.Nuru.DevCli 4.0.0-beta.21, `DotNetNuGetPushBuilder.WithSource` in TimeWarp.Amuru.Tools 3.0.0-beta.12, and Pele's `workflow.yml` plus `workflow-command.cs`.

## Summary

Release and break-glass dispatch now promote the master push's `Packages-N` artifact and push the four nupkgs to `https://nuget.pkg.github.com/TimeWarpEngineering/index.json` with `GITHUB_TOKEN`. The workflow drops `nuget/login`, `id-token: write`, and `probe`, and grants `packages: write`. The pinned DevCli has no workflow command and no push-source setting, so the Pele release path is copied, and `.timewarp/dev.jsonc` sets `checkVersionConfig.feeds` to `github-packages`, which that package actually reads. The recorded gates cover self-install, `./bin/dev build`, and a `check-version` smoke. They do not cover the required `./bin/dev test` or `ganda repo audit`.

## Issues

### Issue 1 — Severity: bug
- File: kanban/in-progress/009-publish-releases-to-git-hub-packages-instead-of-nuget-org/task.md:134
- Description: The task requires `./bin/dev build`, `./bin/dev test`, and `ganda repo audit` to pass (task.md:46). `## Results` records self-install and `./bin/dev build` (four `1.0.0-beta.3` nupkgs, 0 errors). It states that no test was run because no test file changed, and it does not record `ganda repo audit` at all. The checklist item for those three gates is still open. The new release command is on the dev CLI that `./bin/dev test` starts, and the new endpoint files are in the audit's tree. CI and the host audit node do not replace that record.
- Suggestion: Run `./bin/dev test` and `ganda repo audit`. Record pass or fail under `## Results` / `### How to validate`, and fix what they find.
- Status: open

### Issue 2 — Severity: suggestion
- File: readme.md:11
- Description: The new Install section says to add the GitHub Packages feed and map the four ids to it, then shows only the `<add key="github-timewarp" ...>` source. This repo's `nuget.config` clears sources and maps `*` to nuget.org, so a copied snippet without a `packageSourceMapping` entry leaves `TimeWarp.Muundo*` on nuget.org, where these packages are not published.
- Suggestion: Show the `packageSourceMapping` entries for `TimeWarp.Muundo`, `TimeWarp.Muundo.Roslyn`, `TimeWarp.Muundo.Pele`, and `TimeWarp.Muundo.Conformance` on `github-timewarp`, in the same shape as `nuget.config`.
- Status: open
