# Keep the real load error, and keep reading the other projects

## Description

The repository review found the problems below. This task fixes them together.

## Depends on

- 025

## Checklist

- [ ] **RR-roslyn-02:** The real MSBuild load error is dropped and an unrelated one is reported.
- [ ] **RR-roslyn-07:** A compile failure has no file or line.

## What to do

An empty document list does not prove that a load failed, so do not use it as the test. MSBuild warnings arrive with the
same `Failure` kind as errors, so list the non-fatal ones separately. Cancellation must still end the read. Add the file
and line to compile failures in the same change.

It follows task 025 because task 025 removes the MSBuild types that `IsLoadFailure` uses.

Done when: the `unloadable` test asserts MSBuild's own message and that healthy projects are still read.

## Findings

### RR-roslyn-02

- **Where:** `source/timewarp-muundo-roslyn/namespace-reader.cs:190-197` and `:227-242`; the test that misses it,
  `tests/timewarp-muundo-roslyn-tests/namespace-reader.failures.cs:41-43`
- **Fix:** keep load diagnostics, separate the messages that are not fatal, and catch build host load exceptions for each
  project. Cancellation must still end the read.

### RR-roslyn-07

- **Where:** `source/timewarp-muundo-roslyn/namespace-reader.cs:119`
- **Fix:** use the diagnostic's own text form, which includes the path, line, and column. Make the path relative to the
  root, as edge evidence is.

## Constraints

- Check that each place still looks as described before changing it. The review read snapshot 720d86197.
- Change only what this card names. Stop before a release.

## Session

- Created: 7ef948fc-fb79-4fad-a956-513f8ad91c1d (2026-12-26), from CodeAlta session 01a2a7af-473b-7716-8c09-1d6a65247058

## Notes

Steven asked on 2026-12-26 to file the recommendations of the finished repository reviews, with the suggested answers, and to start them. This card is recommendation T6 of the repository review in task 020. The evidence is in `repo-review/boundaries/` there, and the final wording in `repo-review/disposition.md`.
