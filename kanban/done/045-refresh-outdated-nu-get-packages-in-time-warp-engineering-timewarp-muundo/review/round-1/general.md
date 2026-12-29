# Review round 1 — general

Written by the host from review/round-1/verdict.json.

- Scope reviewed: 1aa9b57af8c6cc5c58b1490fa0c46fcb85ce8f8a..b6be5ecf74b2370778014233ed3b304e52ac0425
- Round: 1
- Axis: general
- Reviewer: reviewer-claude (claude-opus-5-6)
- Answer: Blocked

## Findings


### M1 — Severity: suggestion — Status: open

- Location: tools/dev-cli/endpoints/dev-test-runners.cs:22

Opportunity. The JaribuRunfileExtensions.WithFile shim is dead code after this bump, and its Design note is stale. Trigger (produced): this change moves TimeWarp.Nuru.DevCli from beta.31 to beta.33. Beta.31's jaribu-dev-test-runner.cs:77 called .WithFile(runfile); beta.33's line 95 calls .WithTarget(RunTarget.File(runfile)). A search of this repo and the beta.33 package finds no other WithFile call. The file's Design region says 'Delete JaribuRunfileExtensions when DevCli's Jaribu runner calls WithTarget', and that condition is now met. Impact: an unused extension stays in the dev CLI, and the Design region describes beta.31 and Amuru.Tools beta.19, which are no longer pinned. Fix: delete the JaribuRunfileExtensions class and the three Design lines about it (lines 7-9), keep the DevTestSession note, then self-install the dev CLI and run one named test file to confirm the Jaribu runner still works. Recurrence: an unused-member analyzer rule covering internal extension methods in tools/dev-cli would flag a leftover shim at the next bump.

## Reviewer notes

Reviewed the full diff from master to b6be5ec against the original task and the implementer's restated goal. The restatement matches the task, so there is no misread to record.

Packages and version: TimeWarp.Pele is 1.0.0-beta.10 and the library version is 1.0.0-beta.15, with the -beta.N suffix. The Nuru, DevCli, Amuru, Ramani.Packages and Jaribu bumps, the .editorconfig cleanup, the BannedSymbols additions and the smaller suppression baseline are recorded as audit --fix output, which is accepted policy.

Tests: the 61 deletions are all [Proves] annotations. The Jaribu beta.27 assembly contains ProvesAttribute and beta.29 does not. No assertion, test method or expected value changed, so this does not weaken a check.

Release workflow: CiRunLookup.ListRunsAsync issues the same query as before (workflow.yml, the commit, status success, no validation). CiRunLookup.Candidates delegates to the same CiRunPromotion.OrderCandidateRuns, and its createdAt mapping still sorts chronologically. Amuru beta.20 returns NotFound with exit code -1 when the program is missing, and other launch failures still throw Win32Exception. The new NotFound check before the Success check, together with the kept catch, therefore maps both cases to the gh-unavailable message.

Recorded gates: the Results cover the build, 72 passing tests in the 12 changed test files, the CLI self-install, the workflow help output and the audit. They state plainly that live release promotion was not exercised.

One deletion was missed: the WithFile shim whose stated removal condition this bump meets (M1).

Targeted check: ilspycmd on the restored timewarp-amuru and timewarp-amuru-tools beta.20 assemblies, to rule out a missing gh being reported as a failed gh run list. No bug found.
