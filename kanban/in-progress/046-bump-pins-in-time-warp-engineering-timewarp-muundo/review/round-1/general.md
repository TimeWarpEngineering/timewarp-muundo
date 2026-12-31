# Review round 1 — general

Written by the host from review/round-1/verdict.json.

- Scope reviewed: c22b066ada2ff7d1bd53e9083a063692f6c87c6f..8f080867ad848fd56f18db21a5956e0239e3295d
- Round: 1
- Axis: general
- Reviewer: reviewer-claude (claude-opus-5-6)
- Answer: Blocked

## Findings


### M1 — Severity: bug — Status: open

- Location: kanban/in-progress/046-bump-pins-in-time-warp-engineering-timewarp-muundo/work.md:22

Violation. The recorded build and test results do not cover the committed tree. Trigger (produced): the gates ran first, then Directory.Packages.props was written again at 21:31:10 with Nuru and Nuru.DevCli beta.36, Amuru and Amuru.Tools beta.23, and Jaribu and Jaribu.TestingPlatform beta.32. Every tests/*/obj/project.assets.json (21:29:35) and both solution-conformance runfile restores (21:29:56 and 21:30:37) still resolve Amuru beta.20 and Jaribu beta.29. Only the dev CLI was rebuilt afterwards. In addition, tests/timewarp-muundo-dev-tools-tests/observed-package-reader.read.cs, a standalone runfile that covers the library consuming the bumped TimeWarp.DevTools.Diagrams, was not run or recorded. Impact: the 'build passed' and '19 tests passed' claims describe different pins from the ones being merged, and the Diagrams bump has only compile evidence. Fix: on the committed pins, rerun `./bin/dev build`, then one `./bin/dev test` call with solution-conformance.check.cs, solution-conformance.failures.cs and observed-package-reader.read.cs. Record those results in work.md in place of the old ones, and fix anything that fails. Recurrence: when `ganda repo audit --fix` changes a pin, the build and test gates need to run again on the new tree; the walk could detect this by comparing the tree hash at gate time with the committed tree.

### M2 — Severity: suggestion — Status: open

- Location: kanban/in-progress/046-bump-pins-in-time-warp-engineering-timewarp-muundo/work.md:18

Opportunity. Results does not mention six pins the commit changes in Directory.Packages.props:9: TimeWarp.Nuru and TimeWarp.Nuru.DevCli beta.33 to beta.36, TimeWarp.Amuru and TimeWarp.Amuru.Tools beta.20 to beta.23, and TimeWarp.Jaribu and TimeWarp.Jaribu.TestingPlatform beta.29 to beta.32. Trigger (produced): this paragraph becomes the pull request summary, and it names only Diagrams and Ramani.Packages. Impact: a reader of the pull request or of the task history does not learn that the dev CLI and test framework versions also moved. Fix: add one sentence to the Results summary listing these pins and saying where they came from (they appear to come from the package-pin-currency fixer in `ganda repo audit --fix`). Keep the pins, since audit fixes are the intended baseline. Recurrence: none proposed; this is a record-keeping omission.

## Reviewer notes

Reviewed the full branch diff against the merge base with origin/master (Directory.Packages.props, source/Directory.Build.props, and the task 046 kitchen), the package consumers in source, tests and tools/dev-cli, the restored project.assets.json files, and the recorded Results. The two requested pins and the 1.0.0-beta.16 version match task.md exactly, and the suffix form is correct. The restored conformance and dev-tools libraries resolve Ramani.Packages beta.41 and Diagrams beta.11. The goal restatement matches the task, so there is no misread. A search outside kanban and Directory.Packages.props found no stale references to the old versions. The three commits on origin/master that the branch lacks touch only this task's kitchen files. No check was silenced or weakened. Two problems remain, both in the record: the build and tests ran before six more pins were changed and skipped the dev-tools test file (M1), and Results does not mention those six pins (M2). No build, test or audit was run for this review.
