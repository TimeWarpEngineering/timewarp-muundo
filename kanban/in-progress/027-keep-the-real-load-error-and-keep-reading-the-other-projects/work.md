## Session

- Implementation under ganda task work 027, 2026-12-27.
- Implement oracle: implemented by implementer-codex (codex, vendor openai, model gpt-6.3-astra), session not reported, max-turns uncapped (no --max-turns flag; bound 500), Done — 2026-12-27T01:05:13Z
- Review oracle: review by reviewer-claude (claude, vendor anthropic, model claude-opus-5-6, response model claude-opus-5-6), session 75d99046-547e-4af2-a322-0b7773f1cc06, max-turns 80, artifacts verdict.json — 2026-12-27T01:08:00Z

## Goal (implementer restatement)

- Keep the real load error, and keep reading the other projects.
- RR-roslyn-02 — Keep load diagnostics, separate the messages that are not fatal, and catch build host load exceptions for each project.
- An empty document list does not prove that a load failed, so do not use it as the test.
- MSBuild warnings arrive with the same Failure kind as errors, so list the non-fatal ones separately.
- Cancellation must still end the read.
- RR-roslyn-07 — Use the diagnostic's own text form, which includes the path, line, and column. Make the path relative to the root, as edge evidence is.
- The unloadable test asserts MSBuild's own message and that healthy projects are still read.
- Check that each place still looks as described before changing it. Change only what this card names. Stop before a release.

## Review

- Round 1: Blocked — open M1, M2, M3

## Notes

Task 025 is merged. The reader still discards workspace failures for loaded paths, filters out direct build host exceptions and formats compile errors with only the ID and message. The fixture only checked for a nonempty list.

Roslyn 5.13 discards MSBuild severity when it formats workspace diagnostics. A Failure for a missing project or a project without an output path counts as a load failure. Only the placeholder is skipped when another target at that path has an output. Messages on projects with output paths are available in LoadMessages. The build host exception is internal, so the filter matches its full type name. Direct cancellation and aggregates containing cancellation escape the filter.

## Results

NamespaceReader preserves MSBuild's load error, skips compilation of failed placeholders and continues reading healthy projects. Non-fatal workspace messages are available in LoadMessages. Compile errors include Roslyn's file, line and column relative to the project set root.

### Review

- Round 1, effort 1, roster `general`, reviewer claude-opus-5-6, on c3332c0: 1 bug, 1 suggestion and 1 nit, all open. No disposition yet. A fix pass is needed for M1, M2 and M3. Files are under `review/round-1/`.
- M1 comes from a run of a temporary project outside the repository: a restored package missing from the package folder leaves the real MSBuild error in LoadMessages, while ProjectFailures shows only CS0246.

### How to validate

- `./bin/dev build` passed with warnings and zero errors.
- Smoke — `dotnet run --file tests/timewarp-muundo-roslyn-tests/namespace-reader.failures.cs` passed (1/1).
- Expect the malformed project to report the XML root error without CS5001, the healthy project's warning to appear separately, and CS0029 to point to bad/bad.cs(5,24). Both Peer and Broken retain edges to Stable.
- `ganda repo audit --fix` passed 48 checks with zero failures and three warnings (build-code-style, ci-code-coverage, written-paths).
