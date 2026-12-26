# Make banned API uses and compiler warnings fail the build

## Description

The repository review found the problems below. This task fixes them together.

## Decisions

- The TWA0053 and TWA0023 warnings stay warnings for now.

## Checklist

- [ ] **RR-build-release-08:** The build prints 993 warnings and none can fail it.

## What to do

The last build log had only TWA0053 and TWA0023 warnings, so making RS0030 and compiler warnings errors should not break
anything. Confirm that with a build. The two TWA rules stay as they are until Q3 is answered.

## Findings

### RR-build-release-08

- **Where:** `Directory.Build.props:3-8`; `BannedSymbols.txt:2-3`
- **Fix:** make RS0030 and compiler warnings errors now, since the build has none. Then decide the two TWA rules
  once: fix the code, or turn them off with a reason. Leaving them as warnings nobody reads is the one option to drop.

## Constraints

- Check that each place still looks as described before changing it. The review read snapshot 720d86197.
- Change only what this card names. Stop before a release.

## Session

- Created: 7ef948fc-fb79-4fad-a956-513f8ad91c1d (2026-12-26), from CodeAlta session 01a2a7af-473b-7716-8c09-1d6a65247058

## Notes

Steven asked on 2026-12-26 to file the recommendations of the finished repository reviews, with the suggested answers, and to start them. This card is recommendation T20 of the repository review in task 020. The evidence is in `repo-review/boundaries/` there, and the final wording in `repo-review/disposition.md`.
