# Review round 1 — general

Written by the host from review/round-1/verdict.json.

- Scope reviewed: 637ca0d61442fa38ad7c938b37116a3023ad5faf..087d3375299130d5284d32cb81c9ae0b06ea3fdc
- Round: 1
- Axis: general
- Reviewer: reviewer-claude (claude-opus-5-6)
- Answer: Done

## Findings

No findings on this axis.

## Reviewer notes

Reviewed the full diff against the card, the restated goal, the Design regions and every in-repo caller. No findings.

Graph building: every project in the set is registered before any reference is read, so a plain TryAdd keeps the listed parent. The deleted 'two folders' throw could not be reached, because ProjectSetReader.AddUnique already rejects two projects with the same name.

ProjectSet ownership: the constructors are internal, and SolutionReadResult passes through the missing and unlisted lists. The lazy scan uses the final set of listed paths and is cached, so both views share one snapshot. That snapshot reflects the disk at first access, not at read time. The ProjectSet XML documentation says so and a new test covers it. SolutionConformance still reads the unlisted projects, and the DevTools reader never triggers the scan.

Package classification: the union returns either the source-only flag or a closed reason. Unknown packages still get an ordinary package edge. No code in the repo displayed the old reason sentences, so none needed rebuilding.

MissingProject.File: the conformance and DevTools callers are updated, and the comments and error message are corrected.

Tests: the removed Resolve assertions went with the deleted method. Invalid-input cases remain covered through Read, and the directory-preference test moved to ListProjects. No check was weakened.

Record: the recorded results cover the changed reader, conformance and DevTools paths. Pele and Roslyn test files are not listed and are left to CI. A trial merge with master has no conflicts.
