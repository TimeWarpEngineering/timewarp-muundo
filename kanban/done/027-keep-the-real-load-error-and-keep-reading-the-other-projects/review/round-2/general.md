# Review round 2 — general

Written by the host from review/round-2/verdict.json.

- Scope reviewed: c3332c044e363cc986b8d06bbc389a4053777ac0..311d3c2326ea3a82e89e25e9c4898c06dd11d7f1
- Round: 2
- Axis: general
- Reviewer: reviewer-claude (claude-opus-5-6)
- Answer: Done

## Findings


### M1 — Severity: bug — Status: fixed

- Location: source/timewarp-muundo-roslyn/namespace-reader.cs:221

Violation, fixed. A real MSBuild error raised by a target after evaluation went only to LoadMessages, while ProjectFailures showed unrelated compile errors. The reader now defers Failure messages for projects that have an output path. ProjectFailureLog.ToArray puts them ahead of the compile errors when the project has failures, and in LoadMessages only when it has none. Recurrence: the new target fixture raises an error before ResolveAssemblyReferences, and the test asserts that its text is the first diagnostic and is absent from LoadMessages.

### M2 — Severity: suggestion — Status: fixed

- Location: kanban/in-progress/027-keep-the-real-load-error-and-keep-reading-the-other-projects/work.md:51

Opportunity, fixed. The recorded results named one test file and not the conformance tests that depend on the changed classification. How to validate now lists five Roslyn test files (1, 3, 4, 2 and 3 passed) and solution-conformance.check.cs (17 passed). The counts match the number of tests in each file.

### M3 — Severity: nit — Status: fixed

- Location: readme.md:67

Opportunity (documentation drift), fixed. The readme did not mention the new public property LoadMessages. It now has one sentence after ProjectFailures, and the property summary in namespace-read-result.cs uses the same wording. Both match the behavior after the M1 fix.

## Reviewer notes

Reviewed the fix delta 110be65..311d3c2, with the whole task diff for context, against round 1's findings, the task card and the goal restatement.

Classification: deferred messages and compile failures use the same relative project path as their key, so they join correctly. Deferred messages are resolved after every project has been compiled, and LoadMessages is filled before the result copies it. Each message goes to one list or the other and none is dropped. An exception thrown while opening a project also counts as a failure, so its deferred messages stay with it.

Consumers: ProjectReadFailure keeps its public constructor and ordinal order. The new internal constructor puts load messages first. SolutionConformance prints diagnostics in the order given, so the cause comes before the compile errors.

Tests: the new fixture covers the failing target, and the earlier assertions are unchanged. The fixtures have no restore output on disk, so the recorded local pass did not depend on a restored fixture.

One limit is not a finding: Roslyn's text carries no severity, so a warning on a project that also has compile errors is listed with its failure. The Design region gives the reason.

Conclusion: M1, M2 and M3 are fixed, with no new findings.
