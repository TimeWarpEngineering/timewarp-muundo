# Fail the check on a project the model does not name, and name all five packages in this repository's model

## Description

The repository review found the problems below. This task fixes them together.

## Depends on

- 032

## Checklist

- [x] **RR-conformance-02:** Unclaimed names carry no kind, so a project missing from the model cannot fail the check.
- [x] **RR-conformance-03:** This repository's own model leaves out Pele and DevTools.
- [x] **RR-conformance-06:** Known out-of-solution projects cannot be excluded, so the unlisted-project error stays off.
- [x] **RR-conformance-10:** Documentation drift: readme does not say a bound name matches exactly.

## What to do

- Put a closed kind on each unclaimed name: project, namespace, or package. Unclaimed projects are errors by default.
- Replace the unlisted-project switch with a list of accepted files and folders. An entry that matches nothing is an
  error.
- This repository's test then fails until the model names Pele, DevTools, their two outside packages, and the test
  projects. Declare the dependencies that exist today. That enforces rules R5 to R7 and closes gap G1 in
  `architecture.md`. Record the answer to gap G2 in the core package's Design region.
- Say in the readme that a bound name matches exactly.

## Findings

### RR-conformance-02

- **Where:** `source/timewarp-muundo-conformance/unclaimed-name-finding.cs:10-40`;
  `source/timewarp-muundo-conformance/conformance-check-options.cs:16`;
  `source/timewarp-muundo-conformance/solution-conformance.cs:89-107` and `:198-210`
- **Fix:** put a closed kind on the finding (project, namespace, package) and let the option name the kinds that
  are errors. Make an unclaimed project an error by default. Key the "seen" set by name and kind, because a project
  and a namespace often share a name. The consumer can then delete its loop.

### RR-conformance-03

- **Where:** `tests/timewarp-muundo-conformance-tests/solution-conformance.check.cs:360-372`, asserted at `:114-135`
- **Fix:** add `Pele`, `DevTools`, `TimeWarp.Pele`, and `TimeWarp.DevTools.Diagrams` to the model with the
  dependencies the projects have today, and decide the G1 gap while doing it.

### RR-conformance-06

- **Where:** `source/timewarp-muundo-conformance/conformance-check-options.cs:18-23`;
  `source/timewarp-muundo-conformance/solution-conformance.cs:109-112`
- **Fix:** replace the bool with the list of paths the caller accepts as unlisted, relative to the solution
  directory. Anything else unlisted is an error. An accepted path that matches nothing should be an error too, so
  the list cannot go stale.

### RR-conformance-10

- **Where:** `readme.md`, Conformance section, "A namespace is matched by its namespace"
- **Fix:** say in the readme that a name matches exactly and that nested namespaces need their own binding. Matching
  a namespace with everything under it would be a Ramani feature, not a change here.

## Constraints

- Check that each place still looks as described before changing it. The review read snapshot 720d86197.
- Change only what this card names. Stop before a release.

## Session

- Created: 7ef948fc-fb79-4fad-a956-513f8ad91c1d (2026-12-26), from CodeAlta session 01a2a7af-473b-7716-8c09-1d6a65247058

## Notes

Steven asked on 2026-12-26 to file the recommendations of the finished repository reviews, with the suggested answers, and to start them. This card is recommendation T12 of the repository review in task 020. The evidence is in `repo-review/boundaries/` there, and the final wording in `repo-review/disposition.md`.
