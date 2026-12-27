## Session

- Implementation: 01a2b52a-6c68-7403-88d3-eacbe7f2316c (2026-12-27)
- Implement oracle: implemented by implementer-codex (codex, vendor openai, model gpt-6.3-astra), session not reported, max-turns uncapped (no --max-turns flag; bound 500), Done — 2026-12-27T01:50:30Z
- Review oracle: round 1, effort 2, roster general, commit 087d337 (2026-12-27)
- Review oracle: review by reviewer-claude (claude, vendor anthropic, model claude-opus-5-6, response model claude-opus-5-6), session d4f228e7-b68a-40b8-aa79-82d0c0ecf74e, max-turns 120, artifacts verdict.json — 2026-12-27T01:53:23Z

## Goal (implementer restatement)

Give each core fact one owner, and delete the unused members.

- **RR-core-05:** Delete unused `Resolve` and the four-argument result constructor.
- **RR-core-06:** `ProjectSet` does not own its invariants, so they are repeated.
- **RR-core-07:** `UnknownPackageKind.Reason` should be a closed enum.
- **RR-core-08:** `MissingProject.SolutionFile` often holds a non-solution file.
- `SolutionReadResult` holds the `ProjectSet` instead of copying its lists.
- The search for unlisted projects can then run only when a caller asks for it. The DevTools reader never does.
- Add all project nodes before reading references, so the flag, the branch, and the throw in `GraphAccumulator` can go.
- Check that each place still looks as described before changing it. The review read snapshot 720d86197.
- Change only what this card names. Stop before a release.
- Move the "prefers the solution named after the directory" test to `ListProjects`, and drop the `Resolve` mention in `project-set-reader.cs`.
- Make the `ProjectSet` and `ProjectSetEntry` constructors internal. Have `SolutionReadResult` take the `ProjectSet` and expose its lists.
- Add all project nodes first, then read references with a plain `TryAdd`. Delete the second `RelativeTo`.
- An enum with `AssetsFileAbsent`, `AssetsFileUnreadable`, and `PackageAbsent`, with the sentence built where it is shown. `TryClassify` then returns one closed result and the fallback goes away.
- Rename it to `File`, as on `UnresolvedReference` and `GraphEvidence`, and correct the comments and the "Solution line is 1-based" message.

## Review

- Round 1: Done

## Notes

The current reader already registers every listed project before it processes the collected references. That ordering lets TryAdd preserve the listed parent. No consumer in this repository displays the former package reason sentences. The classifier returns either the source-only flag or a reason, and unknown packages retain ordinary package edges.

## Results

ProjectSet now owns the missing and unlisted project lists. SolutionReadResult shares both lists, so readers that never ask for unlisted projects skip the directory scan. The graph keeps the parent from the project set. Package classification reports one of three typed reasons when it cannot determine the kind, and MissingProject.File identifies the declaring file. The unused Resolve method and list-based result constructors are gone.

### How to validate

Smoke — Run the reader, conformance and DevTools files below. The lazy discovery test adds projects before and after the first access to UnlistedProjects.

Expect — The first access includes only the earlier addition and both views share that snapshot. Directory selection prefers the matching solution, missing projects point to their declarations, and unknown packages keep ordinary edges.

- `./bin/dev build` passed with 988 warnings and zero errors.
- `dotnet run --file tests/timewarp-muundo-tests/solution-reader.read.cs` passed 18/18.
- `dotnet run --file tests/timewarp-muundo-tests/solution-reader.list-projects.cs` passed 6/6.
- `dotnet run --file tests/timewarp-muundo-tests/solution-reader.failures.cs` passed 3/3.
- `dotnet run --file tests/timewarp-muundo-conformance-tests/solution-conformance.check.cs` passed 17/17.
- `dotnet run --file tests/timewarp-muundo-dev-tools-tests/observed-package-reader.read.cs` passed 8/8.
- `ganda repo audit --fix` passed 48 checks with zero failures and three advisories for build code style, CI coverage and the unmatched _Imports.cs pattern in .editorconfig.

### Review disposition

- Round 1, effort 2, roster `general`: 0 findings (0 bug, 0 suggestion, 0 nit). Disposition: `clean`.
- The review read the diff and the recorded results. It did not rerun the build, tests or audit.
- Review files: `review/review-framework.md` and `review/round-1/`.
