# Review round 2 — merged

Written by the host from review/round-2/verdict.json.

- Scope reviewed: bc87deffbdfabf80e05d28ee4eea60070442816a..3bc32df20731c6aa8fb104723b4a92fc7278571f
- Round: 2
- Axis: merged
- Reviewer: reviewer-claude (claude-opus-5-6)
- Answer: Done
- Sources: general

## Counts

| Severity | open | fixed | wontfix |
|----------|------|-------|---------|
| bug | 0 | 0 | 0 |
| suggestion | 0 | 1 | 0 |
| nit | 0 | 2 | 0 |

## Issues


### M1 — Severity: suggestion — Status: fixed

- Axis: general
- Location: readme.md:115

Opportunity (documentation drift). The Conformance section said a name no package claims is a warning unless the option makes it an error, which contradicted the new default for projects. Fixed in b5dc274: the sentence is deleted, and the default is stated once in the later paragraph on exact bindings.

### M2 — Severity: nit — Status: fixed

- Axis: general
- Location: readme.md:117

Opportunity (documentation drift). The sample model did not name the app project it checks, so the sample would fail under the new default. Fixed in b5dc274: the sample binds App, declares App to Domain and App to Infrastructure, and a sentence above it states the assembly name and references of source/app/app.csproj.

### M3 — Severity: nit — Status: fixed

- Axis: general
- Location: source/timewarp-muundo-conformance/conformance-check-result.cs:91

Opportunity (documentation drift). The HasErrors summary and the Design region did not mention that an accepted path matching no unlisted project fails the check. Fixed in b5dc274: both now say so, and the sentence survived the merge in f546cf9.

## Reviewer summary

I reviewed the changes since round 1 (bc87def to 3bc32df): the documentation fix pass and the merge of origin/master at 049eb25. All three round 1 findings are fixed and I found nothing new, so the disposition is clean.

- M1: the readme sentence that called every unclaimed name a warning is gone. The default is now stated once, further down the section.
- M2: the readme sample now names the App project and declares its two dependencies, so it no longer fails on an unclaimed project.
- M3: the `HasErrors` summary and the Design region now say that an accepted path matching no unlisted project always fails the check.

The merge keeps both sets of rules. Unresolved assembly names from master still fail the check, and so do unclaimed projects, unexpected unlisted projects and stale accepted paths from this task. Outside the kanban folder, the branch differs from the merged master only in this task's own files.

I ran no build, tests or audit. The record in `work.md` was updated after the merge: the build passed with 0 errors, the conformance files passed 17 and 2 tests, and the audit had 0 failures.

The branch is 2 commits behind the local origin/master ref, and both commits touch only kanban files. Callers that set either old boolean option must migrate, which `work.md` records as intentional. I added the round 2 disposition to `work.md` and left it unstaged for the host.
