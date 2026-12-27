# Review round 2 — merged

Written by the host from review/round-2/verdict.json.

- Scope reviewed: 125d1377ea6d04edbad88acb4e92a741b801d59c..e4b5c1d42a7231ea6910833d76b53ad3922cfa9b
- Round: 2
- Axis: merged
- Reviewer: reviewer-claude (claude-opus-5-6)
- Answer: Done
- Sources: general

## Counts

| Severity | open | fixed | wontfix |
|----------|------|-------|---------|
| bug | 0 | 0 | 0 |
| suggestion | 0 | 4 | 0 |
| nit | 0 | 0 | 1 |

## Issues


### M1 — Severity: suggestion — Status: fixed

- Axis: general
- Location: readme.md:58

Opportunity: documentation drift. The readme and the Design region in source/timewarp-muundo/project-set.cs said both readers always agree on which projects exist. Fixed in c97a4fc: both now say the readers start from the same ProjectSet, and that NamespaceReader lists the extra projects it walks through MSBuild in ProjectsOutsideSet.

### M2 — Severity: suggestion — Status: fixed

- Axis: general
- Location: source/timewarp-muundo-conformance/conformance-check-result.cs:6

Opportunity: the Design region and the HasErrors text left out the failure this task adds. Fixed in c97a4fc: both now name a project reference whose target is missing or outside the project set. UnresolvedProjectEdges also has a summary. The text matches BuildFailureMessage.

### M3 — Severity: suggestion — Status: fixed

- Axis: general
- Location: tests/timewarp-muundo-conformance-tests/solution-conformance.check.cs:330

Opportunity: no test covered the comparison of a literal path with the listed path. Fixed in c97a4fc: literal.slnx lists lib/lib.csproj while literal.csproj references ../other/lib.csproj. LiteralReference_Should_FailWhenOnlyTheFileNameMatchesAListedProject asserts the single unresolved edge, its file and line, and the failure. By reading the code, removing the path comparison would leave UnresolvedProjectEdges empty and fail this test.

### M4 — Severity: suggestion — Status: fixed

- Axis: general

Opportunity: the recorded test run covered only the conformance file. Fixed: How to validate in work.md now lists a command and a pass count for all 11 test files, including the core, Roslyn, Pele and DevTools suites. The counts agree with the tests declared in those files.

### M5 — Severity: nit — Status: wontfix

- Axis: general
- Location: source/timewarp-muundo/solution-reader.cs:175

Violation, constructed. When a property remains in the directory part of an include, the reader accepts the edge on the project file name alone. Trigger (constructed): $(OtherRoot)lib/lib.csproj leads to an unlisted lib while the set lists a different lib. I know of no org repo with this setup. Impact: the edge is judged against the listed lib and is not reported. Fix, if it ever occurs: have conformance also report namespaces.ProjectsOutsideSet. Rationale for wontfix: constructed trigger, recorded once. The card decided that the core reader does not resolve MSBuild properties, and the readme and the SolutionReader Design region state the limit.

## Reviewer summary

Round 2 reviewed the fix commit c97a4fc and the updated work.md record at e4b5c1d. All four open findings from round 1 are fixed, and I found no new ones.

- M1: the readme and the ProjectSet Design region now say both readers start from the same set, and that NamespaceReader lists any extra projects it walks.
- M2: the ConformanceCheckResult Design region and the HasErrors text now name the new failure.
- M3: a new fixture and test cover a literal reference to an unlisted project that shares a listed project's file name.
- M4: work.md now records a run of all 11 test files. The recorded counts match the tests declared in the seven files I could compare by their Proves attributes and in the other files by their test methods.

M5 stays wontfix as a constructed case, so the disposition is accepted-exceptions. The goal restatement matches the card, so there is no misread to record.

I ran no build, tests or audit; I relied on the recorded results. I added a Review disposition section to Results in work.md and left it unstaged for the host. The branch was 5 commits behind master at the last local fetch, so CI on the pull request is the check for the merged state.
