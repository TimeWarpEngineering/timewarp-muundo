# Give each core fact one owner, and delete the unused members

## Description

The repository review found the problems below. This task fixes them together.

## Depends on

- 026
- 028

## Checklist

- [x] **RR-core-05:** Delete unused `Resolve` and the four-argument result constructor.
- [x] **RR-core-06:** `ProjectSet` does not own its invariants, so they are repeated.
- [x] **RR-core-07:** `UnknownPackageKind.Reason` should be a closed enum.
- [x] **RR-core-08:** `MissingProject.SolutionFile` often holds a non-solution file.

## What to do

- `SolutionReadResult` holds the `ProjectSet` instead of copying its lists.
- The search for unlisted projects can then run only when a caller asks for it. The DevTools reader never does.
- Add all project nodes before reading references, so the flag, the branch, and the throw in `GraphAccumulator` can go.

## Findings

### RR-core-05

- **Where:** `source/timewarp-muundo/solution-reader.cs:93-123` and Design line `:14`;
  `source/timewarp-muundo/solution-read-result.cs:13-30`
- **Fix:** delete both. Move the "prefers the solution named after the directory" test to `ListProjects`, and drop
  the `Resolve` mention in `project-set-reader.cs:8`.

### RR-core-06

- **Where:** `source/timewarp-muundo/project-set.cs:28-57`; `source/timewarp-muundo/solution-read-result.cs:55-65`;
  `source/timewarp-muundo/solution-reader.cs:237-241` and `:273-296`
- **Fix:** make the `ProjectSet` and `ProjectSetEntry` constructors internal (no org code outside core constructs
  one). Have `SolutionReadResult` take the `ProjectSet` and expose its lists. Add all project nodes first, then read
  references with a plain `TryAdd`; the flag, the branch, and the throw go away. Delete the second `RelativeTo`.

### RR-core-07

- **Where:** `source/timewarp-muundo/unknown-package-kind.cs:13-29`; `source/timewarp-muundo/package-asset-index.cs:16`
  and `:49`; `source/timewarp-muundo/solution-reader.cs:193`
- **Fix:** an enum with `AssetsFileAbsent`, `AssetsFileUnreadable`, and `PackageAbsent`, with the sentence built where
  it is shown. `TryClassify` then returns one closed result and the fallback goes away.

### RR-core-08

- **Where:** `source/timewarp-muundo/missing-project.cs:15-41`; set at `source/timewarp-muundo/project-set-reader.cs:167`
- **Fix:** rename it to `File`, as on `UnresolvedReference` and `GraphEvidence`, and correct the comments and the
  "Solution line is 1-based" message.

## Constraints

- Check that each place still looks as described before changing it. The review read snapshot 720d86197.
- Change only what this card names. Stop before a release.

## Session

- Created: 7ef948fc-fb79-4fad-a956-513f8ad91c1d (2026-12-26), from CodeAlta session 01a2a7af-473b-7716-8c09-1d6a65247058

## Notes

Steven asked on 2026-12-26 to file the recommendations of the finished repository reviews, with the suggested answers, and to start them. This card is recommendation T10 of the repository review in task 020. The evidence is in `repo-review/boundaries/` there, and the final wording in `repo-review/disposition.md`.
