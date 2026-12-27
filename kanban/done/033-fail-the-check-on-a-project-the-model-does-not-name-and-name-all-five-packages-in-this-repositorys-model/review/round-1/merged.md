# Review round 1 — merged

Written by the host from review/round-1/verdict.json.

- Scope reviewed: 67d2900610eaf9c7995907d850b0b91346bda832..bc87deffbdfabf80e05d28ee4eea60070442816a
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
| nit | 2 | 0 | 0 |

## Issues


### M1 — Severity: suggestion — Status: open

- Axis: general
- Location: readme.md:115

Opportunity (documentation drift). The Conformance section still says "A name no package claims is a warning unless the option makes it an error." Trigger (produced): any call to SolutionConformance.Check with default options on a solution that has an unclaimed project. ConformanceCheckOptions.UnclaimedErrorKinds now defaults to [Project], so that project fails the check. The sentence also contradicts the new paragraph at readme.md:133. Impact: a reader who stops at the first paragraph expects a warning and gets a failed test. Fix: delete the sentence, since line 133 states the rule in full. Recurrence: state the default once in the readme.

### M2 — Severity: nit — Status: open

- Axis: general
- Location: readme.md:117

Opportunity (documentation drift). The sample model names only App.Domain and App.Infrastructure, then calls Check(model, "source/app/app.csproj").ThrowIfFailed(). Trigger (produced): a reader follows the sample with an app project whose assembly name is neither of those. The app project is unclaimed, and that is now an error by default, so the sample throws. Before this change it was a warning. Impact: the first example of the check fails under the new default. Fix: add the app project to the sample model, for example .Package("App").BoundTo("App").Done() with the Depends lines it needs.

### M3 — Severity: nit — Status: open

- Axis: general
- Location: source/timewarp-muundo-conformance/conformance-check-result.cs:91

Opportunity (documentation drift). BuildErrors now adds a line for each accepted path that matches no unlisted project, but the HasErrors summary and the file's Design region list what fails the check and do not mention it. Trigger (produced): a caller leaves a stale entry in AcceptedUnlistedPaths. HasErrors is true, and the documented causes do not include the reason. Impact: the public XML docs and the Design region, which is an intent source, are incomplete for the rule this change adds. Fix: add one sentence to both saying that an accepted path that matches no unlisted project always fails the check.

## Reviewer summary

I reviewed the task 033 change at bc87def. The code does what the card asks, and I found no bugs. Three documentation findings are open, so this round asks for a fix pass.

What holds:
- Each unclaimed name now carries a kind, and names are tracked by name and kind.
- An unclaimed project fails the check by default.
- The unlisted-project switch is replaced by a list of accepted files and folders, and an entry that matches nothing fails the check.
- This repository's model names all five packages, the two outside packages and the five test projects. The dependencies it declares match the project files.
- The restated goal matches the task.

What is open:
- M1 (suggestion): a readme sentence still says an unclaimed name is only a warning. The new paragraph below it says the opposite for projects.
- M2 (nit): the readme sample checks an app project that its own model does not name, so the sample would now fail.
- M3 (nit): the XML docs on `HasErrors` and the Design region leave out the new failure for an accepted path that matches nothing.

I ran no build, tests or audit. The recorded results cover the change: the build passed with 0 errors, all 17 conformance tests passed, and the audit had 0 failures. I added a short review note to `work.md`; its disposition is pending the fix pass.

Callers that set either old boolean option must migrate. `work.md` records this as intentional.

## Reviewer detail

fix pass needed for open findings M1, M2, M3
