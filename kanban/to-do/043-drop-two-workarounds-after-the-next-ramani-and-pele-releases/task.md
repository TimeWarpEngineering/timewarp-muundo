# Drop two workarounds after the next Ramani and Pele releases

## Description

The repository review found the problems below. This task fixes them together.

## Depends on

- TimeWarpEngineering/timewarp-ramani#077
- TimeWarpEngineering/timewarp-pele#086

This waits for the next releases of `TimeWarp.Ramani` and `TimeWarp.Pele` with the tasks above in them. Steven decides about releases.

## Checklist

- [ ] **RR-uml-dsls-11:** A package violation does not say which observed edge caused it.
- [ ] **RR-diagrams-07:** The font pin is copied into seven places, and belongs in Pele.

## What to do

- **Change:** call the package check once and read the edge from each violation. Delete the copy of the font pin.

## Findings

### RR-uml-dsls-11

- **Where:** `P/package-violation.cs:7`; `P/package-conformance.cs:112-113`.
- **Fix:** add the `ObservedDependency` to `PackageViolation`. Muundo then makes one call and looks up the evidence by edge.

### RR-diagrams-07

- **Where:** `PinFont` and `FontFamily` in `SPELE/ramani-state-diagram.cs:64`, `CPELE/ramani-class-diagram.cs:47`, `IPELE/ramani-sequence-diagram.cs:43`, `UPELE/ramani-use-case-diagram.cs:42` and `PPELE/ramani-package-diagram.cs:59`; `source/timewarp-ramani-roslyn/pele-text.cs`; `source/timewarp-muundo-pele/observed-package-diagram.cs` in timewarp-muundo.
- **Fix:** in Pele, use the Arial family as the default when no measurer is given. All seven copies can then be deleted. If Pele must keep its default, make `RenderOptions` a record, so each copy is one `with` expression.

## Constraints

- Check that each place still looks as described before changing it. The review read snapshot b4d8a17c8.
- Change only what this card names. Stop before a release.

## Session

- Created: 7ef948fc-fb79-4fad-a956-513f8ad91c1d (2026-12-26), from CodeAlta session 01a2a7af-473b-7716-8c09-1d6a65247058

## Notes

Steven asked on 2026-12-26 to file the recommendations of the finished repository reviews, with the suggested answers, and to start them. This card is recommendation T29 of the repository review in TimeWarpEngineering/timewarp-ramani#057. The evidence is in `repo-review/boundaries/` there, and the final wording in `repo-review/disposition.md`.
