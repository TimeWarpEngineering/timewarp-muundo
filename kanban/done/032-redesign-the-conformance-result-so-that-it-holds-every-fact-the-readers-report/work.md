## Goal (implementer restatement)

Redesign the conformance result so that it holds every fact the readers report
- **RR-conformance-08:** The check drops the list of packages whose kind is unknown.
- **RR-conformance-09:** Delete the five-argument result constructor; derive `HasErrors` from errors, not text.
- **RR-diagrams-01:** The result of a conformance check cannot be drawn as violations; the two sides use different names.
Decide the whole shape of the result and the options here, so that task 033 and task 034 only add to it (`synthesis.md`, root cause B):
- the result holds the two read results
- each violation carries the observed edge, with the names the drawing uses
- `HasErrors` and the message both come from one list of errors
- an unknown package kind is an error when the model binds that package and the edge passed as an ordinary reference

Done when: a test draws the violations of the `refused` fixture and finds a violation edge.
- Check that each place still looks as described before changing it. The review read snapshot 720d86197.
- Change only what this card names. Stop before a release.

## Session

Task 032 implementation in the claimed worktree.
- Implement oracle: implemented by implementer-codex (codex, vendor openai, model gpt-6.3-astra), session not reported, max-turns uncapped (no --max-turns flag; bound 500), Done — 2026-12-27T02:02:01Z
- Implement oracle: implemented by implementer-codex (codex, vendor openai, model gpt-6.3-astra), session not reported, max-turns uncapped (no --max-turns flag; bound 500), Done — 2026-12-27T02:07:54Z
- Conflict: verify found origin/master (a60020697) conflicting in source/timewarp-muundo-conformance/conformance-check-result.cs; implement merges that commit and resolves (try 1 of 2) — 2026-12-27T02:02:05Z
- Review oracle: round 1, general, effort 2 (grok, model Grok 4.7), session 01a2b541-e08b-7501-9f98-2620fd5d00d1, max-turns 120, clean — 2026-12-27
- Review oracle: review by reviewer-grok (grok, vendor xai, model grok-4.7, response model grok-4.7-build), session 01a2b541-e08b-7501-9f98-2620fd5d00d1, max-turns 120, artifacts verdict.json — 2026-12-27T02:16:23Z

## Review

- Round 1: Done

## Notes

Verify fix pass merged origin/master (a60020697) into task 032. The missing-project message uses MissingProject.File in the shared error list. The initial build reported CS1503 in two string assertions after upstream typed the reason as an enum. The test now checks AssetsFileAbsent and its presence or absence in the message.


The current checker had two public constructors and an internal constructor for unresolved project edges. The single internal constructor now takes both reader results and keeps the combined, path-deduplicated failure view. Finding constructors are internal. Existing warning options still apply. No new option is needed for a reference whose verdict depends on package kind.

## Results

Conformance checks retain both reader results, including their graphs and unknown package kinds. A violation exposes the original edge and its observed name pair so Pele can mark it without another read. When Ramani accepts an ordinary reference but would refuse a source package, an unknown kind fails the check. The error list supplies both the verdict and the failure message.

### How to validate

- Smoke by running the two conformance test files below in order.
- Expect the refused fixture to mark the observed app to lib edge as a violation while reporting App and Lib in the message. Expect unknown kinds to remain visible for unbound and already refused packages without adding a second error.
- `./bin/dev build` passed after the merge fix with 44 warnings and zero errors.
- `dotnet run --file tests/timewarp-muundo-conformance-tests/solution-conformance.check.cs` passed 17 of 17.
- `dotnet run --file tests/timewarp-muundo-conformance-tests/solution-conformance.failures.cs` passed 2 of 2.
- `ganda repo audit --fix` passed 48 checks with zero failures and three advisories on build code style, CI coverage and the unmatched _Imports.cs pattern in .editorconfig.

### Review

Round 1, roster general, effort 2. Counts: no findings. Disposition: clean. The implementer restatement matches the task. Reviewed `3546f9f749c3897ee6a3f2a8c99802519c48d73f`. The host writes `review/round-1/` from that round. Framework: `review/review-framework.md`.
