# Review round 1 — general

Written by the host from review/round-1/verdict.json.

- Scope reviewed: 400ca06cbca51891241ad9d3c4f73ccd415cc23e..e2ef59a89dd6868a981be2d4f0b487d58e86f346
- Round: 1
- Axis: general
- Reviewer: reviewer-claude (claude-opus-5-6)
- Answer: Done

## Findings

No findings on this axis.

## Reviewer notes

Reviewed the full branch diff from the merge base with origin/master to e2ef59a, the task spec, the implementer restatement and the recorded results.

Correctness: DefaultItemExcludes is set in tests/Directory.Build.props before the SDK appends its own entries. A property evaluation of all five test projects shows fixtures/** kept in each, including the three whose own Directory.Build.props imports the shared one. The pattern is relative to each project folder, so it covers tests/<project>/fixtures. Removing the two Compile Remove lines loses no coverage. The exclusion also drops fixtures from None and other default items; the tests that use fixtures build paths from the repository root, and no test project file copies fixture items to output, so nothing depends on those items. The tracked fixture trees listed for the core, conformance and Roslyn tests have their own Directory.Build.props.

Deletions: the duplicated rule now has one owner, which also covers new test projects.

Baseline commit: IL2026 and IL3050 come out of the dev CLI NoWarn list and the suppression baseline shrinks to match, so no check is weakened. The same comment text is already in the dev CLI props of timewarp-contracts, timewarp-dev-tools and timewarp-pele. The version bump follows the released beta.12.

Record: the results name the leftover-file build, the before and after Compile lists and the audit outcome, which covers the done condition. The full test suite is left to CI. Conclusion: no findings.
