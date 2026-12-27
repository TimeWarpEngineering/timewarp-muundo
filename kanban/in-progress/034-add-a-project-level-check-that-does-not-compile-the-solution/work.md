## Session

- Implementation: task 034, 2026-12-27, Codex.
- Implement oracle: implemented by implementer-codex (codex, vendor openai, model gpt-6.3-astra), session not reported, max-turns uncapped (no --max-turns flag; bound 500), Done — 2026-12-27T02:46:37Z
- Review oracle: review by reviewer-claude (claude, vendor anthropic, model claude-opus-5-6, response model claude-opus-5-6), session fd3f4810-b06f-4f5c-a44d-128322ccb10e, max-turns 80, artifacts verdict.json — 2026-12-27T02:48:07Z

## Goal (implementer restatement)

- Add a project-level check that does not compile the solution.
- RR-conformance-04: Every check compiles the whole solution, even with no namespace rule.
- Let the caller ask for a project-level check, which skips `NamespaceReader`.
- It has to be explicit: a bound name may be an assembly or a namespace, so the model cannot say that it has no namespace rule.
- State in the option's comment that a project-level check does not see compile failures.
- Task 032 comes first: without it, an unrestored source-only package would pass silently.
- Check that each place still looks as described before changing it. The review read snapshot 720d86197.
- Change only what this card names. Stop before a release.

## Review

- Round 1: Blocked — open M1, M2

## Notes

Task 032 is in done. The check still called NamespaceReader unconditionally, and task 032's unknown-kind check uses project edges independently of the namespace graph.

## Results

Callers can set `ConformanceCheckOptions.ProjectOnly` to check project and package references without compiling the solution. This skips namespace dependencies and compile failures and returns an empty namespace result. The default still checks both levels. Project-only checks retain errors for unrestored packages when the package kind affects the rule.

### Review

- Round 1 (effort 1, general, commit 0a59810): no bugs. Two suggestions are open, M1 (Design region) and M2 (readme). Disposition is pending a fix pass. Files are under `review/round-1/`.

### How to validate

- Smoke — Run the two conformance files below. Compare the default and project-only checks on the refused and failed fixtures and the unrestored Library reference.
- Expect — ProjectOnly reports just the refused project edge, ignores the C# compile error and retains the unknown-kind error. The default catches both refused edges and the compile error.
- `./bin/dev build` passed with 46 warnings and zero errors on the final build.
- `dotnet run --file tests/timewarp-muundo-conformance-tests/solution-conformance.check.cs` passed 17/17 after folding the new assertions into the existing fixture tests to meet the 500-line audit limit.
- `dotnet run --file tests/timewarp-muundo-conformance-tests/solution-conformance.failures.cs` passed 2/2.
- `ganda repo audit --fix` passed 47 checks with zero failures and four warnings after the line-cap fix.
