# Review round 1 — general

Written by the host from review/round-1/verdict.json.

- Scope reviewed: c187c5191d6fec113a241f4ec42d667f97a2c9b0..125d1377ea6d04edbad88acb4e92a741b801d59c
- Round: 1
- Axis: general
- Reviewer: reviewer-claude (claude-opus-5-6)
- Answer: Blocked

## Findings


### M1 — Severity: suggestion — Status: open

- Location: readme.md:58

Opportunity: documentation drift left by this change. readme.md:58 still says NamespaceReader.Read "opens the same projects, so the two graphs agree on which projects exist". The Design region at source/timewarp-muundo/project-set.cs:5-6 makes the same claim. Trigger (produced): NamespaceReader.Read on source/timewarp-muundo-conformance/timewarp-muundo-conformance.csproj, whose references start with $(SourceDirectory). MSBuild loads projects outside the set and the reader walks them. Impact: both sentences contradict the new text at readme.md:40, the new Design region in namespace-reader.cs, and ProjectsOutsideSet. RR-roslyn-03 named the project-set.cs rule as one the reader breaks. Fix: in both places, say that both readers start from the same ProjectSet, and that NamespaceReader can also walk projects MSBuild loads, which it lists on ProjectsOutsideSet. Recurrence: none proposed; this is prose.

### M2 — Severity: suggestion — Status: open

- Location: source/timewarp-muundo-conformance/conformance-check-result.cs:6

Opportunity: the Design region that states which facts always fail a check is out of date. It lists a missing project, a project that did not compile, and an unresolved project include. The HasErrors text in the same file gives the same list. Trigger (produced): any result with an entry in UnresolvedProjectEdges now sets HasErrors, and neither text says so. Impact: this region is the intent source for the rule that absent edges must not look allowed, and it omits the failure this task adds. Fix: add a project reference whose target is missing or outside the project set to the Design region and to the HasErrors text. Recurrence: none proposed; this is prose.

### M3 — Severity: suggestion — Status: open

- Location: source/timewarp-muundo/solution-reader.cs:174

Opportunity: the second half of the target check has no test. For an include with no property, the reader compares the full path with the listed project's path, so a reference to a different project with the same file name is reported. Trigger: a solution lists lib/lib.csproj and app references ../other/lib.csproj. Every case in the outside fixture is decided by the name lookup or by the property exemption: outside.slnx and the app.csproj read have no lib in the set, missing.slnx has no gone, and listed.slnx uses a property include. Impact: removing the path comparison would leave the new tests passing, although it is the part that decides by the target and not by the name. Fix: add a fixture project with a literal reference to an unlisted project that shares a listed project's file name, and assert that the edge is on UnresolvedProjectEdges and fails the check. Recurrence: that test.

### M4 — Severity: suggestion — Status: open


Opportunity: the recorded test run does not cover the whole change. In the task's work.md, Results and How to validate record a build, an audit, and only tests/timewarp-muundo-conformance-tests/solution-conformance.check.cs. The change also edits SolutionReader.Read and NamespaceReader.Read. Their own tests are in tests/timewarp-muundo-tests and tests/timewarp-muundo-roslyn-tests, and the Pele tests and the DevTools reader also call SolutionReader. Trigger (produced): a reader of the record cannot tell whether those suites passed after the change. Impact: a regression in the shared readers would not show in this record. Fix: run ./bin/dev test, or at least the core and Roslyn test files, and record the command and counts in work.md. The reviewer did not run them. Recurrence: none proposed.

### M5 — Severity: nit — Status: wontfix

- Location: source/timewarp-muundo/solution-reader.cs:175

Violation, constructed. When a property remains in the directory part of an include, the reader accepts the edge on the project file name alone. Trigger (constructed): $(OtherRoot)lib/lib.csproj leads to an unlisted lib while the set also lists a different lib. I know of no org repo with this setup. Impact: the edge is judged against the listed lib and is not reported. NamespaceReader would list the real target on ProjectsOutsideSet, but SolutionConformance does not read that list. Fix, if it ever occurs: have conformance also report namespaces.ProjectsOutsideSet. Rationale for wontfix: constructed trigger, recorded once. The card decided that the core reader does not resolve MSBuild properties, and readme.md:40 and the SolutionReader Design region state this limit.

## Reviewer notes

Reviewed the full product diff, the readers and conformance code around it, the existing tests, the task card, the goal restatement, and the RR-core-01, RR-roslyn-03 and RR-core-10 text in task 020.

Correctness: every project in the set gets an entry in the assembly-name map, and edges without a readable target are skipped before lookup, so the new direct dictionary lookups in AddProjectEdges have a key for each remaining edge. When one target is declared twice, the graph keeps the earliest evidence and each unresolved declaration is still listed, so the check still fails. Includes are trimmed and normalised before the path comparison. A property include that names a listed project is not reported, as the card requires.

Consumers: a targeted read-only Python script compared the direct ProjectReference items of the 55 projects in timewarp-architecture.slnx with that solution's list. The reason was a suspected false failure in the one org repo outside this one where a SolutionConformance.Check call was found. It reported no reference that would newly fail. It did not read props or targets files. A search of the org master checkouts found no ProjectReference in a project, props or targets file with a semicolon list or wildcard on the same line.

Tests and record: the four required cases are present and assert the file and line. The literal path comparison is untested (M3), and the recorded run leaves out the core and Roslyn suites (M4).

Documentation: the three RR-core-10 places and the project-set-reader Design region are corrected. Two other claims are now stale (M1), and the ConformanceCheckResult text is incomplete (M2). The new public properties have no XML summary, which matches the tw-csharp rule against such comments, so that is not a finding.

Conclusion: the behaviour is sound, with four open suggestions and one constructed nit recorded as wontfix.
