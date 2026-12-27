## Session

- Implementation on 2026-12-27 in the task 030 claim.
- Implement oracle: implemented by implementer-codex (codex, vendor openai, model gpt-6.3-astra), session not reported, max-turns uncapped (no --max-turns flag; bound 500), Done — 2026-12-27T01:01:59Z
- Review round 1 on 2026-12-27: general, effort 1 (grok, model Grok 4.7). Session id not supplied by the host. Open finding M1.
- Review oracle: review by reviewer-grok (grok, vendor xai, model grok-4.7, response model grok-4.7-build), session 01a2b505-527f-7e51-bd9c-db006710f78a, max-turns 80, artifacts verdict.json — 2026-12-27T01:07:55Z
- Implement oracle: implement-fix-2 by implementer-codex (codex, vendor openai, model gpt-6.3-astra), session not reported, max-turns 500, Done — 2026-12-27T01:09:51Z
- Review round 2 on 2026-12-27: general, effort 1 (grok, model Grok 4.7). Session id not supplied by the host. M1 fixed. Disposition clean.

## Goal (implementer restatement)

- Keep package uses and ordinary uses on separate namespace edges.
- RR-roslyn-04 fixes an edge marked as a source-package edge when only some of its uses are.
- Check that each place still looks as described before changing it.
- Add the package id to the edge key so ordinary uses and package uses are two edges, each with its own evidence.
- Add the package id to the duplicate rule and sort order of `ObservedGraph`.
- Use only the used type's own package id.
- The drawing does not change, because it already merges such edges.
- Change only what this card names. Stop before a release.
- M1. Describe later occurrences of each edge in GraphEvidence, grouping namespace uses by namespace pair and source package id.

## Review

- Round 1: Blocked — open M1
- Round 2: Done
## Notes

Confirmed that the builder chose a single package across all sites, the walker fell back to the calling tree's package, and the graph rejected a second edge for the pair and kind. The fixture now uses two local fields and one packaged field in the same target namespace.

## Results

Namespace uses now keep separate evidence and counts for ordinary types and each source package. Only the referenced type supplies the package id. ObservedGraph orders edges by that id after the endpoints and kind and rejects duplicates within each group. The drawing code is unchanged. The GraphEvidence documentation now explains how each edge counts later uses.

### How to validate

- Smoke the source-package fixture with the focused reader test below, including package exclusion and framework types.
- Expect two Consumer to FromPackage edges with additional counts of one for Local and zero for Packed. Excluding packages keeps only Local. Package code referencing System carries no package id on that edge.
- `./bin/dev build` passed with 1,018 warnings and zero errors on the M1 fix pass.
- `dotnet run --file tests/timewarp-muundo-roslyn-tests/namespace-reader.source-package.cs` passed all three tests. The dev test command has no files parameter.
- `tests/timewarp-muundo-roslyn-tests/fixtures/source-package/app/app.cs` has no standalone Jaribu guard. The reader test loads it as fixture input.
- `ganda repo audit --fix` passed 47 checks with zero failures and four notices covering build code style, CI coverage, the live task 027 claim, and one unmatched path.

M1 fix pass updated the Design region, constructor parameter, and AdditionalCount summary to agree with NamespaceGraphBuilder.

### Review

Round 1 (2026-12-27), effort 1, roster general. The goal restatement matches the task. One nit, M1, was open: `GraphEvidence` described `AdditionalCount` as every later occurrence of the namespace pair.

Round 2 (2026-12-27), effort 1, roster general, commit `8a4fe4ea01681da7a580f5faa27df057199d219b`, delta since `24f0167c`. M1 is fixed. The Design region, the constructor parameter, and the `AdditionalCount` summary now group a namespace use by the namespace pair and the source package id, and they count later uses of that edge. That matches `NamespaceGraphBuilder`: the edge key is from, to, and source package id, and `AdditionalCount` is the remaining sites. No new findings. The goal restatement still matches the task. Final counts: bug 0, suggestion 0, nit 1 fixed, open 0. Disposition: clean. Paths: `review/review-framework.md`, `review/round-1/merged.md`; the host writes `review/round-2/`. No gates were re-run. The fix pass recorded the build, the source-package reader test, and the audit.
