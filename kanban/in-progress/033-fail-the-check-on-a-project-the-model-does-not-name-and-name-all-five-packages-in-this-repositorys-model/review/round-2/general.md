# Review round 2 — general

Written by the host from review/round-2/verdict.json.

- Scope reviewed: bc87deffbdfabf80e05d28ee4eea60070442816a..3bc32df20731c6aa8fb104723b4a92fc7278571f
- Round: 2
- Axis: general
- Reviewer: reviewer-claude (claude-opus-5-6)
- Answer: Done

## Findings


### M1 — Severity: suggestion — Status: fixed

- Location: readme.md:115

Opportunity (documentation drift). The Conformance section said a name no package claims is a warning unless the option makes it an error, which contradicted the new default for projects. Fixed in b5dc274: the sentence is deleted, and the default is stated once in the later paragraph on exact bindings.

### M2 — Severity: nit — Status: fixed

- Location: readme.md:117

Opportunity (documentation drift). The sample model did not name the app project it checks, so the sample would fail under the new default. Fixed in b5dc274: the sample binds App, declares App to Domain and App to Infrastructure, and a sentence above it states the assembly name and references of source/app/app.csproj.

### M3 — Severity: nit — Status: fixed

- Location: source/timewarp-muundo-conformance/conformance-check-result.cs:91

Opportunity (documentation drift). The HasErrors summary and the Design region did not mention that an accepted path matching no unlisted project fails the check. Fixed in b5dc274: both now say so, and the sentence survived the merge in f546cf9.

## Reviewer notes

I reviewed the delta since round 1: fix commit b5dc274, merge commit f546cf9, and the updated record in work.md. I also reread the merged conformance sources, the readme section, and the conformance tests.

Earlier findings: M1, M2 and M3 are each resolved by the text now in the tree.

Merge: the conflict in conformance-check-result.cs is resolved correctly. BuildErrors reports unresolved assembly names from master and unmatched accepted paths from this task, and the Design region and the HasErrors summary describe both. In solution-conformance.cs, assembly names now come from the project set entries. A project whose assembly name is unresolved has no entry in that map, so it is not reported as unclaimed, but it still fails the check through its own error line. Compared with master at 049eb25, the only product differences are this task's files, so the merge dropped nothing from master.

Tests: the unresolved fixture test keeps master's exact assertions on the assembly name and project reference errors. It only swaps AppAndLibModel for AllowedModel, which has the same bindings and dependency. The two helpers rewritten as expression bodies to meet the file length limit behave the same. I found no weakened check.

Record: the validation notes were updated after the merge and cover both conformance files, the build and the audit. The restated goal still matches the task, so there is no misread to record. No new findings.
