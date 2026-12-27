# Review round 1 — general

Written by the host from review/round-1/verdict.json.

- Scope reviewed: 49ca2c64920158992742ba0f09a8db241dd5ade4..24f0167c5a2d18e2ae9e246d008461db8935b04e
- Round: 1
- Axis: general
- Reviewer: reviewer-grok (grok-4.7)
- Answer: Blocked

## Findings


### M1 — Severity: nit — Status: open

- Location: source/timewarp-muundo/graph-evidence.cs:6

Opportunity. GraphEvidence still says AdditionalCount is every later occurrence of the same namespace pair. Trigger (produced): the source-package fixture uses FromPackage.Local twice and FromPackage.Packed once, so the ordinary edge's AdditionalCount is 1 and the package edge's is 0. Impact: the Design region and the AdditionalCount parameter and property text describe a count the builder no longer keeps, so a reader treats the two edges as one pair. Fix: say the count is the later occurrences of that edge, and that a namespace use is grouped by the namespace pair and the source package id. Recurrence: the builder Design region already states that grouping; keep GraphEvidence's Design and public summaries in agreement with it.

## Reviewer notes

Reviewed the namespace builder, the use walker, ObservedGraph's sort and duplicate rule, the diagram merge, conformance's per-edge mapping, and the source-package fixture against RR-roslyn-04. The goal restatement matches the task. Package uses and ordinary uses are separate edges, each with its own evidence, and only the used type's package id is stored. ObservedGraph allows two edges that share ends and kind when the package ids differ, and orders by that id. The diagram writer was not changed and still draws one arrow for edges that share ends and kind. The recorded build, focused reader test, and audit cover the change. The remaining issue is GraphEvidence describing AdditionalCount as the rest of the namespace pair.
