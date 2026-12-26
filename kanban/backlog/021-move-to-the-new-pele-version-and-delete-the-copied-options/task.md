# Move to the new Pele version and delete the copied options

## Description

The repository review found the problems below. This task fixes them together.

## Depends on

- TimeWarpEngineering/timewarp-pele#064
- TimeWarpEngineering/timewarp-pele#077
- TimeWarpEngineering/timewarp-pele#079

This waits for the next release of `TimeWarp.Pele` with the tasks above in it. Steven decides about releases.

## Checklist

- [ ] **RR-sequence-package-01:** Edge between a package and one that contains it is hidden by its label; two such edges coincide.
- [ ] **RR-host-api-01:** `RenderOptions` cannot be copied with a change; eight hand-written copies.
- [ ] **RR-host-api-02:** Default measurer (Arial) and default font (sans-serif) do not match.
- [ ] **RR-host-api-03:** `Images` and `ImageSchemes` options have no effect.
- [ ] **RR-state-class-06:** Closed sets are plain text and numbers; a misspelled value draws something else.

## What to do

- Replace the copy in `observed-package-diagram.cs:131` and delete the font constant. Use the `Direction` enum.
- **Done when** a diagram with a labelled edge from a package to its container shows the whole line.

## Findings

### RR-sequence-package-01

- **Fix:** do what the state renderer does. Add one zero-size anchor per edge inside the container
  (`lib/diagrams/state/state-renderer.drawing.cs:334-364`) and extend the route to the container's border
  (`state-renderer.edges.cs:73-84`). Then delete `ClipStray` and `ClosestSide`.

### RR-host-api-01

- **Where:** `lib/render-options.cs:33`, `:75-98`
- **Fix:** declare `public sealed record RenderOptions`. `WithResolved` becomes
  `this with { Responsive = responsive, IconResolver = iconResolver }`, and each consumer copy becomes one `with`.

### RR-host-api-02

- **Where:** `lib/render-options.cs:24-26`, `lib/pele-renderer.cs:95`; the default font is at `lib/svg/theme.cs:115`
- **Fix:** when both options are unset, let `Render` resolve `FontFamily` to that Arial stack. With RR-host-api-01 it
  is one more value in the same `with`. The consumers then delete seven constants and seven `PinFont` methods.

### RR-host-api-03

- **Where:** `lib/render-options.cs:67`, `:71`; `lib/util/url.cs:58`, `:89-93`
- **Fix:** delete both options, `Url.ImageUrl`, `DefaultImageSchemes` and the probe line. A diagram that draws images
  can bring them back with its first caller.

### RR-state-class-06

- **Where:** `state/state-stmt.cs:34`; `state/state-note.cs:31`; `state/direction-stmt.cs:27`; `state/state-node.cs:37`,
  `:49`, `:51`; `state/state-edge.cs:45`; `class/class-db.cs:42-54`; `class/relation-end.cs:28`;
  `class/class-relation-ends.cs:29`; `class/class-member.cs:35`, `:37`, `:39`; `class/class-graph-builder.cs:98`, `:112`, `:268`
- **Fix:** public enums for the state type, the note position, the direction, the relation end, the line and the member
  kind. Make `EndMarker` the public relation end and delete `RelationEnd`, the five number constants and the marker table.
  Ramani has about 16 uses of the constants to change.

## Constraints

- Check that each place still looks as described before changing it. The review read snapshot 28e86b5a2.
- Change only what this card names. Stop before a release.

## Session

- Created: 7ef948fc-fb79-4fad-a956-513f8ad91c1d (2026-12-26), from CodeAlta session 01a2a7af-473b-7716-8c09-1d6a65247058

## Notes

Steven asked on 2026-12-26 to file the recommendations of the finished repository reviews, with the suggested answers, and to start them. This card is recommendation T19 of the repository review in TimeWarpEngineering/timewarp-pele#063. The evidence is in `repo-review/boundaries/` there, and the final wording in `repo-review/disposition.md`.
