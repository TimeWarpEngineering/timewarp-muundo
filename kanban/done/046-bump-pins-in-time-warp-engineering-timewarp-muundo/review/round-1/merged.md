# Review round 1 — merged

Written by the host from review/round-1/verdict.json.

- Scope reviewed: c22b066ada2ff7d1bd53e9083a063692f6c87c6f..8f080867ad848fd56f18db21a5956e0239e3295d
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
| nit | 0 | 0 | 0 |

## Issues


### M1 — Severity: bug — Status: open

- Axis: general
- Location: kanban/in-progress/046-bump-pins-in-time-warp-engineering-timewarp-muundo/work.md:22

Violation. The recorded build and test results do not cover the committed tree. Trigger (produced): the gates ran first, then Directory.Packages.props was written again at 21:31:10 with Nuru and Nuru.DevCli beta.36, Amuru and Amuru.Tools beta.23, and Jaribu and Jaribu.TestingPlatform beta.32. Every tests/*/obj/project.assets.json (21:29:35) and both solution-conformance runfile restores (21:29:56 and 21:30:37) still resolve Amuru beta.20 and Jaribu beta.29. Only the dev CLI was rebuilt afterwards. In addition, tests/timewarp-muundo-dev-tools-tests/observed-package-reader.read.cs, a standalone runfile that covers the library consuming the bumped TimeWarp.DevTools.Diagrams, was not run or recorded. Impact: the 'build passed' and '19 tests passed' claims describe different pins from the ones being merged, and the Diagrams bump has only compile evidence. Fix: on the committed pins, rerun `./bin/dev build`, then one `./bin/dev test` call with solution-conformance.check.cs, solution-conformance.failures.cs and observed-package-reader.read.cs. Record those results in work.md in place of the old ones, and fix anything that fails. Recurrence: when `ganda repo audit --fix` changes a pin, the build and test gates need to run again on the new tree; the walk could detect this by comparing the tree hash at gate time with the committed tree.

### M2 — Severity: suggestion — Status: open

- Axis: general
- Location: kanban/in-progress/046-bump-pins-in-time-warp-engineering-timewarp-muundo/work.md:18

Opportunity. Results does not mention six pins the commit changes in Directory.Packages.props:9: TimeWarp.Nuru and TimeWarp.Nuru.DevCli beta.33 to beta.36, TimeWarp.Amuru and TimeWarp.Amuru.Tools beta.20 to beta.23, and TimeWarp.Jaribu and TimeWarp.Jaribu.TestingPlatform beta.29 to beta.32. Trigger (produced): this paragraph becomes the pull request summary, and it names only Diagrams and Ramani.Packages. Impact: a reader of the pull request or of the task history does not learn that the dev CLI and test framework versions also moved. Fix: add one sentence to the Results summary listing these pins and saying where they came from (they appear to come from the package-pin-currency fixer in `ganda repo audit --fix`). Keep the pins, since audit fixes are the intended baseline. Recurrence: none proposed; this is a record-keeping omission.

## Reviewer summary

Round 1 review of task 046 at 8f08086: the requested change is correct, but a fix pass is needed because the recorded build and tests do not cover the committed tree.

What is right: TimeWarp.DevTools.Diagrams moved to 1.0.0-beta.11, TimeWarp.Ramani.Packages to 1.0.0-beta.41, and the Muundo version to 1.0.0-beta.16. The restored library assets show both new package versions. The implementer's restatement matches the task, so there is no misread to record.

What is open:
- M1 (bug): the commit also contains six pin bumps for Nuru, Amuru and Jaribu, written to Directory.Packages.props at 21:31:10. The recorded build and test restores ran between 21:29:35 and 21:30:38 and used the old Amuru beta.20 and Jaribu beta.29. The dev-tools test file that covers the Diagrams consumer was not run either.
- M2 (suggestion): Results, which becomes the pull request summary, does not mention those six pins. The pins themselves are the audit baseline and should stay.

I ran no build, test or audit. I used read-only git, file timestamps, restored project.assets.json files, the walk logs and `./bin/dev --capabilities`. I did not edit work.md or any product file. Remaining risk: no recorded build or test in this walk has used Jaribu beta.32, or Amuru beta.23 in the test projects. CI on the pull request would be the first to do so.

## Reviewer detail

fix pass needed for open findings M1, M2
