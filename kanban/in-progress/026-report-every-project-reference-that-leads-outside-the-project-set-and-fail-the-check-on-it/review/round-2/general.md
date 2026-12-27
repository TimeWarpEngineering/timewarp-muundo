# Review round 2 — general

Written by the host from review/round-2/verdict.json.

- Scope reviewed: 125d1377ea6d04edbad88acb4e92a741b801d59c..e4b5c1d42a7231ea6910833d76b53ad3922cfa9b
- Round: 2
- Axis: general
- Reviewer: reviewer-claude (claude-opus-5-6)
- Answer: Done

## Findings


### M1 — Severity: suggestion — Status: fixed

- Location: readme.md:58

Opportunity: documentation drift. The readme and the Design region in source/timewarp-muundo/project-set.cs said both readers always agree on which projects exist. Fixed in c97a4fc: both now say the readers start from the same ProjectSet, and that NamespaceReader lists the extra projects it walks through MSBuild in ProjectsOutsideSet.

### M2 — Severity: suggestion — Status: fixed

- Location: source/timewarp-muundo-conformance/conformance-check-result.cs:6

Opportunity: the Design region and the HasErrors text left out the failure this task adds. Fixed in c97a4fc: both now name a project reference whose target is missing or outside the project set. UnresolvedProjectEdges also has a summary. The text matches BuildFailureMessage.

### M3 — Severity: suggestion — Status: fixed

- Location: tests/timewarp-muundo-conformance-tests/solution-conformance.check.cs:330

Opportunity: no test covered the comparison of a literal path with the listed path. Fixed in c97a4fc: literal.slnx lists lib/lib.csproj while literal.csproj references ../other/lib.csproj. LiteralReference_Should_FailWhenOnlyTheFileNameMatchesAListedProject asserts the single unresolved edge, its file and line, and the failure. By reading the code, removing the path comparison would leave UnresolvedProjectEdges empty and fail this test.

### M4 — Severity: suggestion — Status: fixed


Opportunity: the recorded test run covered only the conformance file. Fixed: How to validate in work.md now lists a command and a pass count for all 11 test files, including the core, Roslyn, Pele and DevTools suites. The counts agree with the tests declared in those files.

### M5 — Severity: nit — Status: wontfix

- Location: source/timewarp-muundo/solution-reader.cs:175

Violation, constructed. When a property remains in the directory part of an include, the reader accepts the edge on the project file name alone. Trigger (constructed): $(OtherRoot)lib/lib.csproj leads to an unlisted lib while the set lists a different lib. I know of no org repo with this setup. Impact: the edge is judged against the listed lib and is not reported. Fix, if it ever occurs: have conformance also report namespaces.ProjectsOutsideSet. Rationale for wontfix: constructed trigger, recorded once. The card decided that the core reader does not resolve MSBuild properties, and the readme and the SolutionReader Design region state the limit.

## Reviewer notes

I reviewed the change since round 1: the readme sentence, two Design regions, the HasErrors and UnresolvedProjectEdges text, the new literal fixture and its test, and the updated Results record. I read the new wording against SolutionReader.ReadProject, the start of NamespaceReader and BuildFailureMessage, and it matches the code. The new test exercises the path comparison, because lib is in the project set and the include has no property, so only that comparison can report the edge. The recorded runs cover every test file, and their counts agree with the source. M1 to M4 are fixed, M5 stays wontfix, and there are no new findings. I ran no build, tests or audit.
