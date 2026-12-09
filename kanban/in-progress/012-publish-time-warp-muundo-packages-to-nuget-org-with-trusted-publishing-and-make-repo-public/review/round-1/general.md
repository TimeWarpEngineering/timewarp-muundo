# Round 1 — general
**Date:** 2026-12-09
**Scope reviewed:** branch `task/012-publish-time-warp-muundo-packages-to-nuget-org` vs merge-base `ace534b`: `.github/workflows/workflow.yml`, `nuget.config`, `Directory.Packages.props`, `.timewarp/dev.jsonc`, `readme.md`, both `<Version>` props files, `tools/dev-cli/` release push and the deleted restore helper, package metadata, the root `license` file, and `## Results` / `### How to validate`. Cross-checked `PackageFeedsResolver` in TimeWarp.Nuru.DevCli 4.0.0-beta.21 (absent `feeds` defaults to nuget.org) and the pre-009 workflow at `62d3768`.

## Summary

The release path matches the task. `nuget.config` keeps only nuget.org mapped to `*`, the GitHub Packages restore helper is gone, `workflow.yml` restores `nuget/login@v1` (user `TimeWarp.Enterprises`), `probe`, and `id-token: write` without a packages permission, and the dev CLI pushes to `https://api.nuget.org/v3/index.json` with a required key and `--skip-duplicate`. The recorded build, the Pele and conformance runfiles, the nuspec inspection, `check-version`, and the empty-key release refusal cover that behavior. The recorded audit deferral matches the host audit node. One license contradiction blocks a public listing.

## Issues

### Issue 1 — Severity: bug
- File: license:1
- Description: `PackageLicenseExpression` is `Unlicense` (`source/Directory.Build.props:25`, and the same expression in `tools/dev-cli/source/Directory.Build.props:12`), but the root `license` file is the MIT License. The task requires both to be verified before these packages go to nuget.org and the repo is made public. nuget.org will show Unlicense. GitHub will show MIT. Those are different terms. timewarp-nuru and timewarp-pele, which already publish this way, use the Unlicense text in `license` together with `PackageLicenseExpression` Unlicense. The diff does not touch either file. `## Results` records the nuspec expression and does not mention the root file.
- Suggestion: Replace the root `license` file with the Unlicense text the expression already names, the same text as timewarp-nuru and timewarp-pele. Leave `PackageLicenseExpression` as Unlicense.
- Status: open
