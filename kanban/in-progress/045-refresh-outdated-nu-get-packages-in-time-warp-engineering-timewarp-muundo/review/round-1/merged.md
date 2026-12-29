# Review round 1 — merged

Written by the host from review/round-1/verdict.json.

- Scope reviewed: 1aa9b57af8c6cc5c58b1490fa0c46fcb85ce8f8a..b6be5ecf74b2370778014233ed3b304e52ac0425
- Round: 1
- Axis: merged
- Reviewer: reviewer-claude (claude-opus-5-6)
- Answer: Blocked
- Sources: general

## Counts

| Severity | open | fixed | wontfix |
|----------|------|-------|---------|
| bug | 0 | 0 | 0 |
| suggestion | 1 | 0 | 0 |
| nit | 0 | 0 | 0 |

## Issues


### M1 — Severity: suggestion — Status: open

- Axis: general
- Location: tools/dev-cli/endpoints/dev-test-runners.cs:22

Opportunity. The JaribuRunfileExtensions.WithFile shim is dead code after this bump, and its Design note is stale. Trigger (produced): this change moves TimeWarp.Nuru.DevCli from beta.31 to beta.33. Beta.31's jaribu-dev-test-runner.cs:77 called .WithFile(runfile); beta.33's line 95 calls .WithTarget(RunTarget.File(runfile)). A search of this repo and the beta.33 package finds no other WithFile call. The file's Design region says 'Delete JaribuRunfileExtensions when DevCli's Jaribu runner calls WithTarget', and that condition is now met. Impact: an unused extension stays in the dev CLI, and the Design region describes beta.31 and Amuru.Tools beta.19, which are no longer pinned. Fix: delete the JaribuRunfileExtensions class and the three Design lines about it (lines 7-9), keep the DevTestSession note, then self-install the dev CLI and run one named test file to confirm the Jaribu runner still works. Recurrence: an unused-member analyzer rule covering internal extension methods in tools/dev-cli would flag a leftover shim at the next bump.

## Reviewer summary

I reviewed the task 045 diff at b6be5ec and found no bugs and one open suggestion, M1, which needs a small fix pass.

What is right:
- TimeWarp.Pele is at 1.0.0-beta.10 and the Muundo version is 1.0.0-beta.15, as the task asked.
- The other package, .editorconfig, BannedSymbols and suppression-baseline changes come from `ganda repo audit --fix`, which is accepted baseline.
- The 61 deleted lines in the tests are all `[Proves]` annotations. Jaribu beta.29 no longer ships that attribute, and no assertion or test method changed.
- The release workflow's switch to `CiRunLookup` keeps the same query and the same run selection, and a missing gh CLI still reports as unavailable.

M1: the `WithFile` compatibility extension in tools/dev-cli/endpoints/dev-test-runners.cs is now dead code. Its own Design note says to delete it once DevCli's Jaribu runner calls `WithTarget`, and DevCli beta.33 does.

I ran no build, test or audit. The checks were reads of the restored NuGet packages, plus `ilspycmd` on the Amuru beta.20 assemblies to confirm how a missing gh is reported. The recorded results cover the build, 72 tests in 12 files, the CLI self-install and the audit.

Remaining risk: live release promotion was not exercised, as the implementer recorded. The wave's release will be the first real run of that path. I added a Review section to work.md with the disposition pending the fix pass.

## Reviewer detail

fix pass needed for open findings M1
