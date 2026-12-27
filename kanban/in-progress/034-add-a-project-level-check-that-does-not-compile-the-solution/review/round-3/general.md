# Review round 3 — general

Written by the host from review/round-3/verdict.json.

- Scope reviewed: fcfd9649946ea16683b733c05059e54b60fe12c8..e39eda80318c7903349e43df649235a868918cda
- Round: 3
- Axis: general
- Reviewer: reviewer-claude (claude-opus-5-6)
- Answer: Done

## Findings


### M1 — Severity: suggestion — Status: fixed

- Location: source/timewarp-muundo-conformance/solution-conformance.cs:18

Opportunity. The Design region said the check always reads namespaces and did not explain ProjectOnly. Trigger (produced): any call with ProjectOnly = true. Impact: a later editor could try to infer the mode from the model. Fixed in 0a6a9c3 and kept through the merge in 324b32a: the region says ProjectOnly skips NamespaceReader and returns an empty namespace result, why the caller must opt in, and why unknown package kinds are still checked. The merge also carried over master's text on unclaimed names per kind and accepted unlisted paths. Recurrence: none enforceable.

### M2 — Severity: suggestion — Status: fixed

- Location: readme.md:138

Opportunity, documentation drift. The readme did not mention ConformanceCheckOptions.ProjectOnly and said Check always uses the Roslyn build host. Trigger (produced): a call with ProjectOnly = true. Impact: callers with project-only models could not find the option and were told they need the build host. Fixed in 0a6a9c3 and kept through the merge in 324b32a: the Conformance section shows how to pass ProjectOnly and says it cannot report compile failures, and line 62 limits the build host statement to the default check. Master's paragraphs on UnclaimedErrorKinds and AcceptedUnlistedPaths are intact beside it. Recurrence: none enforceable.

## Reviewer notes

Reviewed the delta since round 2 (6dcf527..e39eda8), which is the merge of origin/master (fcfd964) plus kitchen commits. Read the combined diff of the merge, the product diff against master, all of solution-conformance.cs, the options and result types, the Conformance section of the readme, the failed fixture and the merged tests. Against master, the only executable source change is the ProjectOnly branch that returns an empty NamespaceReadResult. Unclaimed kinds, accepted unlisted paths, unmatched paths and unknown package kinds are all judged after that branch from SolutionReader data, so they still work in a project-only check. The options comment still states the compile-failure limit the card requires. The parameter and return comments describe the combined defaults correctly. No removed option name or conflict marker is left outside the kanban folder. The merged test file has the same 17 tests as master. The FailedProject test changed its model to bind the bad assembly, because an unclaimed project now fails by default and would mask the compile failure. The record states that reason, and the test still asserts the failure message and now asserts that the project-only check has no errors, so no check was weakened. No dependency edges changed. The recorded build, test and audit results cover the merge. M1 and M2 stay fixed, and there are no new findings.
