# Clean up the dev CLI commands and delete the unused version file

## Description

The repository review found the problems below. This task fixes them together.

## Checklist

- [x] **RR-build-release-06:** `dev build --clean` cleans Debug and builds Release.
- [x] **RR-build-release-10:** `dev verify-samples` reports success without checking anything.
- [x] **RR-build-release-11:** Replace the local `test` command with the one DevCli ships.
- [x] **RR-build-release-12:** Delete the unused dev CLI version props file and its readme step.

## What to do

- Delete the `--clean` option of `dev build`.
- Make `verify-samples` say that there are no samples. The command itself can go after TimeWarpEngineering/timewarp-ganda#945.
- Use DevCli's `test` command. Confirm first that a full run still goes through the solution.
- Delete `tools/dev-cli/source/Directory.Build.props` and the readme step that updates it.

## Findings

### RR-build-release-06

- **Where:** `tools/dev-cli/endpoints/build-command.cs:15-16` and `:60-71`
- **Fix:** delete the option and `CleanAsync`. `dev clean` already removes every `bin` and `obj` folder, and nothing in
  the repository uses the flag.

### RR-build-release-10

- **Where:** `tools/dev-cli/endpoints/verify-samples-command.cs:22-28`
- **Fix:** the audit check `dev-cli-capabilities` requires the command, so it cannot simply be deleted here. Print "No
  samples in this repository" now. In ganda, drop the requirement for a repository without a `samples/` folder, then
  delete the file.

### RR-build-release-11

- **Where:** `tools/dev-cli/endpoints/test-command.cs:12-88`
- **Fix:** delete the local file, compile the shared one with its Jaribu runner, and register the runner. Check first
  that the full-suite run still goes through the solution, because these tests run as projects under the testing
  platform as well as single files.

### RR-build-release-12

- **Where:** `tools/dev-cli/source/Directory.Build.props:1-20`; `readme.md:112`
- **Fix:** delete the file and the readme clause. The audit does not put it back: ganda writes this template only when
  a repository has no `dev.cs`. Twelve other sibling checkouts have the same file, so the ganda template should lose it
  too.

## Constraints

- Check that each place still looks as described before changing it. The review read snapshot 720d86197.
- Change only what this card names. Stop before a release.

## Session

- Created: 7ef948fc-fb79-4fad-a956-513f8ad91c1d (2026-12-26), from CodeAlta session 01a2a7af-473b-7716-8c09-1d6a65247058

## Notes

Steven asked on 2026-12-26 to file the recommendations of the finished repository reviews, with the suggested answers, and to start them. This card is recommendation T22 of the repository review in task 020. The evidence is in `repo-review/boundaries/` there, and the final wording in `repo-review/disposition.md`.
