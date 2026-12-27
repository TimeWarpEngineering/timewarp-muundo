# Review round 1 — merged

Written by the host from review/round-1/verdict.json.

- Scope reviewed: 749d9da0b6369347eef8acbd19893e549f467a00..9532ea838977e20679efe81a4c4ecd81fba966af
- Round: 1
- Axis: merged
- Reviewer: reviewer-claude (claude-opus-5-6)
- Answer: Done
- Sources: general

## Counts

| Severity | open | fixed | wontfix |
|----------|------|-------|---------|
| bug | 0 | 0 | 0 |
| suggestion | 0 | 0 | 0 |
| nit | 0 | 0 | 2 |

## Issues


### M1 — Severity: nit — Status: wontfix

- Axis: general
- Location: source/timewarp-muundo-roslyn/namespace-use-walker.cs:187

Violation, constructed. A name aliased to a tuple type passes the source filter. Trigger (constructed): `using Pair = (int X, int Y);` and then a field of type `Pair`. Roslyn gives the tuple type a source location while its namespace is `System`, so the default read adds an edge to `System`. A search of .cs files in the org worktrees found no tuple alias. Impact: a false framework edge in the default graph. Fix: test the underlying definition, for example skip the type when `type.IsTupleType` is true or check the locations of `TupleUnderlyingType`. Recurrence: a tuple alias in the `uses` fixture with an assertion that no `System` edge appears. Targeted command: `dotnet run probe.cs` in a scratch folder outside the repo, run to confirm the suspected location behavior; it printed `type=(int X, int Y) ns=System inSource=True`. Wontfix: constructed trigger, recorded once; does not block.

### M2 — Severity: nit — Status: wontfix

- Axis: general
- Location: kanban/in-progress/036-correct-and-simplify-how-the-namespace-reader-records-uses/work.md:35

Opportunity. The recorded results do not cover the whole change. Trigger (produced): the diff changes the filter, evidence location and graph building for every read, but `### How to validate` lists only `namespace-reader.generator.cs` and `namespace-reader.source-package.cs`. It omits `namespace-reader.read.cs`, which holds the main edge, count and filter-off assertions, `namespace-reader.failures.cs`, and `solution-conformance.check.cs`, whose subject calls NamespaceReader with default options. Impact: the record alone does not show that ordinary reads still pass. Fix: run those three files and record the results. Recurrence: none needed beyond CI. Wontfix: the pull request workflow runs the full test suite (`workflow-command.cs:113`), so the gap does not need to hold the walk. The review did not run these tests.

## Reviewer summary

The change does what all four findings on the card ask, and no finding is open. The namespace filter now checks each used type for a source location. Evidence uses the mapped file and line when a mapping exists. Both exclusion options, their helpers and their tests are gone, with no references left outside kanban. The limit on extension calls and `using static` members is stated in the walker's Design region and the readme. The goal restatement matches the card, so I recorded no misread.

I recorded two nits as wontfix. M1: a name aliased to a tuple type passes the new filter and adds an edge to `System`; a search of the org worktrees found no such alias. M2: the recorded results leave out the main reader tests, the failure tests and the conformance tests. Pull request CI runs the full suite, so check that it is green before merging.

I did not run the build, the test suite or the audit. I ran one scratch Roslyn probe outside the repo to check tuple alias locations and `#line` mapping. The mapping behaved as intended for `#line N` and for `#line default` followed by `#line hidden`, the pairing I expect in Razor output; I did not check real Razor output.

I added the review disposition to `work.md` and wrote `review/disposition.md`. Both are unstaged for the host.
