## Session

- Implementation: task 034, 2026-12-27, Codex.
- Implement oracle: implemented by implementer-codex (codex, vendor openai, model gpt-6.3-astra), session not reported, max-turns uncapped (no --max-turns flag; bound 500), Done — 2026-12-27T02:46:37Z
- Review oracle: review by reviewer-claude (claude, vendor anthropic, model claude-opus-5-6, response model claude-opus-5-6), session fd3f4810-b06f-4f5c-a44d-128322ccb10e, max-turns 80, artifacts verdict.json — 2026-12-27T02:48:07Z
- Implement oracle: implement-fix-2 by implementer-codex (codex, vendor openai, model gpt-6.3-astra), session not reported, max-turns 500, Done — 2026-12-27T02:50:04Z
- Implement oracle: implement-fix-3 by implementer-codex (codex, vendor openai, model gpt-6.3-astra), session not reported, max-turns 500, Done — 2026-12-27T02:57:57Z
- Conflict: ci found origin/master (ea5fabc5b) conflicting in readme.md, source/timewarp-muundo-conformance/conformance-check-options.cs, source/timewarp-muundo-conformance/solution-conformance.cs; implement merges that commit and resolves (try 1 of 2) — 2026-12-27T02:53:58Z

## Goal (implementer restatement)

- Add a project-level check that does not compile the solution.
- RR-conformance-04: Every check compiles the whole solution, even with no namespace rule.
- Let the caller ask for a project-level check, which skips `NamespaceReader`.
- It has to be explicit: a bound name may be an assembly or a namespace, so the model cannot say that it has no namespace rule.
- State in the option's comment that a project-level check does not see compile failures.
- Task 032 comes first: without it, an unrestored source-only package would pass silently.
- Check that each place still looks as described before changing it. The review read snapshot 720d86197.
- Change only what this card names. Stop before a release.
- M1 — Explain why ProjectOnly is explicit and still checks unknown package kinds in the Design region.
- M2 — Document the option and scope the Roslyn build host requirement to namespace checks in the readme.
- Resolve the conflicts with origin/master in readme.md, conformance-check-options.cs and solution-conformance.cs so both changes stand, and run the tests that cover those files.

## Review

- Round 1: Blocked — open M1, M2
- Round 2: Done
- Round 3: Done
## Notes

Task 032 is in done. The check still called NamespaceReader unconditionally, and task 032's unknown-kind check uses project edges independently of the namespace graph.

## Results

Callers can set `ConformanceCheckOptions.ProjectOnly` to check project and package references without compiling the solution. This skips namespace dependencies and compile failures and returns an empty namespace result. The default still checks both levels. Project-only checks retain errors for unrestored packages when the package kind affects the rule.

### Review

- Round 1 (0a59810) found no bugs. The fix pass addressed M1 in the Design region and M2 in the readme. See `review/round-1/`.
- Round 2 (6dcf527) confirmed both fixes and found nothing new. See `review/round-2/`.
- Round 3 (e39eda8) reviewed the merge of origin/master (fcfd964). Both changes stand, M1 and M2 stay fixed, and nothing new was found. See `review/round-3/`.
- Roster: general, effort 1, all three rounds. Final counts: 2 suggestions fixed, 0 open, 0 wontfix.
- Disposition: clean.

### How to validate

- Smoke — Run the two conformance files below. Compare the default and project-only checks on the refused and failed fixtures and the unrestored Library reference.
- Expect — ProjectOnly reports just the refused project edge, ignores the C# compile error and retains the unknown-kind error. The default catches both refused edges and the compile error.
- `./bin/dev build` passed with 46 warnings and zero errors on the final build.
- `dotnet run --file tests/timewarp-muundo-conformance-tests/solution-conformance.check.cs` passed 17/17 after folding the new assertions into the existing fixture tests to meet the 500-line audit limit.
- `dotnet run --file tests/timewarp-muundo-conformance-tests/solution-conformance.failures.cs` passed 2/2.
- `ganda repo audit --fix` passed 47 checks with zero failures and four warnings after the line-cap fix.

### Documentation fix pass

- Smoke — Compare the readme and Design region with the ProjectOnly branch in SolutionConformance.Check.
- Expect — Both describe the default namespace check and the explicit opt-in to skip it. The readme warns that compile failures go unseen.
- `./bin/dev build` passed with 180 warnings and zero errors.
- No tests rerun. Only documentation and comments changed, and neither finding named a test file.
- `ganda repo audit --fix` passed with 48 checks, zero failures and three warnings.

#### CI conflict resolution

Integrated origin/master (fcfd964) into the task branch. ProjectOnly coexists with UnclaimedErrorKinds and AcceptedUnlistedPaths. The failed fixture now binds its bad assembly so the unclaimed project rule cannot mask the compile failure.

- Smoke — Run both scripts below against the combined changes.
- Expect — The default check reports the compile failure. ProjectOnly passes that fixture and still rejects an unknown package kind when the rule depends on it. Unclaimed and unlisted projects fail by default.
- `./bin/dev build` passed with 565 warnings and zero errors.
- `dotnet run --file tests/timewarp-muundo-conformance-tests/solution-conformance.check.cs` passed 17/17.
- `dotnet run --file tests/timewarp-muundo-conformance-tests/solution-conformance.failures.cs` passed 2/2.
- `ganda repo audit --fix` passed 48 checks with zero failures and three warnings (build code style, CI coverage and one unmatched path).
