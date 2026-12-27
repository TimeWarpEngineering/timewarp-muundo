# Review round 1 — general

Written by the host from review/round-1/verdict.json.

- Scope reviewed: 749d9da0b6369347eef8acbd19893e549f467a00..9532ea838977e20679efe81a4c4ecd81fba966af
- Round: 1
- Axis: general
- Reviewer: reviewer-claude (claude-opus-5-6)
- Answer: Done

## Findings


### M1 — Severity: nit — Status: wontfix

- Location: source/timewarp-muundo-roslyn/namespace-use-walker.cs:187

Violation, constructed. A name aliased to a tuple type passes the source filter. Trigger (constructed): `using Pair = (int X, int Y);` and then a field of type `Pair`. Roslyn gives the tuple type a source location while its namespace is `System`, so the default read adds an edge to `System`. A search of .cs files in the org worktrees found no tuple alias. Impact: a false framework edge in the default graph. Fix: test the underlying definition, for example skip the type when `type.IsTupleType` is true or check the locations of `TupleUnderlyingType`. Recurrence: a tuple alias in the `uses` fixture with an assertion that no `System` edge appears. Targeted command: `dotnet run probe.cs` in a scratch folder outside the repo, run to confirm the suspected location behavior; it printed `type=(int X, int Y) ns=System inSource=True`. Wontfix: constructed trigger, recorded once; does not block.

### M2 — Severity: nit — Status: wontfix

- Location: kanban/in-progress/036-correct-and-simplify-how-the-namespace-reader-records-uses/work.md:35

Opportunity. The recorded results do not cover the whole change. Trigger (produced): the diff changes the filter, evidence location and graph building for every read, but `### How to validate` lists only `namespace-reader.generator.cs` and `namespace-reader.source-package.cs`. It omits `namespace-reader.read.cs`, which holds the main edge, count and filter-off assertions, `namespace-reader.failures.cs`, and `solution-conformance.check.cs`, whose subject calls NamespaceReader with default options. Impact: the record alone does not show that ordinary reads still pass. Fix: run those three files and record the results. Recurrence: none needed beyond CI. Wontfix: the pull request workflow runs the full test suite (`workflow-command.cs:113`), so the gap does not need to hold the walk. The review did not run these tests.

## Reviewer notes

Reviewed the product diff against origin/master, the surrounding reader, walker and builder code, the conformance consumer, the tests, the readme, and the recorded results.

RR-roslyn-05: the limit is stated in the walker's Design region and the readme, which matches the card's decision not to widen the walk yet.

RR-roslyn-06: the filter moved from namespace names in the builder to each used type in the walker, before uses are grouped. A framework type in a shared namespace can no longer become the evidence or raise the count. The new fixture test asserts this with the filter on and off. One constructed gap remains for tuple aliases (M1).

RR-roslyn-09: evidence uses GetMappedLineSpan. The probe showed that mapped lines report the mapped file, and that lines after `#line default` plus `#line hidden` report the generated file. Relative mapped paths are kept as written, and absolute ones are made relative to the solution directory. The fixture covers only a relative mapped path; absolute paths use the same branch as ordinary files.

RR-roslyn-10: both options, IsGenerated, IsUnderProjectIntermediate, IsPackageOnly, IsGeneratorOutput and the related tests are deleted, and no reference remains outside kanban. The builder's duplicate Declared set was also removed, since the Projects keys hold the same names.

The removed tests covered only deleted options, so no check was weakened. SolutionConformance uses default options and still compiles against the reader according to the recorded build. The recorded test runs are narrower than the change (M2). Conclusion: approve with two recorded nits.
