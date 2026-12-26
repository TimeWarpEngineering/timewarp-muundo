# Move the assembly name into the core project reader

## Description

The repository review found the problems below. This task fixes them together.

## Depends on

- 031

## Decisions

- No. The core reader does not resolve MSBuild properties. It reports the reference and fails the check.

## Checklist

- [ ] **RR-conformance-07:** Assembly names have a second, internal project-file reader; move the fact to core.

## What to do

Fill the name on `ProjectSetEntry` in the one project reader and delete `assembly-names.cs`. If Q1 is answered yes, both
use the same property code.

## Findings

### RR-conformance-07

- **Where:** `source/timewarp-muundo-conformance/assembly-names.cs:15-84`
- **Fix:** move the assembly name to core, as a property of `ProjectSetEntry` filled by the one project-file reader,
  and delete `assembly-names.cs`. Consumers then read it from `ListProjects`.

## Constraints

- Check that each place still looks as described before changing it. The review read snapshot 720d86197.
- Change only what this card names. Stop before a release.

## Session

- Created: 7ef948fc-fb79-4fad-a956-513f8ad91c1d (2026-12-26), from CodeAlta session 01a2a7af-473b-7716-8c09-1d6a65247058

## Notes

Steven asked on 2026-12-26 to file the recommendations of the finished repository reviews, with the suggested answers, and to start them. This card is recommendation T14 of the repository review in task 020. The evidence is in `repo-review/boundaries/` there, and the final wording in `repo-review/disposition.md`.
