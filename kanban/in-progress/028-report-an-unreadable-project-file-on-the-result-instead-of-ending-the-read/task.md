# Report an unreadable project file on the result instead of ending the read

## Description

The repository review found the problems below. This task fixes them together.

## Depends on

- 027

## Checklist

- [x] **RR-core-04:** One malformed file ends the read and the error does not name it.

## What to do

Move `ProjectReadFailure` from the Roslyn package to core. A malformed solution file still throws, with its path in the
message.

Done when: a malformed project is named on the result, and the DevTools drawing still shows the other projects.

## Findings

### RR-core-04

- **Where:** `source/timewarp-muundo/project-file-reader.cs:51`; `source/timewarp-muundo/slnx-document.cs:18`;
  documented exceptions at `source/timewarp-muundo/solution-reader.cs:37-40`
- **Fix:** this settles the choice the boundary file left open. Report the unreadable project on the result. The type for
  it exists, `ProjectReadFailure`, but it lives in the Roslyn package and has to move to core. Conformance already fails
  on that list. A malformed solution file should still throw, with its path in the message.

## Constraints

- Check that each place still looks as described before changing it. The review read snapshot 720d86197.
- Change only what this card names. Stop before a release.

## Session

- Created: 7ef948fc-fb79-4fad-a956-513f8ad91c1d (2026-12-26), from CodeAlta session 01a2a7af-473b-7716-8c09-1d6a65247058

## Notes

Steven asked on 2026-12-26 to file the recommendations of the finished repository reviews, with the suggested answers, and to start them. This card is recommendation T7 of the repository review in task 020. The evidence is in `repo-review/boundaries/` there, and the final wording in `repo-review/disposition.md`.
