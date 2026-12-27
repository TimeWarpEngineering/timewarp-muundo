# Review round 1 — merged

Written by the host from review/round-1/verdict.json.

- Scope reviewed: 7965e8adad43638c34aba7b624cb374dcb33b088..8e09da7ebb751ca12470816e617a0cbc4d88b133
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
- Location: source/timewarp-muundo/project-file-reader.cs:64

Violation, constructed. A conditional Remove can be applied as if it were unconditional, because the check only looks for a Condition attribute on the element and its ancestors in the same file. Trigger (constructed): an unconditional Remove inside a file reached through an Import that has a Condition (or sits in a conditional ImportGroup), or a Remove under Choose/Otherwise, which carries no Condition attribute. A search of project, props and targets files in the org's master checkouts found conditional imports, but none that lead to a file with a literal Remove, and the only Otherwise is a test fixture that holds just properties. Impact: a reference that may be present is dropped from the graph. Fix: pass a conditional flag down through ReadFile when the Import element or an ancestor has a Condition, and treat Otherwise as conditional. Recurrence: add both cases to UnconditionalLiteralRemoves_Should_CancelOnlyEarlierMatches. Wontfix rationale: constructed trigger, recorded once; does not block.

### M2 — Severity: nit — Status: wontfix

- Axis: general
- Location: source/timewarp-muundo/solution-reader.cs:118

Violation, constructed. The public SolutionReader.Resolve has its own Path.GetFullPath call and passes the untrimmed directory to ProjectSetReader.FindSolution, so a trailing slash still defeats the preferred-solution rule there. Trigger (constructed): Resolve on a directory path ending in a slash that holds several .slnx files, one named after the directory. No call to Resolve outside this repository's tests was found in the org's master checkouts. Impact: it throws 'contains more than one .slnx file' where ListProjects now succeeds. Fix: trim inside FindSolution, which covers both callers, or trim in Resolve as well. Recurrence: a trailing-separator assertion on Resolve beside the new ListProjects one. Wontfix rationale: constructed trigger, and the card limits the fix to ProjectSetReader.Read; recorded once, does not block.

## Reviewer summary

Round 1 review of task 029 found no blocking issues. Both checklist items are implemented as the card describes, and the implementer's restatement matches the task, so no misread was recorded.

The project file reader now reads props, then the project, then targets, and expands imports where they appear. An unconditional literal Remove drops earlier matches. ProjectSetReader.Read trims the trailing separator once.

I recorded two nits as wontfix because no organization repository has the setup that triggers them. M1: a Remove reached through a conditional Import, or under Otherwise, is treated as unconditional. M2: the public SolutionReader.Resolve still fails on a trailing slash when a directory holds several .slnx files.

I ran no build, tests or audit. The implementer recorded a passing build, 19 of 19 tests in solution-reader.read.cs, and a passing audit. That record does not include the other test files, such as solution-reader.list-projects.cs or the conformance, Roslyn, Pele and DevTools tests, so CI needs to cover them. The branch was 2 commits behind master when the review started. I added the review disposition to work.md and left it unstaged.
