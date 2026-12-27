# Review round 2 — general

Written by the host from review/round-2/verdict.json.

- Scope reviewed: 637ca0d61442fa38ad7c938b37116a3023ad5faf..8a06e0b48c1c060247431c671fac697f0ab3a90a
- Round: 2
- Axis: general
- Reviewer: reviewer-claude (claude-opus-5-6)
- Answer: Done

## Findings


### M1 — Severity: nit — Status: wontfix

- Location: source/timewarp-muundo-dev-tools/observed-package-reader.cs:134

Opportunity. The Elements key is now `project:app`, and DevTools Diagrams beta.9 prints that key as the element's name. Trigger (produced): click any project in the observed package diagram. Impact: the element bar shows `project:app` and the deep link ends in `elements/project-app`; both were `app` before, so an old `elements/app` link reports no such element. The copied reference is unchanged. Fix: in timewarp-dev-tools, give an element a display name separate from its id, and use it in DiagramsPage.razor and DiagramRoute. Recurrence: a DevTools test that renders the element bar for a prefixed id. Rationale for wontfix: the card requires `kind:name` ids, and the viewport can only match a name with a space through the full id, so a plain key here would break that click. The packages are beta, breaking changes are allowed, and the fix belongs in another repository. No follow-up task has been filed. Round 2: unchanged by the merge; only the line number moved.

## Reviewer notes

Reviewed the delta from 972b321 to 8a06e0b: the merge of origin/master 637ca0d and the kanban notes after it. Read the combined diff of the merge and compared the task's net change against master with the diff round 1 approved.

Conflict resolution: `observed-package-reader.cs` keeps the missing-project warnings, adds task 028's unreadable-project warnings, and keeps the filter to unresolved project references. The Design region describes all three. The Elements keys still use `project:name`.

Interaction with task 028: an unreadable project stays on the graph as a node, so its `project:name` id and Elements key still match. Unresolved references still carry the Project or Package kind that the filter reads.

Tests: the only added change is that the malformed-project test expects `project:healthy`. That follows the id change the card requires, and work.md says so, so it does not weaken the test. The test file holds 9 tests, which matches the recorded count.

Record: Results cover the build and the reader tests after the merge. They do not say whether the Pele tests, the browser check and the audit were rerun, but the merge changed no Pele source. The goal restatement still matches the card. No new findings.
