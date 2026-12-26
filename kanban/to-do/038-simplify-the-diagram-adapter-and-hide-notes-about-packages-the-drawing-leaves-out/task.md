# Simplify the diagram adapter, and hide notes about packages the drawing leaves out

## Description

The repository review found the problems below. This task fixes them together.

## Checklist

- [ ] **RR-diagrams-02:** The DevTools diagram lists unresolved packages although it leaves packages out.
- [ ] **RR-diagrams-04:** Give every node a prefixed id and delete the loop that searches for unique ones.
- [ ] **RR-diagrams-05:** Delete the `Title` and `Direction` options.

## What to do

- Keep only unresolved project references in the notes.
- Use `kind:name` as every node id, and delete the search loop and the unused CSS classes. The snapshots change. Check
  that clicking a project in DevTools still works, above all for a name with a space.
- Delete the `Title` and `Direction` options.

## Findings

### RR-diagrams-02

- **Where:** `source/timewarp-muundo-dev-tools/observed-package-reader.cs:61-71`
- **Fix:** keep only `UnresolvedReferenceKind.Project`. Update the test at `observed-package-reader.read.cs:81-97`,
  which expects one of each, and the readme sentence at line 86.

### RR-diagrams-04

- **Where:** `source/timewarp-muundo-pele/package-diagram-writer.cs:162-212`, `:314-323`, and the `Add` calls at
  `:93`, `:96`, `:117-124`, and `:138`
- **Fix:** always use `kind:name` as the id. Delete `AssignIds` and `AddTo`, take the stereotype and the prefix from one
  place, and drop the CSS classes.

### RR-diagrams-05

- **Where:** `source/timewarp-muundo-pele/package-diagram-options.cs:30-37`;
  `source/timewarp-muundo-pele/package-diagram-writer.cs:42-50`
- **Fix:** delete both options and the test. A caller who wants them sets them on the result of `ToDiagram` and calls
  `PeleRenderer.RenderPackage` with the public `FontFamily` constant. An enum for the direction belongs in
  `timewarp-pele`.

## Constraints

- Check that each place still looks as described before changing it. The review read snapshot 720d86197.
- Change only what this card names. Stop before a release.

## Session

- Created: 7ef948fc-fb79-4fad-a956-513f8ad91c1d (2026-12-26), from CodeAlta session 01a2a7af-473b-7716-8c09-1d6a65247058

## Notes

Steven asked on 2026-12-26 to file the recommendations of the finished repository reviews, with the suggested answers, and to start them. This card is recommendation T18 of the repository review in task 020. The evidence is in `repo-review/boundaries/` there, and the final wording in `repo-review/disposition.md`.
