## Session

- Implementation under ganda task work, task 026.
- Implement oracle: implemented by implementer-codex (codex, vendor openai, model gpt-6.3-astra), session not reported, max-turns uncapped (no --max-turns flag; bound 500), Done — 2026-12-27T00:28:55Z
- Review oracle: review by reviewer-claude (claude, vendor anthropic, model claude-opus-5-6, response model claude-opus-5-6), session 8d8fd3d7-150b-4098-a265-27c49ae64fa3, max-turns 120, artifacts verdict.json — 2026-12-27T00:31:23Z
- Implement oracle: implement-fix-2 by implementer-codex (codex, vendor openai, model gpt-6.3-astra), session not reported, max-turns 500, Done — 2026-12-27T00:36:57Z

## Goal (implementer restatement)

Report every project reference that leads outside the project set, and fail the check on it.

- RR-core-01. Put every project edge whose target is outside the set on the result, with its file and line, and fail conformance on it.
- Decide by the target of the edge, not by the text of the include. An include with a property that reaches a listed project must not be reported.
- The core reader does not resolve MSBuild properties. It reports the reference and fails the check.
- RR-roslyn-03. In the namespace reader, report each project it walked that is not in the set. Do not skip it silently.
- RR-core-10. Correct the Design region at project-set-reader.cs:11-12, then the three document lines in readme.md:29, readme.md:40 and glossary.md:12.
- Test a .csproj read with a property in the include.
- Test an unlisted target.
- Test a target that is not on disk.
- Test a file name that the model happens to bind. All four must fail the check.
- Check that each place still looks as described before changing it. Skipped imports are not part of this task. Stop before a release.

- Round 1 M1 and M2. Document the shared starting set, extra projects walked by MSBuild, and references that always fail conformance.
- Round 1 M3. Test a literal reference to an unlisted project that shares a listed project's file name.
- Round 1 M4. Run and record the core and Roslyn reader tests alongside conformance.

## Review

- Round 1: Blocked — open M1, M2, M3, M4
- Round 2: Done
## Notes

Verified the review findings against the claimed tree. Project discovery skips paths with remaining properties, while the graph can retain their file names. The old conformance fallback could bind a file name as an assembly. Roslyn also walks projects loaded through MSBuild that the input omitted.

## Results

SolutionReader keeps named project edges on the graph and reports missing or out-of-set targets in UnresolvedProjectEdges with the declaring file and line. Conformance fails those references without guessing an assembly name. Literal references match the listed path. When a property remains in the directory, the reader uses the unique project name without evaluating the property. NamespaceReader lists additional projects in ProjectsOutsideSet and preserves their namespace edges. The README and glossary describe the two readers and the limits of project discovery.

### How to validate

- Smoke by running the conformance test file below. Its outside fixture reads app.csproj directly and through solutions that include or omit lib. It also checks a missing target and a model binding the file stem.
- Expect the four incomplete reads to fail at the declaring file and line. The listed property target passes. The extra Roslyn project and the App to Lib namespace use remain visible.
- Smoke the literal.slnx case with the same conformance file. Expect the reference to other/lib.csproj to fail with its file and line even though lib/lib.csproj is listed.
- `./bin/dev build` passed with 1,015 warnings and zero errors.
- `dotnet run --file tests/timewarp-muundo-roslyn-tests/namespace-reader.failures.cs` passed 1 test.
- `dotnet run --file tests/timewarp-muundo-roslyn-tests/namespace-reader.generator.cs` passed all 3 tests.
- `dotnet run --file tests/timewarp-muundo-roslyn-tests/namespace-reader.read.cs` passed all 4 tests.
- `dotnet run --file tests/timewarp-muundo-roslyn-tests/namespace-reader.source-package.cs` passed all 2 tests.
- `dotnet run --file tests/timewarp-muundo-pele-tests/observed-package-diagram.render.cs` passed all 9 tests.
- `dotnet run --file tests/timewarp-muundo-pele-tests/observed-package-diagram.to-diagram.cs` passed all 14 tests.
- `dotnet run --file tests/timewarp-muundo-dev-tools-tests/observed-package-reader.read.cs` passed all 7 tests.
- `dotnet run --file tests/timewarp-muundo-conformance-tests/solution-conformance.check.cs` passed all 17 tests.
- `dotnet run --file tests/timewarp-muundo-tests/solution-reader.list-projects.cs` passed all 4 tests.
- `dotnet run --file tests/timewarp-muundo-tests/solution-reader.read.cs` passed all 18 tests.
- `dotnet run --file tests/timewarp-muundo-roslyn-tests/source-package-files.try-get-id.cs` passed all 3 tests.
- `ganda repo audit --fix` passed with 48 checks passed, zero failures and three advisory warnings.

### Review disposition

- Two rounds, effort 2, roster `general`. Round 2 reviewed e4b5c1d.
- Final counts: 4 suggestions fixed (M1, M2, M3, M4), 1 nit wontfix (M5), 0 open.
- Disposition: accepted-exceptions. M5 needs a constructed setup: a property in the directory of an include that leads to an unlisted project with a listed project's file name. The card decided that the core reader does not resolve MSBuild properties, and the readme and the SolutionReader Design region state the limit.
- The goal restatement matches the card. No misread was found.
- Artifacts: `review/review-framework.md`, `review/round-1/`, and `review/round-2/`, which the host writes.
