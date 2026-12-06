# Master CI packs the nupkgs and uploads them as Packages-N so dev release can find them

## Description

The first release of this repo cannot be cut. Release-pending wave `20261206T211935Z-5dd746`
(reposet `architecture`, 2026-12-06) merged task 006 and then parked at the release:

```
wave: tier 5 timewarp-muundo parked (Release 1.0.0-beta.1 refused: dev release --dry-run
refused: Error: no successful CI run of workflow.yml with a Packages-* artifact exists for
7e125479… Commit 75e9213a… changes Directory.Packages.props (and 2 more), outside kanban/, so
no earlier green run can stand in for it. (still refused after 60 minutes))
```

The wave waited 60 minutes for master CI. Waiting cannot help: the master run for 75e9213a
(run 47704800238, `CI/CD`, push) finished green and uploaded no artifact at all.
`gh api repos/TimeWarpEngineering/timewarp-muundo/actions/runs/47704800238/artifacts` returns
an empty list.

Cause, read from master:

- `.github/workflows/workflow.yml` has an `Upload Artifacts` step that uploads
  `artifacts/packages/*.nupkg` as `Packages-${{ github.run_number }}`.
- Four projects are packable: `timewarp-muundo`, `timewarp-muundo-conformance`,
  `timewarp-muundo-pele`, `timewarp-muundo-roslyn`.
- `tools/dev-cli/endpoints/` has `build`, `test`, `verify-samples` and `workflow` commands and
  no pack. Nothing in `tools/` or the workflow writes to `artifacts/packages`, so the upload
  step finds no file.

The workflow header says "push/PR: verify (and pack if the repo's workflow command packs)".
This repo's workflow command does not pack.

Same fault as timewarp-heroicons 018 and timewarp-multiavatar 016, both merged. Those are the
working examples to copy.

## Checklist

- [ ] The CI pipeline on a master push packs all four packable projects into `artifacts/packages/`
- [ ] A master push run uploads a `Packages-N` artifact holding the four `.nupkg` files
- [ ] `./bin/dev release --dry-run` on master passes the artifact check
- [ ] `ganda repo audit` passes

## Session

- Created: 0419ac41-8a5e-4219-b5dc-413ae12783ef (2026-12-07), filed from the jenzi session for Steven after the release-pending wave parked

## Notes

After this merges, `ganda task wave --resume 20261206T211935Z-5dd746` releases 1.0.0-beta.1.
