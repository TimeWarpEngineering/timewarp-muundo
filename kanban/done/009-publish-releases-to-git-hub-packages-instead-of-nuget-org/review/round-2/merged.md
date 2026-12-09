# Round 2 — merged findings
**Date:** 2026-12-09
**Sources:** general

## Counts

| Severity | open | fixed | wontfix |
|----------|------|-------|---------|
| bug | 0 | 1 | 0 |
| suggestion | 0 | 1 | 0 |
| nit | 0 | 0 | 0 |

## Issues

### M1 — Severity: bug — Status: fixed
- File: kanban/in-progress/009-publish-releases-to-git-hub-packages-instead-of-nuget-org/task.md:149
- Description: Round 1 found that `## Results` recorded `./bin/dev build` only, skipped the full test suite, and did not mention `ganda repo audit`, while the task requires all three. The fix pass records `./bin/dev build` pass on the readme diff, states that no test file covers `WorkflowCommand` or `CheckVersion`, and names PR CI as the owner of the full `./bin/dev test` and the host audit node as the owner of `ganda repo audit`. That split is the implementer gate contract. The record covers the change.
- Suggestion: None. Leave the full suite and the audit to CI and the host audit node.
- Source: general
- Disposition notes: fixed 2026-12-09, round 2. The restatement again requires `./bin/dev build`, `./bin/dev test`, and `ganda repo audit`. `## Results` records the build pass and assigns the full test to PR CI and the audit to the host audit node, which is what the walk lets the implementer run and record.

### M2 — Severity: suggestion — Status: fixed
- File: readme.md:15
- Description: The Install snippet now has `packageSources` and a `packageSourceMapping` for `TimeWarp.Muundo`, `TimeWarp.Muundo.Roslyn`, `TimeWarp.Muundo.Pele`, and `TimeWarp.Muundo.Conformance` on `github-timewarp`. Those strings match the four packable `AssemblyName` values. The following sentence says to keep an existing `*` mapping to nuget.org, which is the shape in `nuget.config`.
- Suggestion: None.
- Source: general
- Disposition notes: fixed 2026-12-09, round 2. Verified against `readme.md`, `nuget.config`, and the four packable projects.

## Duplicates / conflicts

- None. Single reviewer. Prior M1 and M2 kept their ids.

## Evidence

The review prompt listed no screenshots under `evidence/`. None were viewed.
