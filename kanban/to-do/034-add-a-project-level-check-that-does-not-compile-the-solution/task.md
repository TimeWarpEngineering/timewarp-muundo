# Add a project-level check that does not compile the solution

## Description

The repository review found the problems below. This task fixes them together.

## Depends on

- 032

## Checklist

- [ ] **RR-conformance-04:** Every check compiles the whole solution, even with no namespace rule.

## What to do

The caller has to ask for this level, because the model cannot say that it has no namespace rule. State in the option's
comment that a project-level check does not see compile failures. task 032 comes first: without it, an unrestored source-only
package would pass silently.

## Findings

### RR-conformance-04

- **Where:** `source/timewarp-muundo-conformance/solution-conformance.cs:63`
- **Fix:** let the caller ask for a project-level check, which skips `NamespaceReader`. It has to be explicit: a
  bound name may be an assembly or a namespace (`assembly-names.cs:5`), so the model cannot say that it has no
  namespace rule. A project-level check does not see compile failures, and the option's comment should say so.

## Constraints

- Check that each place still looks as described before changing it. The review read snapshot 720d86197.
- Change only what this card names. Stop before a release.

## Session

- Created: 7ef948fc-fb79-4fad-a956-513f8ad91c1d (2026-12-26), from CodeAlta session 01a2a7af-473b-7716-8c09-1d6a65247058

## Notes

Steven asked on 2026-12-26 to file the recommendations of the finished repository reviews, with the suggested answers, and to start them. This card is recommendation T13 of the repository review in task 020. The evidence is in `repo-review/boundaries/` there, and the final wording in `repo-review/disposition.md`.
