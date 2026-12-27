# Review round 1 — merged

Written by the host from review/round-1/verdict.json.

- Scope reviewed: 09a34d3805bd208662b1de0f62725f1a1b0924bf..972b321b175844494101d64beed6062e02511b37
- Round: 1
- Axis: merged
- Reviewer: reviewer-claude (claude-opus-5-6)
- Answer: Done
- Sources: general

## Counts

| Severity | open | fixed | wontfix |
|----------|------|-------|---------|
| bug | 0 | 0 | 0 |
| suggestion | 0 | 0 | 0 |
| nit | 0 | 0 | 1 |

## Issues


### M1 — Severity: nit — Status: wontfix

- Axis: general
- Location: source/timewarp-muundo-dev-tools/observed-package-reader.cs:116

Opportunity. The Elements key is now `project:app`, and DevTools Diagrams beta.9 prints that key as the element's name. Trigger (produced): click any project in the observed package diagram. Impact: the element bar shows `project:app` and the deep link ends in `elements/project-app`; both were `app` before, so an old `elements/app` link reports no such element. The copied reference is unchanged. Fix: in timewarp-dev-tools, give an element a display name separate from its id, and use it in DiagramsPage.razor and DiagramRoute. Recurrence: a DevTools test that renders the element bar for a prefixed id. Rationale for wontfix: the card requires `kind:name` ids, and the viewport can only match a name with a space through the full id, so a plain key here would break that click. The packages are beta, breaking changes are allowed, and the fix belongs in another repository. No follow-up task has been filed.

## Reviewer summary

The change does what the card asks, and no finding is open. I recorded one nit as wontfix.

What I checked:
- RR-diagrams-02: the reader keeps only unresolved project references. The test and the readme match.
- RR-diagrams-04: every node, parent and edge end uses `kind:name`. The id search loop, the draft type and the CSS classes are gone. The stereotype and the id prefix come from one place.
- RR-diagrams-05: `Title` and `Direction` are deleted with their test, and the readme says how to set them on the diagram. I found no remaining use of either option in this repo.
- Clicking a project: the DevTools Diagrams beta.9 viewport script tries the full `data-id` first, so `project:My App` matches its key. The copied text still says `My App`.
- Snapshots: after removing the prefixes and CSS classes, six of the nine are identical to before. In `clean`, `clean-violation` and `props`, only the position of the package node in the file changed.

The nit (M1): after a click, the DevTools page shows `project:app` as the element name, and the deep link ends in `elements/project-app`. Both were `app` before, and the Results did not say so. The page prints the lookup key as the name, so showing the plain name needs a change in timewarp-dev-tools. No task has been filed for that.

I ran no build, tests or audit. The recorded Results cover the change: a passing build, 8, 13 and 9 passing tests, a Chromium click check, and an audit with zero failures. The goal restatement matches the task. I added the review disposition to work.md and left it unstaged.
