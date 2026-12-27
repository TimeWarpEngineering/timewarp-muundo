# Review round 2 — merged

Written by the host from review/round-2/verdict.json.

- Scope reviewed: 97556bfac6977699e0561822d52f0b5e7a3571e5..fc8da29dfd1f84f784d4356fd6a91f4de174580a
- Round: 2
- Axis: merged
- Reviewer: reviewer-claude (claude-opus-5-6)
- Answer: Done
- Sources: general

## Counts

| Severity | open | fixed | wontfix |
|----------|------|-------|---------|
| bug | 0 | 1 | 0 |
| suggestion | 0 | 0 | 0 |
| nit | 0 | 3 | 0 |

## Issues


### M1 — Severity: bug — Status: fixed

- Axis: general
- Location: source/timewarp-muundo-conformance/conformance-check-result.cs:213

Violation. Conformance gave a false cause for an edge to an unreadable project: it said the target was missing or outside the project set. Fixed in 8806059: the message, the Design region (line 8) and the XML docs (lines 101 and 137) now say 'missing, unreadable, or outside the project set'. The conformance failure test now reads a healthy app.csproj that references a malformed broken.csproj and asserts the full edge line.

### M2 — Severity: nit — Status: fixed

- Axis: general
- Location: source/timewarp-muundo/slnx-document.cs:25

Violation. The malformed .slnx message repeated its line and position. Fixed in 8806059: the outer message is "'<path>' is not valid XML.", XmlException appends the position once, and the parser detail stays on the inner exception. MalformedSolution_Should_ThrowWithItsPath asserts that the position text appears once and that the line and position match the inner exception.

### M3 — Severity: nit — Status: fixed

- Axis: general
- Location: source/timewarp-muundo/project-file-reader.cs:34

Opportunity. Project diagnostics started with an absolute file URI. Fixed in 8806059: ProjectFileReader returns the failing file's local path with the message, and SolutionReader formats it relative to the project set root. The tests assert that the diagnostics start with 'broken.csproj:' and 'broken.props:'.

### M4 — Severity: nit — Status: fixed

- Axis: general
- Location: source/timewarp-muundo-dev-tools/observed-package-reader.cs:13

Opportunity. Design regions and exception docs did not describe the new behavior. Fixed in 8806059: the Design regions of observed-package-reader.cs, solution-reader.cs and project-set-reader.cs each describe unreadable projects, and SolutionConformance.Check and NamespaceReader.Read(string) document the XmlException.

## Reviewer summary

Round 2 review of fc8da29dfd1f84f784d4356fd6a91f4de174580a, covering the fix commit 8806059. All four round 1 findings (one bug, three nits) are fixed, and the fix delta adds no new ones. The disposition is clean.

- M1: conformance now says the target is "missing, unreadable, or outside the project set" in the message, the Design region and both XML docs. A new test covers a healthy project that references a broken one.
- M2: the malformed .slnx message shows its path and one line and position. The parser's own explanation is now only on the inner exception, so DevTools shows where the XML breaks but not why.
- M3: project diagnostics start with a path relative to the project set root, and a broken import is still named.
- M4: the three Design regions and the two missing exception docs are in place.

The implementer restatement matches the task, so there is no misread to record.

Gates: I ran no build, test, audit or hooks, and no targeted command this round. The recorded Results show the build, the core and conformance failure tests, the list-projects suite and the audit passing on the fix pass. The solution-reader.read, solution-conformance.check and DevTools suites are not recorded as re-run on the fix pass. I read the DevTools assertions against the new messages and they still hold. CI still has to run the full suite.

The branch is 12 commits behind master. A trial merge with `git merge-tree` against local master reported no conflicts.

I added the review disposition to `## Results` in work.md and left it unstaged for the host.
