# Review round 1 — general

Written by the host from review/round-1/verdict.json.

- Scope reviewed: c1d1ec88b7d1abca1eed257a808d578d54d419f0..e051afd12ff67a2eb86ff7ac8fc2330ea87fbf49
- Round: 1
- Axis: general
- Reviewer: reviewer-claude (claude-opus-5-6)
- Answer: Done

## Findings


### M1 — Severity: nit — Status: wontfix

- Location: tools/dev-cli/endpoints/workflow-command.cs:14

Opportunity. Two comments do not mention the new package smoke step. The Design region says a pull request with only non-build paths skips self-install, clean, build, and test, and the header of .github/workflows/workflow.yml (line 6) gives the push/PR pipeline as clean -> build -> test. Trigger (produced): reading either comment after this change. Impact: a reader of only those lines misses the packed consumer step; behavior is correct, because the early return skips that step too. Fix: add package smoke to both comments. Recurrence: none worth building. Wontfix: the Design region's pipeline line and the printed pipeline already name the step, so this should not hold the walk. Fix it the next time either file is edited.

## Reviewer notes

Reviewed the full product diff, the task card, the goal restatement and the recorded results. Also read the namespace reader, the conformance check and result, the diagram options and writer, the CI workflow, the packed nupkgs and the two org consumers found by search (timewarp-architecture and timewarp-jenzi).

Packaging: the Roslyn nupkg contains tools/BuildHost-net472 and tools/BuildHost-netcore plus buildTransitive/TimeWarp.Muundo.Roslyn.targets, and its nuspec no longer lists Microsoft.Build.Locator. No reference to the locator, Microsoft.Build.Framework or StringTools remains outside this task's kitchen and finished kanban cards.

Smoke test: the consumers run outside the repository with an exact version, a fresh package folder and source mapping that limits TimeWarp.Muundo* to the packed feed. A project that fails to load is always a conformance error, so ThrowIfFailed exercises the build host. The script returns a non-zero exit code on failure and the workflow command passes it on, before the artifact upload.

Pele beta.9: the direction mapping keeps the documented fallback to top to bottom. The changed test assertion follows the new enum type and the reason is recorded in the results.

Record: the implementer ran the test files that cover the changed code, as the gate rules ask, and leaves the full suite to CI. CI has not run on this branch, so the workflow step is proven only by running the script directly.

Conclusion: no bugs and no open findings. One comment nit is recorded as wontfix. The restatement matches the task, so there is no misread.
