# Delete the Roslynator settings

## Description

The repository review found the problems below. This task fixes them together.

## Depends on

- 039

## Decisions

- The unused Roslynator settings are deleted, as in timewarp-contracts.

## Checklist

- [x] **RR-build-release-09:** 52 `.editorconfig` lines configure an analyzer that is not referenced.

## What to do

Do it after task 039, so that new Roslynator warnings are handled by the rule task 039 sets.

## Findings

### RR-build-release-09

- **Where:** `.editorconfig:130-132` and `:341-412`; `tools/dev-cli/Directory.Build.props:12`
- **Fix:** choose one. Reference Roslynator as the siblings do, or delete the lines, the two RCS codes in the dev CLI
  props, and their baseline entries. The code reads as if the rules were meant to run, so the reference is the better
  first try, after RR-build-release-08 settles how warnings are handled.

## Constraints

- Check that each place still looks as described before changing it. The review read snapshot 720d86197.
- Change only what this card names. Stop before a release.

## Session

- Created: 7ef948fc-fb79-4fad-a956-513f8ad91c1d (2026-12-26), from CodeAlta session 01a2a7af-473b-7716-8c09-1d6a65247058

## Notes

Steven asked on 2026-12-26 to file the recommendations of the finished repository reviews, with the suggested answers, and to start them. This card is recommendation T21 of the repository review in task 020. The evidence is in `repo-review/boundaries/` there, and the final wording in `repo-review/disposition.md`.
