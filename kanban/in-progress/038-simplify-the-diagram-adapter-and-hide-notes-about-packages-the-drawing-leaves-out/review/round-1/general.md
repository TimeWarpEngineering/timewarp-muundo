# Review round 1 — general

Written by the host from review/round-1/verdict.json.

- Scope reviewed: 09a34d3805bd208662b1de0f62725f1a1b0924bf..972b321b175844494101d64beed6062e02511b37
- Round: 1
- Axis: general
- Reviewer: reviewer-claude (claude-opus-5-6)
- Answer: Done

## Findings


### M1 — Severity: nit — Status: wontfix

- Location: source/timewarp-muundo-dev-tools/observed-package-reader.cs:116

Opportunity. The Elements key is now `project:app`, and DevTools Diagrams beta.9 prints that key as the element's name. Trigger (produced): click any project in the observed package diagram. Impact: the element bar shows `project:app` and the deep link ends in `elements/project-app`; both were `app` before, so an old `elements/app` link reports no such element. The copied reference is unchanged. Fix: in timewarp-dev-tools, give an element a display name separate from its id, and use it in DiagramsPage.razor and DiagramRoute. Recurrence: a DevTools test that renders the element bar for a prefixed id. Rationale for wontfix: the card requires `kind:name` ids, and the viewport can only match a name with a space through the full id, so a plain key here would break that click. The packages are beta, breaking changes are allowed, and the fix belongs in another repository. No follow-up task has been filed.

## Reviewer notes

Reviewed the full diff from 09a34d3 to 972b321 against the card, the goal restatement and the source findings in task 020. Also read the packaged DevTools Diagrams beta.9 viewport script and the DevTools code that reads the Elements keys.

Correctness: ids are unique because they come from the node's kind and name. Parents are added before their children, and a project named like its folder still gets a separate parent. Edge ends resolve through the same keys as before. The unresolved-reference filter uses the existing Project kind, which the conformance check also uses.

Click path: the viewport tries the full data-id before its parts, so names with spaces work. A new test checks that the SVG id equals the Elements key for `My App`. The remaining effect is the prefixed name on the DevTools page, recorded as M1.

Deletions: the id search loop, the draft type, the CSS classes and the two options are gone. A search of the organization's checked-out repositories found no other use of the CSS classes.

Tests: the changed expectations follow the stated id and note changes. The one deleted test covered the deleted options, as the card asked. After normalizing prefixes and classes, six snapshots are identical and three differ only in the order of the package node.

The recorded Results cover the build, the three affected test files, a browser click check and the audit. I did not rerun them.
