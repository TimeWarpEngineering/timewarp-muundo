# Publish releases to GitHub Packages instead of nuget.org

## Description

`timewarp-muundo` is a private repo, but its release job publishes to nuget.org.
`.github/workflows/workflow.yml` runs `nuget/login@v1` (OIDC trusted publishing, user
`TimeWarp.Enterprises`) and passes that key to the stock DevCli `workflow` command.

The `v1.0.0-beta.2` release on 2026-12-09 failed at that login
(run 48238094601): `No matching trust policy owned by user 'TimeWarp.Enterprises' was found.`
No policy exists and none should be created. A private repo's packages belong on the org
GitHub Packages feed, `https://nuget.pkg.github.com/TimeWarpEngineering/index.json`.

`timewarp-pele` is private and already does this. Use it as the model:

- its `workflow.yml` has no `nuget/login` step, grants `packages: write`, and passes
  `${{ github.token }}` as `--api-key`;
- its `tools/dev-cli/endpoints/workflow-command.cs` pushes to the GitHub Packages feed.

Read both with `gh api repos/TimeWarpEngineering/timewarp-pele/contents/<path>`.

No Muundo package has been published to either feed, and no other repo consumes one.
The `v1.0.0-beta.2` tag and GitHub Release exist with nothing published behind them.

## Requirements

- The release event and the break-glass dispatch push every packable project's nupkg to the
  org GitHub Packages feed with `GITHUB_TOKEN`. Nothing in the workflow or the dev CLI can
  push to nuget.org.
- Remove the `nuget/login` step, the `id-token: write` permission, and the `probe` dispatch
  mode with its result step. The job gets `packages: write`, which also covers the restore
  of `TimeWarp.Ramani.Packages` and `TimeWarp.Pele`.
- Release still promotes the CI-built `Packages-N` artifact and does not rebuild. The master
  push still uploads that artifact and fails when no nupkg is there (task 007).
- `dev release` guards still work: the "version not yet published" check must read the
  GitHub Packages feed for these packages. If the stock DevCli guard only reads nuget.org
  for this repo's ids, say so in Notes; do not weaken the guard.
- Prefer a DevCli setting or option over a copied `workflow-command.cs` if the pinned
  DevCli (4.0.0-beta.21) has one for the push source. Copy Pele's endpoint only when it
  does not, and record which in Notes.
- Bump `<Version>` to `1.0.0-beta.3` in `source/Directory.Build.props` and
  `tools/dev-cli/source/Directory.Build.props`. A re-run of the `v1.0.0-beta.2` release uses
  the workflow at the tagged commit, so beta.2 cannot pick up this fix.
- Update `readme.md` and any releasing guide so they name GitHub Packages as the feed.
- This task does not cut a release. No tag, no `dev release`.
- `./bin/dev build`, `./bin/dev test`, and `ganda repo audit` pass.

## Checklist

- [ ] Workflow has no nuget.org login, no `id-token`, no probe mode; has `packages: write`
- [ ] Release mode pushes to GitHub Packages with `GITHUB_TOKEN`
- [ ] Push-source approach (DevCli setting or Pele-style endpoint) recorded in Notes
- [ ] `dev release --dry-run` guard behavior against the GitHub feed recorded in Notes
- [ ] Version is 1.0.0-beta.3 in both props files
- [ ] Docs name GitHub Packages
- [ ] build, test, audit pass
- [ ] PR open, CI green

## Session

- Created: b1db3890-f0c7-446c-8e70-d40ea6d46ad0 (2026-12-09)
