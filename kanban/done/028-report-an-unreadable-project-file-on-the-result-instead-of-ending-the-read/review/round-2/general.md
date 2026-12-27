# Review round 2 — general

Written by the host from review/round-2/verdict.json.

- Scope reviewed: 97556bfac6977699e0561822d52f0b5e7a3571e5..fc8da29dfd1f84f784d4356fd6a91f4de174580a
- Round: 2
- Axis: general
- Reviewer: reviewer-claude (claude-opus-5-6)
- Answer: Done

## Findings


### M1 — Severity: bug — Status: fixed

- Location: source/timewarp-muundo-conformance/conformance-check-result.cs:213

Violation. Conformance gave a false cause for an edge to an unreadable project: it said the target was missing or outside the project set. Fixed in 8806059: the message, the Design region (line 8) and the XML docs (lines 101 and 137) now say 'missing, unreadable, or outside the project set'. The conformance failure test now reads a healthy app.csproj that references a malformed broken.csproj and asserts the full edge line.

### M2 — Severity: nit — Status: fixed

- Location: source/timewarp-muundo/slnx-document.cs:25

Violation. The malformed .slnx message repeated its line and position. Fixed in 8806059: the outer message is "'<path>' is not valid XML.", XmlException appends the position once, and the parser detail stays on the inner exception. MalformedSolution_Should_ThrowWithItsPath asserts that the position text appears once and that the line and position match the inner exception.

### M3 — Severity: nit — Status: fixed

- Location: source/timewarp-muundo/project-file-reader.cs:34

Opportunity. Project diagnostics started with an absolute file URI. Fixed in 8806059: ProjectFileReader returns the failing file's local path with the message, and SolutionReader formats it relative to the project set root. The tests assert that the diagnostics start with 'broken.csproj:' and 'broken.props:'.

### M4 — Severity: nit — Status: fixed

- Location: source/timewarp-muundo-dev-tools/observed-package-reader.cs:13

Opportunity. Design regions and exception docs did not describe the new behavior. Fixed in 8806059: the Design regions of observed-package-reader.cs, solution-reader.cs and project-set-reader.cs each describe unreadable projects, and SolutionConformance.Check and NamespaceReader.Read(string) document the XmlException.

## Reviewer notes

Reviewed the fix delta 28e7731..8806059 against M1 to M4, the task, the restatement and the updated Results, plus the code it reaches: both callers of ProjectFileReader.Read, the DevTools catch and warning text, the conformance failure message, the readme wording and the DevTools tests. The commit after 8806059 changes only the kitchen.

Correctness: the diagnostic now carries an optional file and a message. XML failures get a path relative to the set root, with the project path as the fallback when SourceUri is not a file URI. IO and access failures keep the exception text without a prefix. ProjectSetReader still discards the diagnostic on purpose, and its Design region now says why. No old 'missing or outside' wording remains in source, tests or the readme.

Tests: the changed assertions are stricter than before (ShouldStartWith in place of ShouldContain, a single position, the full edge line). No check was silenced or weakened. DevTools tests assert only the message prefix and the broken project's file name, so the new wording does not break them.

Conclusion: M1, M2, M3 and M4 are fixed, and there are no new findings.
