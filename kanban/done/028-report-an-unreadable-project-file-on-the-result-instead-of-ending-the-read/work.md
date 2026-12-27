## Goal (implementer restatement)

- Report an unreadable project file on the result instead of ending the read.
- RR-core-04: One malformed file ends the read and the error does not name it.
- Move `ProjectReadFailure` from the Roslyn package to core.
- A malformed solution file still throws, with its path in the message.
- A malformed project is named on the result, and the DevTools drawing still shows the other projects.
- Conformance already fails on that list.
- Check that each place still looks as described before changing it. The review read snapshot 720d86197.
- Change only what this card names. Stop before a release.

## Session

Task 028 implementer, 2026-12-27, after task 027.

Verified the XML loads in ProjectFileReader and SlnxDocument and the exception documentation on SolutionReader. Direct project discovery also parses references before the graph read. It now stops traversal at an unreadable file and retains that entry for the graph read. Assembly name lookup skips failed entries. When Roslyn and core both report a path, conformance uses the core diagnostic once. The four-argument constructor is public so Roslyn can still put load messages first after the type moves to core.
- Implement oracle: implemented by implementer-codex (codex, vendor openai, model gpt-6.3-astra), session not reported, max-turns uncapped (no --max-turns flag; bound 500), Done — 2026-12-27T01:29:32Z
- Review oracle: review by reviewer-claude (claude, vendor anthropic, model claude-opus-5-6, response model claude-opus-5-6), session 735f14ce-7445-456f-bcc2-403d01914ced, max-turns 120, artifacts verdict.json — 2026-12-27T01:31:59Z

- Fix pass 2 covers M1 through M4 for unreadable targets, XML locations, relative diagnostic paths and reader documentation.
- Implement oracle: implement-fix-2 by implementer-codex (codex, vendor openai, model gpt-6.3-astra), session not reported, max-turns 500, Done — 2026-12-27T01:34:59Z

## Results

SolutionReader now reports unreadable project files on SolutionReadResult.ProjectFailures using the ProjectReadFailure type shared with Roslyn. Other projects keep their edges, and references to unreadable targets remain unresolved. DevTools draws the graph with a warning for each failed project. Conformance fails on those projects and lists unreadable targets among the reasons a reference cannot be judged. XML diagnostics name the project or import relative to the project set root. Malformed .slnx XML still throws an XmlException with the solution path and one line and position. The inner exception retains the parser detail.

### How to validate

- Smoke by reading a solution containing a truncated project and a healthy sibling that references it through SolutionReader, ObservedPackageReader and SolutionConformance. Then truncate the solution itself and repeat the read.
- Expect the broken project path and diagnostics on the result, the healthy project in the SVG, and one conformance failure for that file. Expect the edge message to include “missing, unreadable, or outside the project set” and the broken solution exception to show its path and position once.
- `./bin/dev build` passed with 812 warnings and zero errors on the fix pass.
- `dotnet run --file tests/timewarp-muundo-roslyn-tests/namespace-reader.failures.cs` passed 1/1, including diagnostic ordering.
- `dotnet run --file tests/timewarp-muundo-tests/solution-reader.read.cs` passed 20/20 before splitting out the new cases.
- `dotnet run --file tests/timewarp-muundo-dev-tools-tests/observed-package-reader.read.cs` passed 8/8.
- `dotnet run --file tests/timewarp-muundo-conformance-tests/solution-conformance.check.cs` passed 18/18 before splitting out the new case.
- `dotnet run --file tests/timewarp-muundo-tests/solution-reader.failures.cs` passed 3/3 on the fix pass, including relative project and import paths and a single XML position.
- `dotnet run --file tests/timewarp-muundo-conformance-tests/solution-conformance.failures.cs` passed 1/1 on the fix pass, including the reference to the unreadable target.
- `dotnet run --file tests/timewarp-muundo-tests/solution-reader.list-projects.cs` passed 4/4 on the fix pass.
- `ganda repo audit --fix` passed 48 checks with zero failures on the fix pass. Three warnings remain for build code style, CI coverage and the unmatched _Imports.cs path.

### Review disposition

- Disposition: clean after 2 rounds, effort 2, roster general.
- Final counts: 1 bug fixed (M1) and 3 nits fixed (M2, M3, M4). None open, none wontfix.
- Trail: `review/review-framework.md`, `review/round-1/merged.md`, `review/round-2/merged.md`.

## Review

- Round 1: Blocked — open M1, M2, M3, M4
- Round 2: Done
