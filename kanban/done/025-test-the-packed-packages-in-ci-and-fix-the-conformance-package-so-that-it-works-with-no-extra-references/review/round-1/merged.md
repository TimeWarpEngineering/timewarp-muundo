# Review round 1 — merged

Written by the host from review/round-1/verdict.json.

- Scope reviewed: c1d1ec88b7d1abca1eed257a808d578d54d419f0..e051afd12ff67a2eb86ff7ac8fc2330ea87fbf49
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
| nit | 0 | 0 | 1 |

## Issues


### M1 — Severity: nit — Status: wontfix

- Axis: general
- Location: tools/dev-cli/endpoints/workflow-command.cs:14

Opportunity. Two comments do not mention the new package smoke step. The Design region says a pull request with only non-build paths skips self-install, clean, build, and test, and the header of .github/workflows/workflow.yml (line 6) gives the push/PR pipeline as clean -> build -> test. Trigger (produced): reading either comment after this change. Impact: a reader of only those lines misses the packed consumer step; behavior is correct, because the early return skips that step too. Fix: add package smoke to both comments. Recurrence: none worth building. Wontfix: the Design region's pipeline line and the printed pipeline already name the step, so this should not hold the walk. Fix it the next time either file is edited.

## Reviewer summary

I reviewed task 025 at e051afd against the task card and the implementer's goal restatement. The change does what the card asks, and nothing blocks it.

- **Conformance package:** the in-process MSBuild registration, the locator reference and the two compile-only references are gone. The packed Roslyn package now contains the net472 and netcore build host folders, plus a buildTransitive target that copies them into the consumer's output. I confirmed both by listing the built nupkg.
- **CI step:** after the tests, the workflow builds and runs two console projects outside the repository. One references only TimeWarp.Muundo.Conformance and the other only TimeWarp.Muundo.DevTools, so together they cover all five packages. TimeWarp.Muundo* can only come from artifacts/packages, at the exact version, with a fresh package folder.
- **Readme:** it now gives the two properties a file-based app needs. The consumer projects run without them, which supports the statement that ordinary console projects do not need them.
- **Pele beta.9:** the audit's package updates forced a small change to the diagram adapter. Unknown direction values still draw top to bottom, as the options file documents.

I recorded one nit as wontfix: two comments do not mention the new package smoke step. The goal restatement matches the task.

I ran no build, tests or audit. The implementer recorded a passing build, passing targeted tests, both consumers passing and a clean audit. The full test suite and the new step inside `dev workflow` have not been run end to end; the pull request's CI will be the first run of both, so check it before merging.

Follow-up after the next release: the conformance test project in timewarp-architecture can drop its three hand-added references when it upgrades. The timewarp-jenzi demo carries the same three.

I wrote the disposition to work.md and review/disposition.md and left both unstaged.
