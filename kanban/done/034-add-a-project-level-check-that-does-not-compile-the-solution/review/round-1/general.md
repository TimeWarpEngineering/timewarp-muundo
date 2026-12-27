# Review round 1 — general

Written by the host from review/round-1/verdict.json.

- Scope reviewed: 73a2d639060e2fb0ef28d171b4ba60d1a90aa03e..0a59810bd8e7f1489773ca79551a827bb40164ca
- Round: 1
- Axis: general
- Reviewer: reviewer-claude (claude-opus-5-6)
- Answer: Blocked

## Findings


### M1 — Severity: suggestion — Status: open

- Location: source/timewarp-muundo-conformance/solution-conformance.cs:5

Opportunity. The Design region no longer matches the code. It says the type "reads projects and namespaces", that "Check blocks on the workspace", and that "both readers" read the ProjectSet. Trigger (produced): any call with ProjectOnly = true skips NamespaceReader and opens no workspace. Impact: Design regions are the intent source for this repo, and this one omits the new mode and why it is explicit, so a later editor could try to infer it from the model. Fix: add a sentence or two saying that ProjectOnly skips NamespaceReader and returns an empty namespace result; that the caller must ask for it because a bound name may be an assembly or a namespace, so the model cannot say it has no namespace rule; and that unknown package kinds are still judged, because no compile failure would expose an unrestored project. Recurrence: none enforceable; this is Design region upkeep.

### M2 — Severity: suggestion — Status: open

- Location: readme.md:131

Opportunity, documentation drift caused by this change. The readme never mentions ConformanceCheckOptions.ProjectOnly, although the same paragraph documents UnlistedProjectsAreErrors. Line 131 says "both readers read that one project set", and line 62 says SolutionConformance.Check uses the Roslyn build host and the calling process must allow reflection-based JSON serialization and dynamic code. Trigger (produced): a call with ProjectOnly = true does not run NamespaceReader or the build host. Impact: callers whose models bind only project names, the consumer this option was made for, cannot find it in the readme and are told they need the build host. Fix: in the Conformance section, add a short example or sentence for `new ConformanceCheckOptions { ProjectOnly = true }` that says it skips namespace dependencies and does not see compile failures. On line 62, limit the build host statement to the default check. Do not claim that the consumer's MSBuild package setup becomes unnecessary: the task 020 synthesis notes that the locator's build target still runs when the consumer builds. Recurrence: none enforceable.

## Reviewer notes

Reviewed the full diff against master, all of solution-conformance.cs, the options and result types, NamespaceReadResult, the changed tests, the readme, and the task 020 review text behind this card. Correctness holds: the only branch swaps NamespaceReader.Read for an empty NamespaceReadResult, and the later steps handle an empty graph. Project failures, unresolved edges, unlisted projects and unknown package kinds all come from SolutionReader, so they are still reported. The default is unchanged, so existing callers are unaffected. The option is explicit and its comment states the compile-failure limit, as the card requires. Tests cover the three behaviors that matter: only the project edge is refused, a C# compile error is not seen, and the unknown-kind error is kept. They add assertions and weaken none. No dependency edges changed. The goal restatement matches the task. The recorded build, test and audit results cover the change. The two open suggestions are about the Design region and the readme, which still describe a check that always reads namespaces.
