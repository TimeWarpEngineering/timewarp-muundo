# Review round 1 — merged

Written by the host from review/round-1/verdict.json.

- Scope reviewed: 73a2d639060e2fb0ef28d171b4ba60d1a90aa03e..0a59810bd8e7f1489773ca79551a827bb40164ca
- Round: 1
- Axis: merged
- Reviewer: reviewer-claude (claude-opus-5-6)
- Answer: Blocked
- Sources: general

## Counts

| Severity | open | fixed | wontfix |
|----------|------|-------|---------|
| bug | 0 | 0 | 0 |
| suggestion | 2 | 0 | 0 |
| nit | 0 | 0 | 0 |

## Issues


### M1 — Severity: suggestion — Status: open

- Axis: general
- Location: source/timewarp-muundo-conformance/solution-conformance.cs:5

Opportunity. The Design region no longer matches the code. It says the type "reads projects and namespaces", that "Check blocks on the workspace", and that "both readers" read the ProjectSet. Trigger (produced): any call with ProjectOnly = true skips NamespaceReader and opens no workspace. Impact: Design regions are the intent source for this repo, and this one omits the new mode and why it is explicit, so a later editor could try to infer it from the model. Fix: add a sentence or two saying that ProjectOnly skips NamespaceReader and returns an empty namespace result; that the caller must ask for it because a bound name may be an assembly or a namespace, so the model cannot say it has no namespace rule; and that unknown package kinds are still judged, because no compile failure would expose an unrestored project. Recurrence: none enforceable; this is Design region upkeep.

### M2 — Severity: suggestion — Status: open

- Axis: general
- Location: readme.md:131

Opportunity, documentation drift caused by this change. The readme never mentions ConformanceCheckOptions.ProjectOnly, although the same paragraph documents UnlistedProjectsAreErrors. Line 131 says "both readers read that one project set", and line 62 says SolutionConformance.Check uses the Roslyn build host and the calling process must allow reflection-based JSON serialization and dynamic code. Trigger (produced): a call with ProjectOnly = true does not run NamespaceReader or the build host. Impact: callers whose models bind only project names, the consumer this option was made for, cannot find it in the readme and are told they need the build host. Fix: in the Conformance section, add a short example or sentence for `new ConformanceCheckOptions { ProjectOnly = true }` that says it skips namespace dependencies and does not see compile failures. On line 62, limit the build host statement to the default check. Do not claim that the consumer's MSBuild package setup becomes unnecessary: the task 020 synthesis notes that the locator's build target still runs when the consumer builds. Recurrence: none enforceable.

## Reviewer summary

Round 1 review of task 034 at 0a59810. The code does what the card asks. `ConformanceCheckOptions.ProjectOnly` is an explicit opt-in that skips `NamespaceReader`, the default still checks both levels, and the option's comment says a project-level check does not see compile failures. Project edges, unresolved references, unlisted projects and unknown package kinds are still judged, so an unrestored source-only package does not pass silently. The implementer's restatement matches the task, so there is no misread to record.

No bugs found. Two suggestions are open because the change left text out of date. M1: the Design region of `solution-conformance.cs` still says the check always reads namespaces, and does not say why the caller must opt out. M2: the readme says `Check` always uses the Roslyn build host and both readers, and never mentions `ProjectOnly`.

I ran no build, tests or audit. I read the recorded results: build passed, conformance tests 17/17 and 2/2, audit 47 checks with zero failures. That record covers the change. I added a short round 1 note to `## Results` in `work.md`; the final disposition is pending the fix pass.

## Reviewer detail

fix pass needed for open findings M1, M2
