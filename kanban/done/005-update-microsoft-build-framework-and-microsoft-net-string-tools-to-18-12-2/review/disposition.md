# Disposition — task 005

**Date:** 2026-12-03
**Outcome:** accepted-exceptions
**Rounds:** 1
**Final open count:** 0

## Summary

The change moves both MSBuild compile pins to 18.12.2 together and keeps `ExcludeAssets="runtime" PrivateAssets="all"`. The Notes record why 18.7.1 was not a compatibility ceiling. The packed `TimeWarp.Muundo.Roslyn` carries no MSBuild assemblies and no dependency on either package. Round 1 found no bugs. One suggestion (M1, no full `./bin/dev test` run recorded) is wontfix because CI runs the full suite and gates the merge.

## Exception log (if accepted-exceptions)

| ID | Severity | Rationale | Decided by |
|----|----------|-----------|------------|
| M1 | suggestion | The only product change is a compile-only reference. The reader tests that use MSBuild passed locally and under the CI RC3 SDK. CI runs `./bin/dev test` and gates the merge. | review oracle |

## Escalations

- None.
