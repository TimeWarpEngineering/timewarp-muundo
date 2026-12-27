# Keep package uses and ordinary uses on separate namespace edges

## Description

The repository review found the problems below. This task fixes them together.

## Checklist

- [x] **RR-roslyn-04:** An edge is marked as a source-package edge when only some of its uses are.

## What to do

Add the package id to the edge key and to the duplicate rule and sort order of `ObservedGraph`. Use only the used type's
own package id. The drawing does not change, because it already merges such edges.

## Findings

### RR-roslyn-04

- **Where:** `source/timewarp-muundo-roslyn/namespace-graph-builder.cs:96-110`;
  `source/timewarp-muundo-roslyn/namespace-use-walker.cs:195`
- **Fix:** make the package id part of the edge key, so ordinary uses and package uses are two edges, each with its own
  evidence. Use only the used type's own id at line 195. `ObservedGraph` rejects two edges with the same pair and kind
  (`observed-graph.cs:85-97`), so its duplicate rule has to include the package id as well. That part belongs to `core`.

## Constraints

- Check that each place still looks as described before changing it. The review read snapshot 720d86197.
- Change only what this card names. Stop before a release.

## Session

- Created: 7ef948fc-fb79-4fad-a956-513f8ad91c1d (2026-12-26), from CodeAlta session 01a2a7af-473b-7716-8c09-1d6a65247058

## Notes

Steven asked on 2026-12-26 to file the recommendations of the finished repository reviews, with the suggested answers, and to start them. This card is recommendation T9 of the repository review in task 020. The evidence is in `repo-review/boundaries/` there, and the final wording in `repo-review/disposition.md`.
