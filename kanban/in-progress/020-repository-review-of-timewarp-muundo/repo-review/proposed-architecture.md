# Proposed architecture

- Author: claude-opus-5-6 / 0bf2e399-42bc-477e-a0bb-a6c92d2aa7fe
- Compared with the observed diagram in `architecture.md`. T numbers are from `recommendations.md`.

**No reference between the five packages changes.** The observed graph has no cycle, leak, or forbidden edge, and no
finding asks for a new layout. What changes is which package owns some facts, which third-party packages Roslyn needs, and
what the checks cover.

## Proposed diagram

Solid arrows are today's edges E1 to E9. Dotted arrows are proposed, and only test code has them.

```mermaid
flowchart TD
  subgraph muundo["timewarp-muundo"]
    core["TimeWarp.Muundo"]
    roslyn["TimeWarp.Muundo.Roslyn"]
    conformance["TimeWarp.Muundo.Conformance"]
    pele["TimeWarp.Muundo.Pele"]
    devtools["TimeWarp.Muundo.DevTools"]
  end
  subgraph siblings["Sibling packages"]
    ramani["TimeWarp.Ramani.Packages"]
    twpele["TimeWarp.Pele"]
    diagrams["TimeWarp.DevTools.Diagrams"]
  end
  subgraph tests["Test code"]
    conformancetests["muundo-conformance-tests"]
    consumer1["packed consumer 1"]
    consumer2["packed consumer 2"]
  end
  roslyn -->|E1| core
  conformance -->|E2| core
  conformance -->|E3| roslyn
  conformance -->|E4| ramani
  pele -->|E5| core
  pele -->|E6| twpele
  devtools -->|E7| core
  devtools -->|E8| pele
  devtools -->|E9| diagrams
  conformancetests -.->|P1| pele
  consumer1 -.->|P2| conformance
  consumer2 -.->|P3| devtools
```

| Edge | From | To | Kind | Why | Task |
|------|------|----|------|-----|------|
| P1 | muundo-conformance-tests | Muundo.Pele | project | Test that the violations of a check can be drawn (RR-diagrams-01) | T11 |
| P2 | packed consumer 1 | Muundo.Conformance | package from `artifacts/packages` | Test the package the way a user gets it (RR-build-release-04, RR-roslyn-01) | T4 |
| P3 | packed consumer 2 | Muundo.DevTools | package from `artifacts/packages` | The same, for the other packages | T4 |

## Facts that change owner

| Fact | Owner today | Proposed owner | Task |
|------|-------------|----------------|------|
| A project file that could not be read (`ProjectReadFailure`) | Muundo.Roslyn | Muundo | T7 |
| The assembly name of a project | Muundo.Conformance, with its own reader | Muundo, on `ProjectSetEntry` | T14 |
| Sorted, distinct missing and unlisted projects | `ProjectSet` and `SolutionReadResult` | `ProjectSet` | T10 |
| Which references leave the project set | Nobody | Muundo, on the read result. Conformance fails on them | T5 |
| The observed edge behind a violation | Dropped by Muundo.Conformance | Muundo.Conformance, on the violation | T11 |

## Third-party packages

Muundo.Roslyn drops `Microsoft.Build.Locator` and its two compile-only references, `Microsoft.Build.Framework` and
`Microsoft.NET.StringTools` (T4). It keeps the Roslyn workspace packages. How the build host files reach a user is open
until the packed consumer passes.

## Constraints

| Rule | Today | After T12 |
|------|-------|-----------|
| R1 to R4 | Checked by this repository's own model | The same |
| R5, R6, R7: core does not reference Pele, Muundo.Pele does not reference Ramani, and neither references DevTools | Hold, but nothing checks them | Checked by the same model |
| G1: may Roslyn or Conformance reference Pele or DevTools? | Not written down | Forbidden, because the model names all five packages and declares only today's references |
| G2: must core stay free of Roslyn and other NuGet packages? | Not written down | Written in the core package's Design region. No finding proposes a check |

Status: complete
