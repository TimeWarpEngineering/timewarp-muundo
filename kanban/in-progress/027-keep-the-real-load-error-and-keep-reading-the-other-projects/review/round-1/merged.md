# Review round 1 — merged

Written by the host from review/round-1/verdict.json.

- Scope reviewed: f8cb892ff126a6c6590ee81560ca81c685e6364c..c3332c044e363cc986b8d06bbc389a4053777ac0
- Round: 1
- Axis: merged
- Reviewer: reviewer-claude (claude-opus-5-6)
- Answer: Blocked
- Sources: general

## Counts

| Severity | open | fixed | wontfix |
|----------|------|-------|---------|
| bug | 1 | 0 | 0 |
| suggestion | 1 | 0 | 0 |
| nit | 1 | 0 | 0 |

## Issues


### M1 — Severity: bug — Status: open

- Axis: general
- Location: source/timewarp-muundo-roslyn/namespace-reader.cs:212

Violation. A real MSBuild error is still separated from the failure it causes, and an unrelated error is reported in its place. AddWorkspaceFailures treats every Failure on a project with an OutputFilePath as non-fatal. TargetPath comes from evaluation, so it is set even when a design-time target then fails.

Trigger (produced): a restored package that is missing from the package folder. Checked with a probe runfile calling NamespaceReader.Read on temporary projects outside the repo, run only to check this suspected bug. The missing package was simulated by editing the version in project.assets.json. ProjectFailures held only `missingpkg/c.cs(1,67): error CS0246: The type or namespace name 'Shouldly' could not be found`. The cause, `Package Shouldly, version 4.3.99 was not found. It might have been deleted since NuGet restore`, was only in LoadMessages. A project whose target raises <Error> before ResolveAssemblyReferences behaved the same: ProjectFailures held CS0518 and CS1729, and the real error was in LoadMessages.

Impact: this is the RR-roslyn-02 defect (keep the real load error) for errors raised after evaluation. The LoadMessages summary calls these errors non-fatal. SolutionConformance.Check passes on only namespaces.ProjectFailures (solution-conformance.cs:119), so its users never see the cause.

Fix: when a project has Failure messages and also has compile errors, add those messages to that project's ProjectFailures diagnostics, ahead of the compile errors. Keep them in LoadMessages only when the project compiles without errors. Severity is lost in Roslyn's text, so describe LoadMessages as messages for projects that still compiled, not as proven non-fatal. Update the Design region to match.

Recurrence: add a fixture project with a target that raises <Error> before ResolveAssemblyReferences, and assert that its ProjectFailures diagnostics contain that error text. Keep the existing assertion that the healthy project's warning stays out of ProjectFailures.

### M2 — Severity: suggestion — Status: open

- Axis: general
- Location: kanban/in-progress/027-keep-the-real-load-error-and-keep-reading-the-other-projects/work.md:30

Opportunity. The recorded results do not cover the consumer of the changed classification. Results name one test run, namespace-reader.failures.cs (1/1).

Trigger (produced): this change decides which workspace diagnostics become ProjectFailures, and tests/timewarp-muundo-conformance-tests/solution-conformance.check.cs asserts on that list. MissingProject_Should_FailTheCheck expects exactly one failure, and FailedProject_Should_FailTheCheck expects a non-empty list. The other namespace-reader tests also assert that the list is empty.

Impact: a reader of the record cannot tell whether those tests passed with this change.

Fix: after the M1 fix, run the roslyn and conformance test files and record the commands and pass counts under How to validate.

Recurrence: CI runs the suite, so this is a gap in the record and not a known failure.

### M3 — Severity: nit — Status: open

- Axis: general
- Location: readme.md:67

Opportunity (documentation drift). The change adds the public property NamespaceReadResult.LoadMessages, and the readme does not mention it. The readme describes the neighbouring ProjectFailures and ProjectsOutsideSet.

Trigger (produced): a reader of the readme looking for MSBuild messages on a project that was still read.

Impact: users look only at ProjectFailures and miss those messages.

Fix: add one sentence after the ProjectFailures sentence on line 67 saying what LoadMessages holds, worded to match the behavior after the M1 fix.

Recurrence: none proposed; a one-sentence readme edit is enough.

## Reviewer summary

Round 1 review of task 027 at c3332c0: one bug, one suggestion and one nit are open, so this needs a fix pass.

What works: a project MSBuild cannot evaluate (malformed XML, missing SDK) now reports MSBuild's own message, its placeholder is no longer compiled, and healthy projects are still read. Compile errors carry a path relative to the root, plus line and column. The build host's exception is caught per project, and cancellation still ends the read (both read in the code, not run).

What fails (M1): when a project evaluates but a design-time target fails, the real MSBuild error goes into LoadMessages, documented as "non-fatal", and ProjectFailures shows only unrelated compile errors. SolutionConformance passes on only ProjectFailures, so a conformance user never sees the cause. A restored package missing from the package folder triggers it. This is the defect the card set out to fix, one step later in the load.

M2: the recorded results name one test file and not the conformance tests that assert on the changed failure classification. M3: the readme does not mention LoadMessages.

What I ran: a small probe program outside the repository, run twice, that calls NamespaceReader.Read on temporary projects, only to check the bug in M1. It built the Roslyn reader project as a dependency. I ran no full build, test suite, audit or hooks. I removed the temporary folder. The goal restatement matches the task, so there is no misread to record. I added a short Review note to work.md and changed no product files.

## Reviewer detail

fix pass needed for open findings M1, M2, M3
