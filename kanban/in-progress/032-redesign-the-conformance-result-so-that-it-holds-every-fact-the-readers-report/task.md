# Redesign the conformance result so that it holds every fact the readers report

## Description

The repository review found the problems below. This task fixes them together.

## Depends on

- 026
- 028

## Checklist

- [ ] **RR-conformance-08:** The check drops the list of packages whose kind is unknown.
- [ ] **RR-conformance-09:** Delete the five-argument result constructor; derive `HasErrors` from errors, not text.
- [ ] **RR-diagrams-01:** The result of a conformance check cannot be drawn as violations; the two sides use different names.

## What to do

Decide the whole shape of the result and the options here, so that task 033 and task 034 only add to it (`synthesis.md`, root
cause B):

- the result holds the two read results
- each violation carries the observed edge, with the names the drawing uses
- `HasErrors` and the message both come from one list of errors
- an unknown package kind is an error when the model binds that package and the edge passed as an ordinary reference

Done when: a test draws the violations of the `refused` fixture and finds a violation edge.

## Findings

### RR-conformance-08

- **Where:** `source/timewarp-muundo-conformance/solution-conformance.cs:114-122` and `:138-140`
- **Fix:** add the unknown kinds to `ConformanceCheckResult`. Make one an error when the model binds the package id
  and the edge was allowed only as a reference.

### RR-conformance-09

- **Where:** `source/timewarp-muundo-conformance/conformance-check-result.cs:20-39`, `:51-82`, and `:118`
- **Fix:** delete the constructor and make the remaining one internal, along with those of the finding types. Build
  one list of errors, and derive both `HasErrors` and `FailureMessage` from it.

### RR-diagrams-01

- **Where:** `source/timewarp-muundo-pele/observed-package-diagram.cs:53` and `:92`;
  `source/timewarp-muundo-pele/package-diagram-writer.cs:269-274`;
  `source/timewarp-muundo-conformance/conformance-violation.cs:20-38`
- **Fix:** put the observed pair on `ConformanceViolation`. `solution-conformance.cs` has the edge in hand when it maps
  names (`:141` and `:152`) and then drops it, so this is one more field on `MappedEdge` and one property. Then say in the
  readme which names a pair uses.

## Constraints

- Check that each place still looks as described before changing it. The review read snapshot 720d86197.
- Change only what this card names. Stop before a release.

## Session

- Created: 7ef948fc-fb79-4fad-a956-513f8ad91c1d (2026-12-26), from CodeAlta session 01a2a7af-473b-7716-8c09-1d6a65247058

## Notes

Steven asked on 2026-12-26 to file the recommendations of the finished repository reviews, with the suggested answers, and to start them. This card is recommendation T11 of the repository review in task 020. The evidence is in `repo-review/boundaries/` there, and the final wording in `repo-review/disposition.md`.
