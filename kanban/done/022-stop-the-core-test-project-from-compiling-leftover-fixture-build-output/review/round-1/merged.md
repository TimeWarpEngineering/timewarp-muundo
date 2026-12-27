# Review round 1 — merged

Written by the host from review/round-1/verdict.json.

- Scope reviewed: 400ca06cbca51891241ad9d3c4f73ccd415cc23e..e2ef59a89dd6868a981be2d4f0b487d58e86f346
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
| nit | 0 | 0 | 0 |

## Issues

No findings.

## Reviewer summary

Round 1 review of task 022 is clean, with no findings. The change adds `fixtures/**` to `DefaultItemExcludes` in `tests/Directory.Build.props` and deletes the two `Compile Remove="fixtures/**"` copies in the conformance and Roslyn test projects. That is the wider of the two fixes the task offered, and the implementer's restatement matches the task, so there is no misread to record.

I ran one targeted command, `dotnet msbuild <project> -getProperty:DefaultItemExcludes`, on each of the five test projects. It checked whether the SDK or a nested props file drops the shared value. It does not: all five evaluate with `fixtures/**` in the list. I did not run a build, tests or the audit.

The recorded results cover the done condition: `./bin/dev build` passed with a leftover `fixtures/task-022/obj/Leftover.AssemblyInfo.cs` in place, and the Compile lists were checked before and after. The full test suite was not run locally; the record leaves it to CI, so CI must be green before merge.

The branch also carries a baseline commit (ae9357e) that the card does not name: version beta.12 to beta.13, a skill name in `BannedSymbols.txt`, and IL2026 and IL3050 no longer suppressed for the dev CLI. beta.12 is already released, so the bump fits the release convention. The suppression change makes warnings more visible, not less. `work.md` explains the suppression change but does not mention the version bump or the `BannedSymbols.txt` edit.

I added the review disposition to `work.md` and left it unstaged for the host.
