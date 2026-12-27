# Review round 1 — general

Written by the host from review/round-1/verdict.json.

- Scope reviewed: 7965e8adad43638c34aba7b624cb374dcb33b088..8e09da7ebb751ca12470816e617a0cbc4d88b133
- Round: 1
- Axis: general
- Reviewer: reviewer-claude (claude-opus-5-6)
- Answer: Done

## Findings


### M1 — Severity: nit — Status: wontfix

- Location: source/timewarp-muundo/project-file-reader.cs:64

Violation, constructed. A conditional Remove can be applied as if it were unconditional, because the check only looks for a Condition attribute on the element and its ancestors in the same file. Trigger (constructed): an unconditional Remove inside a file reached through an Import that has a Condition (or sits in a conditional ImportGroup), or a Remove under Choose/Otherwise, which carries no Condition attribute. A search of project, props and targets files in the org's master checkouts found conditional imports, but none that lead to a file with a literal Remove, and the only Otherwise is a test fixture that holds just properties. Impact: a reference that may be present is dropped from the graph. Fix: pass a conditional flag down through ReadFile when the Import element or an ancestor has a Condition, and treat Otherwise as conditional. Recurrence: add both cases to UnconditionalLiteralRemoves_Should_CancelOnlyEarlierMatches. Wontfix rationale: constructed trigger, recorded once; does not block.

### M2 — Severity: nit — Status: wontfix

- Location: source/timewarp-muundo/solution-reader.cs:118

Violation, constructed. The public SolutionReader.Resolve has its own Path.GetFullPath call and passes the untrimmed directory to ProjectSetReader.FindSolution, so a trailing slash still defeats the preferred-solution rule there. Trigger (constructed): Resolve on a directory path ending in a slash that holds several .slnx files, one named after the directory. No call to Resolve outside this repository's tests was found in the org's master checkouts. Impact: it throws 'contains more than one .slnx file' where ListProjects now succeeds. Fix: trim inside FindSolution, which covers both callers, or trim in Resolve as well. Recurrence: a trailing-separator assertion on Resolve beside the new ListProjects one. Wontfix rationale: constructed trigger, and the card limits the fix to ProjectSetReader.Read; recorded once, does not block.

## Reviewer notes

Reviewed the source and test diff against the card and the implementer restatement, along with the callers in SolutionReader and ProjectSetReader and the Remove, Import and Otherwise usage in the org's master checkouts.

Evaluation order is now explicit: props, project, targets, with each import expanded in place and read once. Literal removes match package names without regard to case, and project paths after slash normalization. Removes that hold wildcards, lists, properties or item expressions are ignored, which matches the 'literal' limit in the card. The conditional and item-expression removes in timewarp-ganda editions/Directory.Build.targets stay ignored. The literal removes found in timewarp-amuru, timewarp-mediator and timewarp-build-tasks have the shape the reader now handles.

Edge evidence is still chosen by file and line, so the new order does not change it. The order of reached and missing projects can change when props declare project references; I found no consumer that depends on it. Trimming the separator keeps a root path intact.

The new test covers duplicates, imports, re-adding, conditions on the item and on its parent, and removal by targets. The trailing-slash assertion covers ListProjects. No check was weakened or silenced, and the Design region describes the new order.

The recorded validation covers the changed behavior but lists only one test file; the remaining test files are left to CI. Two constructed nits are recorded as wontfix. Conclusion: accepted-exceptions, 0 open.
