# Review round 2 — merged

Written by the host from review/round-2/verdict.json.

- Scope reviewed: c3332c044e363cc986b8d06bbc389a4053777ac0..311d3c2326ea3a82e89e25e9c4898c06dd11d7f1
- Round: 2
- Axis: merged
- Reviewer: reviewer-claude (claude-opus-5-6)
- Answer: Done
- Sources: general

## Counts

| Severity | open | fixed | wontfix |
|----------|------|-------|---------|
| bug | 0 | 1 | 0 |
| suggestion | 0 | 1 | 0 |
| nit | 0 | 1 | 0 |

## Issues


### M1 — Severity: bug — Status: fixed

- Axis: general
- Location: source/timewarp-muundo-roslyn/namespace-reader.cs:221

Violation, fixed. A real MSBuild error raised by a target after evaluation went only to LoadMessages, while ProjectFailures showed unrelated compile errors. The reader now defers Failure messages for projects that have an output path. ProjectFailureLog.ToArray puts them ahead of the compile errors when the project has failures, and in LoadMessages only when it has none. Recurrence: the new target fixture raises an error before ResolveAssemblyReferences, and the test asserts that its text is the first diagnostic and is absent from LoadMessages.

### M2 — Severity: suggestion — Status: fixed

- Axis: general
- Location: kanban/in-progress/027-keep-the-real-load-error-and-keep-reading-the-other-projects/work.md:51

Opportunity, fixed. The recorded results named one test file and not the conformance tests that depend on the changed classification. How to validate now lists five Roslyn test files (1, 3, 4, 2 and 3 passed) and solution-conformance.check.cs (17 passed). The counts match the number of tests in each file.

### M3 — Severity: nit — Status: fixed

- Axis: general
- Location: readme.md:67

Opportunity (documentation drift), fixed. The readme did not mention the new public property LoadMessages. It now has one sentence after ProjectFailures, and the property summary in namespace-read-result.cs uses the same wording. Both match the behavior after the M1 fix.

## Reviewer summary

Round 2 review of task 027 at 311d3c2: M1, M2 and M3 from round 1 are fixed, there are no new findings, and the disposition is clean.

M1: when a project's build target fails after evaluation and the project then has compile errors, ProjectFailures now lists MSBuild's own message first and the compile errors after it. SolutionConformance passes that list through unchanged, so its failure text now shows the cause too. LoadMessages holds messages only for projects that compiled without errors, plus workspace warnings. A new fixture project with a failing target asserts this. M2: the results now record all five Roslyn test files and the conformance file, and the recorded counts match the tests in each file. M3: the readme and the API summary describe LoadMessages as it now behaves.

I read the fix and the recorded results. I ran no build, tests, audit or hooks, and did not repeat round 1's missing-package run. The pass counts are the implementer's record.

Remaining limit: Roslyn drops MSBuild's severity, so a real MSBuild error on a project that still compiles cleanly appears only in LoadMessages, and a harmless warning on a project with compile errors appears in ProjectFailures. The Design region covers this behavior. The build host exception and cancellation paths still have no test, as round 1 noted.

The goal restatement matches the task, so there is no misread to record. I added the round 2 result and disposition to work.md and changed no product files.
