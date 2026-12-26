# Use DevCli's shared release pipeline and delete the local copy

## Description

The repository review found the problems below. This task fixes them together.

## Depends on

- 024

This waits for the next release of `TimeWarp.Nuru.DevCli`, which has the shared release pipeline (TimeWarpEngineering/timewarp-nuru#647). Steven decides about releases.

## Checklist

- [ ] **RR-build-release-05:** A failed version check always aborts as "version already released".
- [ ] **RR-build-release-07:** The release pipeline is one of seven hand-kept copies; move it to DevCli.

## What to do

`timewarp-nuru` task 647 moved the pipeline into DevCli on 2026-12-26. No published version had it when this was written:
Nuru's master says 4.0.0-beta.32, and the newest restored package is beta.31. The shared version already has the right
abort message, so RR-build-release-05 needs no separate fix. It also requires a valid audit attestation by default, which
this repository's release job does not check today. Prove the change with `dev release --dry-run`.

If the DevCli release is delayed, fix the abort message in the local copy first.

## Findings

### RR-build-release-05

- **Where:** `tools/dev-cli/endpoints/workflow-command.release.cs:136-141`
- **Fix:** pass `CheckVersionAbort.FormatAbortReason(...)` from DevCli to `AbortPipeline`. DevCli added it for this
  mistake, and its Design region says a copied workflow command can call it. `timewarp-nuru` and `timewarp-multiavatar`
  do.

### RR-build-release-07

- **Where:** `tools/dev-cli/endpoints/workflow-command.cs`, `workflow-command.release.cs`, and
  `workflow-command.release-steps.cs` (779 lines)
- **Fix:** move the pipeline into DevCli as a `workflow` endpoint that a repository opts into, as DevCli already does
  for `test`, then delete the copies. That work belongs to `timewarp-nuru`. In this repository, take the three missing
  fixes and remove the two duplicates first.

## Constraints

- Check that each place still looks as described before changing it. The review read snapshot 720d86197.
- Change only what this card names. Stop before a release.

## Session

- Created: 7ef948fc-fb79-4fad-a956-513f8ad91c1d (2026-12-26), from CodeAlta session 01a2a7af-473b-7716-8c09-1d6a65247058

## Notes

Steven asked on 2026-12-26 to file the recommendations of the finished repository reviews, with the suggested answers, and to start them. This card is recommendation T23 of the repository review in task 020. The evidence is in `repo-review/boundaries/` there, and the final wording in `repo-review/disposition.md`.
