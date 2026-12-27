# Review round 1 — merged

Written by the host from review/round-1/verdict.json.

- Scope reviewed: 49ca2c64920158992742ba0f09a8db241dd5ade4..24f0167c5a2d18e2ae9e246d008461db8935b04e
- Round: 1
- Axis: merged
- Reviewer: reviewer-grok (grok-4.7)
- Answer: Blocked
- Sources: general

## Counts

| Severity | open | fixed | wontfix |
|----------|------|-------|---------|
| bug | 0 | 0 | 0 |
| suggestion | 0 | 0 | 0 |
| nit | 1 | 0 | 0 |

## Issues


### M1 — Severity: nit — Status: open

- Axis: general
- Location: source/timewarp-muundo/graph-evidence.cs:6

Opportunity. GraphEvidence still says AdditionalCount is every later occurrence of the same namespace pair. Trigger (produced): the source-package fixture uses FromPackage.Local twice and FromPackage.Packed once, so the ordinary edge's AdditionalCount is 1 and the package edge's is 0. Impact: the Design region and the AdditionalCount parameter and property text describe a count the builder no longer keeps, so a reader treats the two edges as one pair. Fix: say the count is the later occurrences of that edge, and that a namespace use is grouped by the namespace pair and the source package id. Recurrence: the builder Design region already states that grouping; keep GraphEvidence's Design and public summaries in agreement with it.

## Reviewer summary

Round 1 reviewed commit 24f0167c5a2d18e2ae9e246d008461db8935b04e against the task and the implementer restatement. Those match. Namespace uses are keyed by the pair and the used type's own package id, ObservedGraph sorts and rejects duplicates on that id, and the diagram writer still merges arrows that share ends and kind. The recorded build, the source-package reader test, and the audit cover that change. I did not re-run those gates. One open nit: GraphEvidence still says AdditionalCount is every later use of the namespace pair, while the builder now counts each package group on its own.

## Reviewer detail

fix pass needed for open findings M1
