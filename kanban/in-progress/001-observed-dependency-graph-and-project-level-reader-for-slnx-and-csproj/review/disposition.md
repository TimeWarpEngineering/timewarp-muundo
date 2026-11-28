# Disposition — task 001

> **Reopened by round 3 (2026-11-29).** Round 3 (effort 3, general) raised M9, a suggestion,
> and it is open. This round 2 disposition no longer holds. A new disposition is written
> after the M9 fix pass and the next round. See `review/round-3/merged.md`.

**Date:** 2026-11-29
**Outcome:** accepted-exceptions
**Rounds:** 2
**Final open count:** 0

## Summary

Round 1 (effort 3, general) raised 2 bugs, 2 suggestions, and 3 nits. The fix pass in
ec3db76 fixed all seven. Round 2 (effort 2, general) checked those fixes against the delta
and raised one new nit, M8: after the fixture was extended, no test checks that resolved
packages stay off `UnknownPackageKinds`. M8 was accepted as an exception. Final: 7 fixed,
1 wontfix, 0 open.

## Exception log

| ID | Severity | Rationale | Decided by |
|----|----------|-----------|------------|
| M8 | nit | The fixture change is stated in Results, so this is not a silent weakening. The unknown entry is added only on the classify-failed branch, which the existing kind assertions exclude for resolved packages. A third round costs more than a one-line guard is worth. | review oracle (round 2) |

## Escalations

- None.
