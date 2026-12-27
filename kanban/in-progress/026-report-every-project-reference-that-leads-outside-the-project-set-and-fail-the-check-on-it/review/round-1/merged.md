# Review round 1 — merged

Written by the host from review/round-1/verdict.json.

- Scope reviewed: c187c5191d6fec113a241f4ec42d667f97a2c9b0..125d1377ea6d04edbad88acb4e92a741b801d59c
- Round: 1
- Axis: merged
- Reviewer: reviewer-claude (claude-opus-5-6)
- Answer: Blocked
- Sources: general

## Counts

| Severity | open | fixed | wontfix |
|----------|------|-------|---------|
| bug | 0 | 0 | 0 |
| suggestion | 4 | 0 | 0 |
| nit | 0 | 0 | 1 |

## Issues


### M1 — Severity: suggestion — Status: open

- Axis: general
- Location: readme.md:58

Opportunity: documentation drift left by this change. readme.md:58 still says NamespaceReader.Read "opens the same projects, so the two graphs agree on which projects exist". The Design region at source/timewarp-muundo/project-set.cs:5-6 makes the same claim. Trigger (produced): NamespaceReader.Read on source/timewarp-muundo-conformance/timewarp-muundo-conformance.csproj, whose references start with $(SourceDirectory). MSBuild loads projects outside the set and the reader walks them. Impact: both sentences contradict the new text at readme.md:40, the new Design region in namespace-reader.cs, and ProjectsOutsideSet. RR-roslyn-03 named the project-set.cs rule as one the reader breaks. Fix: in both places, say that both readers start from the same ProjectSet, and that NamespaceReader can also walk projects MSBuild loads, which it lists on ProjectsOutsideSet. Recurrence: none proposed; this is prose.

### M2 — Severity: suggestion — Status: open

- Axis: general
- Location: source/timewarp-muundo-conformance/conformance-check-result.cs:6

Opportunity: the Design region that states which facts always fail a check is out of date. It lists a missing project, a project that did not compile, and an unresolved project include. The HasErrors text in the same file gives the same list. Trigger (produced): any result with an entry in UnresolvedProjectEdges now sets HasErrors, and neither text says so. Impact: this region is the intent source for the rule that absent edges must not look allowed, and it omits the failure this task adds. Fix: add a project reference whose target is missing or outside the project set to the Design region and to the HasErrors text. Recurrence: none proposed; this is prose.

### M3 — Severity: suggestion — Status: open

- Axis: general
- Location: source/timewarp-muundo/solution-reader.cs:174

Opportunity: the second half of the target check has no test. For an include with no property, the reader compares the full path with the listed project's path, so a reference to a different project with the same file name is reported. Trigger: a solution lists lib/lib.csproj and app references ../other/lib.csproj. Every case in the outside fixture is decided by the name lookup or by the property exemption: outside.slnx and the app.csproj read have no lib in the set, missing.slnx has no gone, and listed.slnx uses a property include. Impact: removing the path comparison would leave the new tests passing, although it is the part that decides by the target and not by the name. Fix: add a fixture project with a literal reference to an unlisted project that shares a listed project's file name, and assert that the edge is on UnresolvedProjectEdges and fails the check. Recurrence: that test.

### M4 — Severity: suggestion — Status: open

- Axis: general

Opportunity: the recorded test run does not cover the whole change. In the task's work.md, Results and How to validate record a build, an audit, and only tests/timewarp-muundo-conformance-tests/solution-conformance.check.cs. The change also edits SolutionReader.Read and NamespaceReader.Read. Their own tests are in tests/timewarp-muundo-tests and tests/timewarp-muundo-roslyn-tests, and the Pele tests and the DevTools reader also call SolutionReader. Trigger (produced): a reader of the record cannot tell whether those suites passed after the change. Impact: a regression in the shared readers would not show in this record. Fix: run ./bin/dev test, or at least the core and Roslyn test files, and record the command and counts in work.md. The reviewer did not run them. Recurrence: none proposed.

### M5 — Severity: nit — Status: wontfix

- Axis: general
- Location: source/timewarp-muundo/solution-reader.cs:175

Violation, constructed. When a property remains in the directory part of an include, the reader accepts the edge on the project file name alone. Trigger (constructed): $(OtherRoot)lib/lib.csproj leads to an unlisted lib while the set also lists a different lib. I know of no org repo with this setup. Impact: the edge is judged against the listed lib and is not reported. NamespaceReader would list the real target on ProjectsOutsideSet, but SolutionConformance does not read that list. Fix, if it ever occurs: have conformance also report namespaces.ProjectsOutsideSet. Rationale for wontfix: constructed trigger, recorded once. The card decided that the core reader does not resolve MSBuild properties, and readme.md:40 and the SolutionReader Design region state this limit.

## Reviewer summary

I reviewed task 026 at 125d137 against the task card, the implementer's goal restatement and the task 020 findings. The code does what was asked. SolutionReader puts each project edge with a missing or out-of-set target on UnresolvedProjectEdges, with its file and line. Conformance fails on those edges and no longer guesses an assembly name from the file name. NamespaceReader lists the extra projects it walked. All four required cases have a test. The restatement matches the card, so there is no misread to record.

I found no bug in the behaviour. Four suggestions are open:
- M1: one readme sentence and one Design region still say both readers always agree on the projects.
- M2: the ConformanceCheckResult Design region and HasErrors text leave out the new failure.
- M3: no test covers the comparison of a literal path with the listed path.
- M4: the recorded test run covers only the conformance file, although both shared readers changed.

M5 is a constructed case and a documented limit, recorded once as wontfix.

I ran no build, test suite or audit. I ran one read-only script over timewarp-architecture, the one org repo outside this one where I found a SolutionConformance.Check call. It covered references written directly in the project files of its 55 listed projects, not those in props files. None would newly fail the check.

## Reviewer detail

fix pass needed for open findings M1, M2, M3, M4
