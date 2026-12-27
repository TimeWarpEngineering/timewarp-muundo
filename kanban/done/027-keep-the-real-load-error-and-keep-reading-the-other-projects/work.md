## Session

- Implementation under ganda task work 027, 2026-12-27.
- Implement oracle: implemented by implementer-codex (codex, vendor openai, model gpt-6.3-astra), session not reported, max-turns uncapped (no --max-turns flag; bound 500), Done — 2026-12-27T01:05:13Z
- Review oracle: review by reviewer-claude (claude, vendor anthropic, model claude-opus-5-6, response model claude-opus-5-6), session 75d99046-547e-4af2-a322-0b7773f1cc06, max-turns 80, artifacts verdict.json — 2026-12-27T01:08:00Z
- Implement oracle: implement-fix-2 by implementer-codex (codex, vendor openai, model gpt-6.3-astra), session not reported, max-turns 500, Done — 2026-12-27T01:13:02Z

## Goal (implementer restatement)

- M1 — Keep MSBuild Failure messages ahead of compile errors for the same project and cover a target that fails before ResolveAssemblyReferences.
- M2 — Run the Roslyn and conformance test files and record pass counts.
- M3 — Describe LoadMessages beside ProjectFailures in the readme.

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
- Round 2: Done
## Notes

Task 025 is merged. The reader still discards workspace failures for loaded paths, filters out direct build host exceptions and formats compile errors with only the ID and message. The fixture only checked for a nonempty list.

Roslyn 5.13 discards MSBuild severity when it formats workspace diagnostics. A Failure for a missing project or a project without an output path counts as a load failure. Only the placeholder is skipped when another target at that path has an output. The first pass sent all messages on projects with output paths to LoadMessages. Round 1 showed that design-time targets can fail after evaluation sets the output path. The fix defers those messages until the reader knows which projects compiled with errors. The build host exception is internal, so the filter matches its full type name. Direct cancellation and aggregates containing cancellation escape the filter.

## Results

NamespaceReader preserves MSBuild's load error, skips compilation of failed placeholders and continues reading healthy projects. When a design-time target fails and compilation reports errors, ProjectFailures lists the MSBuild messages first. LoadMessages includes workspace warnings and MSBuild messages for projects that compiled without errors. Compile errors include Roslyn's file, line and column relative to the project set root.

### Review

- Round 1, effort 1, roster `general`, reviewer claude-opus-5-6, on c3332c0: 1 bug, 1 suggestion and 1 nit, all open. No disposition yet. A fix pass is needed for M1, M2 and M3. Files are under `review/round-1/`.
- M1 comes from a run of a temporary project outside the repository: a restored package missing from the package folder leaves the real MSBuild error in LoadMessages, while ProjectFailures shows only CS0246.

- Fix pass addressed M1 with the failing target fixture and deferred classification, M2 with all six runfiles below and M3 with the readme and API description.
- Round 2, effort 2, roster `general`, reviewer claude-opus-5-6, on 311d3c2: M1, M2 and M3 are fixed and there are no new findings. The review read the fix and the recorded results and ran no tests.
- Final counts: 1 bug, 1 suggestion and 1 nit, all fixed. 0 open, 0 wontfix.
- Disposition: `clean` after 2 rounds. Files are under `review/round-1/` and `review/round-2/`.

### How to validate

- `./bin/dev build` passed with warnings and zero errors.
- Smoke — run the following files sequentially. The dev CLI has no test files parameter.
- `dotnet run --file tests/timewarp-muundo-roslyn-tests/namespace-reader.failures.cs` passed (1/1).
- `dotnet run --file tests/timewarp-muundo-roslyn-tests/namespace-reader.generator.cs` passed (3/3).
- `dotnet run --file tests/timewarp-muundo-roslyn-tests/namespace-reader.read.cs` passed (4/4).
- `dotnet run --file tests/timewarp-muundo-roslyn-tests/namespace-reader.source-package.cs` passed (2/2).
- `dotnet run --file tests/timewarp-muundo-roslyn-tests/source-package-files.try-get-id.cs` passed (3/3).
- `dotnet run --file tests/timewarp-muundo-conformance-tests/solution-conformance.check.cs` passed (17/17).
- Expect the failed target's “Reference resolution failed” message before compiler errors and absent from LoadMessages. Expect the healthy warning only in LoadMessages, the malformed project's XML error without CS5001, and CS0029 at bad/bad.cs(5,24). Peer and Broken retain edges to Stable. Conformance rejects failed projects and reports a missing project once.
- `ganda repo audit --fix` passed 48 checks with zero failures and three warnings (build-code-style, ci-code-coverage, written-paths).
