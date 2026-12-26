# Work record

## Notes

- Repository review state: `repo-review/state.md`. Inventory and observed architecture: `repo-review/inventory.md`, `repo-review/architecture.md`.
- Repository review findings: `repo-review/findings.md`. Coverage: `repo-review/coverage.md`.
- Repository review synthesis: `repo-review/synthesis.md`.
- Repository review disposition: `repo-review/disposition.md`.
- Repository review recommendations: `repo-review/recommendations.md`. Proposed architecture: `repo-review/proposed-architecture.md`.

## Session

- 2026-12-23 inventory unit: claude-opus-5-6 / 54dbff6c-14f3-4254-8ccc-7679c36107e6
- 2026-12-23 boundary `core` unit: claude-opus-5-6 / b19cac7c-1463-4456-baf6-a365a44d78dc
- 2026-12-23 boundary `conformance` unit: claude-opus-5-6 / a26e02bd-9f9d-45a2-bb17-7e9aa87b239d
- 2026-12-23 boundary `roslyn` unit: claude-opus-5-6 / 6c7511f4-f001-444e-acc1-6c9dab4a5a80
- 2026-12-23 boundary `build-release` unit: claude-opus-5-6 / 440b0c5d-10fd-4939-bfd4-87949f252c3e
- 2026-12-23 boundary `diagrams` unit: claude-opus-5-6 / 9ebe1e94-4dc5-4e33-ac1f-ec71d45d3600
- 2026-12-23 synthesis unit: claude-opus-5-6 / 0c3062e0-dbf8-4e8b-b59d-6f42177352c8
- 2026-12-23 challenge round 1: grok-4.7 / 4179438f-6d3b-5c49-92bc-a569d69ac5df — `repo-review/challenge/round-1/grok-4.7-4179438f-6d3b-5c49-92bc-a569d69ac5df.md`
- 2026-12-23 challenge round 2 parked: grok-4.7 / 4179438f-6d3b-5c49-92bc-a569d69ac5df — same agent revised RR-core-01, RR-roslyn-01, and RR-roslyn-02; needs another model (`repo-review/state.md`)
- 2026-12-26 disposition unit: claude-opus-5-6 / 6b65dd40-1be2-49ff-a354-4d3a571f889f
- 2026-12-26 recommendations unit: claude-opus-5-6 / 0bf2e399-42bc-477e-a0bb-a6c92d2aa7fe

## Owner questions

### Owner question

| Q1 | Should the core reader resolve literal MSBuild properties, so that reading a single `.csproj` also follows references that start with `$(SourceDirectory)`? | No. Report the reference and fail the check | T5, T14 |

Answer: No. The core reader does not resolve MSBuild properties. It reports the reference and fails the check. (suggested answer, taken on Steven's request of 2026-12-26)

### Owner question

| Q2 | Do you still want an option to choose the build configuration for the check, once the project-level check exists? | No. Wait until a model with a namespace rule needs it | T25 |

Answer: No option for the build configuration. It comes when a model with a namespace rule needs it. (suggested answer, taken on Steven's request of 2026-12-26)

### Owner question

| Q3 | Should the 993 TWA0053 and TWA0023 warnings be fixed in the code, or should the two rules be turned off with a reason? | Leave them as warnings | T20 |

Answer: The TWA0053 and TWA0023 warnings stay warnings for now. (suggested answer, taken on Steven's request of 2026-12-26)

### Owner question

| Q4 | Should this repository reference Roslynator as ten sibling checkouts do, or should its unused settings be deleted? | Leave the settings as they are | T21 |

Answer: The unused Roslynator settings are deleted, as in timewarp-contracts. (suggested answer, taken on Steven's request of 2026-12-26)

### Owner question

| Q5 | Should calls to extension methods and members reached through `using static` count as namespace uses? | Not yet. Write the limit down | T15 |

Answer: Not yet. The limit is written down. (suggested answer, taken on Steven's request of 2026-12-26)

## Blocked

waiting on Steven: decisions recorded, ready to close
