# Review round 1 — general

Written by the host from review/round-1/verdict.json.

- Scope reviewed: 67d2900610eaf9c7995907d850b0b91346bda832..bc87deffbdfabf80e05d28ee4eea60070442816a
- Round: 1
- Axis: general
- Reviewer: reviewer-claude (claude-opus-5-6)
- Answer: Blocked

## Findings


### M1 — Severity: suggestion — Status: open

- Location: readme.md:115

Opportunity (documentation drift). The Conformance section still says "A name no package claims is a warning unless the option makes it an error." Trigger (produced): any call to SolutionConformance.Check with default options on a solution that has an unclaimed project. ConformanceCheckOptions.UnclaimedErrorKinds now defaults to [Project], so that project fails the check. The sentence also contradicts the new paragraph at readme.md:133. Impact: a reader who stops at the first paragraph expects a warning and gets a failed test. Fix: delete the sentence, since line 133 states the rule in full. Recurrence: state the default once in the readme.

### M2 — Severity: nit — Status: open

- Location: readme.md:117

Opportunity (documentation drift). The sample model names only App.Domain and App.Infrastructure, then calls Check(model, "source/app/app.csproj").ThrowIfFailed(). Trigger (produced): a reader follows the sample with an app project whose assembly name is neither of those. The app project is unclaimed, and that is now an error by default, so the sample throws. Before this change it was a warning. Impact: the first example of the check fails under the new default. Fix: add the app project to the sample model, for example .Package("App").BoundTo("App").Done() with the Depends lines it needs.

### M3 — Severity: nit — Status: open

- Location: source/timewarp-muundo-conformance/conformance-check-result.cs:91

Opportunity (documentation drift). BuildErrors now adds a line for each accepted path that matches no unlisted project, but the HasErrors summary and the file's Design region list what fails the check and do not mention it. Trigger (produced): a caller leaves a stale entry in AcceptedUnlistedPaths. HasErrors is true, and the documented causes do not include the reason. Impact: the public XML docs and the Design region, which is an intent source, are incomplete for the rule this change adds. Fix: add one sentence to both saying that an accepted path that matches no unlisted project always fails the check.

## Reviewer notes

I reviewed the full diff against the merge base, the task card, the restated goal, the recorded results, and the rules and gaps in the task 020 architecture report.

Correctness: the kind of each edge end is derived correctly for project, package, source package and namespace edges. Names are deduplicated by name and kind, so a project and a namespace that share a name each keep their own evidence and severity. Nodes with no edge are added afterwards in ordinal order. Edges whose target could not be read are still skipped before binding and still fail separately. Accepted paths match a whole file or a folder prefix ending in a slash, so 'extr' does not match 'extra/'. Both sides use forward slashes, and an entry that matches nothing is an error.

Model: the bindings and dependencies match the project references and the named package references in the ten project files. Naming Pele, DevTools and their outside packages makes rules R5 to R7 enforceable. For G1, the model refuses Roslyn or Conformance references to Pele or DevTools. G2 is recorded in the Design region of solution-reader.cs.

Tests: the changed tests cover severity per kind, evidence per kind, accepted files, accepted folders and stale entries. The assertions removed from the self-check are covered by ThrowIfFailed. The swap from AppAndLibModel to AllowedModel uses an identical model. I found no weakened check.

No callers of the removed boolean options remain outside the kanban folder. The recorded build, 17 passing tests and audit cover the change, and I did not rerun them. The remaining problems are documentation that the new defaults made wrong or incomplete: M1, M2 and M3.
