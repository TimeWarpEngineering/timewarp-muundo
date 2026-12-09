# Publish TimeWarp.Muundo packages to nuget.org with Trusted Publishing and make repo public

## Description

Switch `timewarp-muundo` from publishing its 4 packages (`TimeWarp.Muundo`, `TimeWarp.Muundo.Roslyn`, `TimeWarp.Muundo.Pele`, `TimeWarp.Muundo.Conformance`) to GitHub Packages back to publishing to `nuget.org` via NuGet Trusted Publishing (`nuget/login@v1`), drop the `github-timewarp` feed/restore plumbing, and prepare the repository to be made public so public consumers (starting with `timewarp-architecture` PR #782 / task `589`) can restore `TimeWarp.Muundo.Conformance` directly from `nuget.org`.

**Upstream prerequisites (cross-repo):** wait for `TimeWarp.Pele` (`timewarp-pele` task `057`, `1.0.0-beta.7`+) and `TimeWarp.Ramani.Packages` (`timewarp-ramani` task `046`, `1.0.0-beta.29`+) to be published on `nuget.org` before starting implementation, so `nuget.config` can drop `github-timewarp` cleanly and `dev build` / `dev pack` restore exclusively from `nuget.org`.

## Requirements

1. **Restore exclusively from `nuget.org`:**
   - Bump `TimeWarp.Pele` and `TimeWarp.Ramani.Packages` in `Directory.Packages.props` to their `nuget.org`-published versions.
   - Remove `github-timewarp` and its `packageSourceMapping` entries from `nuget.config` (keep `nuget.org` mapped to `*`).
   - Remove `tools/dev-cli/github-packages-restore.cs` and its call in `tools/dev-cli/dev.cs` (plus any tests covering `GitHubPackagesRestore`).
2. **GitHub Actions workflow (`.github/workflows/workflow.yml`):**
   - Restore NuGet Trusted Publishing (compare against commit `62d3768` before `kanban/done/009-publish-releases-to-git-hub-packages-instead-of-nuget-org/task.md` and `timewarp-nuru`):
     - Add `probe` to `workflow_dispatch.inputs.mode` options (`merge`, `release`, `probe`).
     - Update permissions: add `id-token: write` (keep `contents: read`, `actions: read`), remove `packages: write`.
     - Add the `nuget/login@v1` OIDC login step (`id: nuget-login`, `user: TimeWarp.Enterprises`) for `release` and `probe` modes.
     - Add the `probe` short-circuit step printing `Trusted publishing OK — OIDC exchange succeeded for this repo + workflow.yml.` and exiting without building/pushing.
     - Pass `${{ steps.nuget-login.outputs.NUGET_API_KEY }}` as `--api-key` to `dev workflow` on release; remove `NuGetPackageSourceCredentials_github-timewarp` and `GITHUB_PACKAGES_API_KEY`.
     - Update workflow comments that describe `timewarp-muundo` as private / GitHub Packages only.
3. **Dev CLI release push (`tools/dev-cli/`) and `.timewarp/dev.jsonc`:**
   - In `.timewarp/dev.jsonc`, remove `"feeds": "github-packages"` from `checkVersionConfig` (default to `nuget.org`).
   - In `tools/dev-cli/endpoints/workflow-command.cs`, `workflow-command.release.cs`, and `workflow-command.release-steps.cs`:
     - Replace `GitHubPackagesSource` with `https://api.nuget.org/v3/index.json`.
     - Remove `AssertAllowedPublishSource` (the guard refusing `nuget.org` / `api.nuget.org`).
     - Update option descriptions, Design comments, and release output banners from GitHub Packages to `nuget.org`.
     - Require a non-empty `--api-key` (or `NUGET_API_KEY`) for release push, and pass `--skip-duplicate`.
   - Update any dev-cli tests and reinstall `./bin/dev`.
4. **Version, metadata, and docs:**
   - Bump `<Version>` in `source/Directory.Build.props` (and `tools/dev-cli/source/Directory.Build.props`) from `1.0.0-beta.5` to `1.0.0-beta.6`.
   - Verify all 4 nupkgs (`TimeWarp.Muundo`, `TimeWarp.Muundo.Roslyn`, `TimeWarp.Muundo.Pele`, `TimeWarp.Muundo.Conformance`) carry clean `nuget.org` metadata (`PackageLicenseExpression`, `PackageReadmeFile`, `RepositoryUrl`, `PackageIcon`) and a root `license` file exists.
   - Update `readme.md` (`## Install` and `## Releasing`) to remove `github-timewarp` source instructions and document `nuget.org`.
5. **Validation:**
   - `./bin/dev build` (0 warnings / 0 errors)
   - `./bin/dev test`
   - `./bin/dev pack` (inspect all 4 packed nupkgs)
   - `ganda repo audit` clean

## Checklist

- [ ] Bump `TimeWarp.Pele` and `TimeWarp.Ramani.Packages` in `Directory.Packages.props` to their `nuget.org` versions and remove `github-timewarp` from `nuget.config` + `tools/dev-cli/github-packages-restore.cs`
- [ ] Update `.github/workflows/workflow.yml` to NuGet Trusted Publishing (`id-token: write`, `nuget/login@v1` with `user: TimeWarp.Enterprises`, `probe` mode, remove `packages: write` and `NuGetPackageSourceCredentials_github-timewarp`)
- [ ] Update `.timewarp/dev.jsonc` and `tools/dev-cli/endpoints/workflow-command*.cs` to push to `https://api.nuget.org/v3/index.json` and remove `AssertAllowedPublishSource`
- [ ] Bump `<Version>` to `1.0.0-beta.6` in `source/Directory.Build.props` and `tools/dev-cli/source/Directory.Build.props`, and update `readme.md`
- [ ] Update dev-cli tests, reinstall `./bin/dev`, and run `./bin/dev build`, `./bin/dev test`, `./bin/dev pack`, and `ganda repo audit`

## Session

- Created: 2555812 (2026-12-09)
- Implement oracle: implemented by implementer-claude (claude, vendor anthropic, model claude-opus-5-5, response model claude-opus-5-5), session b343b07a-3068-405d-aba0-3984f931ce85, max-turns 500, Blocked — 2026-12-09T11:58:49Z
- Implement oracle: implemented by implementer-claude (claude, vendor anthropic, model claude-opus-5-5, response model claude-opus-5-5), session e148e7c0-dd38-4c9f-a273-9aeb68b192db, max-turns 500, Blocked — 2026-12-09T12:38:28Z

## Notes

- Depends on `TimeWarp.Pele` (`timewarp-pele` `057`) and `TimeWarp.Ramani.Packages` (`timewarp-ramani` `046`) being live on `nuget.org`.
- Unblocks `timewarp-architecture` PR #782 (task `589`), which can then remove its `nuget.config` and `github-packages-restore.cs` plumbing and restore `TimeWarp.Muundo.Conformance` directly from `nuget.org`.
- Prior commit `62d3768` (before `kanban/done/009-*`) is a direct reference for `workflow.yml`'s `nuget/login@v1` + `probe` wiring.
- **Post-merge operator steps (Steven):**
  1. Make the repository public: `gh repo edit TimeWarpEngineering/timewarp-muundo --visibility public`.
  2. Add a NuGet.org Trusted Publishing policy under `TimeWarp.Enterprises` for owner `TimeWarpEngineering`, repo `timewarp-muundo`, workflow `workflow.yml` (empty environment).
  3. Verify Trusted Publishing with `gh workflow run workflow.yml --repo TimeWarpEngineering/timewarp-muundo -f mode=probe`.
  4. Cut the `1.0.0-beta.6` release via `dev release` (`tw-release`) so all 4 packages are live on `nuget.org`.

## Blocked

2026-12-09: TimeWarp.Ramani.Packages 1.0.0-beta.29+ must be on nuget.org (timewarp-ramani task 046 is still in to-do; nuget.org has no version of the package). TimeWarp.Pele 1.0.0-beta.7 is already on nuget.org. https://www.nuget.org/packages/TimeWarp.Ramani.Packages

- https://www.nuget.org/packages/TimeWarp.Ramani.Packages

## Parked

2026-12-09 at implement: TimeWarp.Ramani.Packages 1.0.0-beta.29+ must be on nuget.org (timewarp-ramani task 046 is still in to-do; nuget.org has no version of the package). TimeWarp.Pele 1.0.0-beta.7 is already on nuget.org. https://www.nuget.org/packages/TimeWarp.Ramani.Packages

No failing command output.
