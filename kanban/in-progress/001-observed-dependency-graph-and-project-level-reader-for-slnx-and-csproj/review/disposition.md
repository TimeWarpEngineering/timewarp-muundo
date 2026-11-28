# Disposition — task 001

**Date:** 2026-11-29
**Outcome:** accepted-exceptions
**Rounds:** 4
**Final open count:** 0

## Summary

Round 1 (effort 3, general) raised 2 bugs, 2 suggestions, and 3 nits (M1–M7). All seven
were fixed in ec3db76, and round 2 (effort 2) verified them. Round 2 raised one nit, M8,
which was accepted as an exception. Round 3 (effort 3) read the whole branch again and
raised one suggestion, M9: an `Include` holding an MSBuild property became a node. The fix
pass in 0d59714 leaves such a name off the graph and lists it on `UnresolvedReferences`.
Round 4 (effort 2) verified M9 as fixed and raised nothing new. Final: 8 fixed, 1 wontfix,
0 open.

## Exception log

| ID | Severity | Rationale | Decided by |
|----|----------|-----------|------------|
| M8 | nit | The fixture change is stated in Results, so this is not a silent weakening. The unknown entry is added only on the classify-failed branch, which the existing kind assertions exclude for resolved packages. A third round costs more than a one-line guard is worth. | review oracle (round 2) |

## Escalations

- None.
