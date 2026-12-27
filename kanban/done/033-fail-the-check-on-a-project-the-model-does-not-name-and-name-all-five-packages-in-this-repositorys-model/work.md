## Goal (implementer restatement)

Fail the check on a project the model does not name, and name all five packages in this repository's model
- **RR-conformance-02:** Unclaimed names carry no kind, so a project missing from the model cannot fail the check.
- **RR-conformance-03:** This repository's own model leaves out Pele and DevTools.
- **RR-conformance-06:** Known out-of-solution projects cannot be excluded, so the unlisted-project error stays off.
- **RR-conformance-10:** Documentation drift: readme does not say a bound name matches exactly.

- Put a closed kind on each unclaimed name: project, namespace, or package. Unclaimed projects are errors by default.
- Replace the unlisted-project switch with a list of accepted files and folders. An entry that matches nothing is an error.
- This repository's test then fails until the model names Pele, DevTools, their two outside packages, and the test projects. Declare the dependencies that exist today. That enforces rules R5 to R7 and closes gap G1 in `architecture.md`. Record the answer to gap G2 in the core package's Design region.
- Say in the readme that a bound name matches exactly.

## Session

- Verify fix (2026-12-27) integrates origin/master at 049eb2591 into task 033 and preserves both sets of conformance failures.
- Fix pass 2 (2026-12-27) addresses M1, M2, and M3 from round 1.
- Implementation: 01a2b54e-8b88-77a0-809f-6d7b4c9d7212 (2026-12-27) · Implement task 033 in the claimed worktree after 032.
- Implement oracle: implemented by implementer-codex (codex, vendor openai, model gpt-6.3-astra), session not reported, max-turns uncapped (no --max-turns flag; bound 500), Done — 2026-12-27T02:34:11Z
- Review oracle: review by reviewer-claude (claude, vendor anthropic, model claude-opus-5-6, response model claude-opus-5-6), session 974a14d0-983a-41de-9328-2bb8d240a9b6, max-turns 120, artifacts verdict.json — 2026-12-27T02:36:16Z
- Implement oracle: implement-fix-2 by implementer-codex (codex, vendor openai, model gpt-6.3-astra), session not reported, max-turns 500, Done — 2026-12-27T02:40:12Z
- Implement oracle: implement-fix-2 by implementer-codex (codex, vendor openai, model gpt-6.3-astra), session not reported, max-turns 500, Done — 2026-12-27T02:47:35Z
- Conflict: verify found origin/master (049eb2591) conflicting in source/timewarp-muundo-conformance/conformance-check-result.cs; implement merges that commit and resolves (try 1 of 2) — 2026-12-27T02:40:13Z

## Review

- Round 1: Blocked — open M1, M2, M3
- Round 2: Done
## Notes
- The first audit after integrating master flagged the combined check file at 502 lines. Expression bodies for two single-return helpers brought it to 498 lines without changing assertions.

- G1. Roslyn and Conformance have no dependency on Pele or DevTools. The model allows only the current references between the named packages. Test projects have their own bindings and dependencies.
- G2. The core reader uses only .NET libraries at runtime. Build-time analyzers are separate. The Design region in `solution-reader.cs` records this decision.
- The two boolean options are replaced by `UnclaimedErrorKinds` and `AcceptedUnlistedPaths`. Existing callers that set a switch must migrate.

## Results

Solution conformance now fails by default when the model omits a project or a solution omits a project file. Callers can choose which unclaimed kinds fail and accept specific unlisted files or folders. Stale exceptions fail the check. The repository model covers all five product projects, their five test projects, and the external Pele and DevTools dependencies. The readme explains exact bindings and nested namespaces.

### How to validate

- Smoke. Run both conformance files below after building.
- Expect. The repository passes with only its three fixture folders accepted. The refused fixture reports separate project and namespace evidence for Lib. An isolated project, an unexpected unlisted file, or an unused exception fails the check. An unresolved assembly name also fails, while an unresolved package include remains a warning.
- `./bin/dev build` passed with 0 errors and 30 warnings on the final incremental build.
- `dotnet run --file tests/timewarp-muundo-conformance-tests/solution-conformance.check.cs` passed all 17 tests.
- `dotnet run --file tests/timewarp-muundo-conformance-tests/solution-conformance.failures.cs` passed both tests.
- `ganda repo audit --fix` passed with 48 checks passing, 0 failures and 3 advisories (build-code-style, ci-code-coverage, written-paths for the existing `_Imports.cs` pattern).

### Review

- Round 1 (effort 2, roster `general`) reviewed bc87def. No bugs. Open: 1 suggestion (M1) and 2 nits (M2, M3), all in the readme and the XML docs. The restated goal matches the task.
- Fix pass 2 addressed M1 by removing the obsolete warning default, M2 by binding App and declaring its two dependencies, and M3 by documenting unmatched accepted paths in the Design region and HasErrors summary.
- Round 2 (effort 2, roster `general`) reviewed the delta bc87def..3bc32df: the fix pass and the merge of origin/master at 049eb25. M1, M2 and M3 are fixed. No new findings.
- Final counts: 0 open, 3 fixed (1 suggestion, 2 nits), 0 wontfix. Disposition: `clean`. The record is in `review/review-framework.md`, `review/round-1/` and `review/round-2/`.
