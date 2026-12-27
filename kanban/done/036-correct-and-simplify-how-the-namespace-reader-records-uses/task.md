# Correct and simplify how the namespace reader records uses

## Description

The repository review found the problems below. This task fixes them together.

## Depends on

- 030

## Decisions

- Not yet. The limit is written down.

## Checklist

- [x] **RR-roslyn-05:** Extension method calls and `using static` members are not edges, and nothing says so.
- [x] **RR-roslyn-06:** The solution filter matches a namespace name, so framework types pass it.
- [x] **RR-roslyn-09:** Evidence for Razor code points at a generated file.
- [x] **RR-roslyn-10:** Delete the two exclusion options that nothing sets.

## What to do

Delete the two unused options first, because that removes code the other changes would touch. Then decide the filter by
the used type's source location, and use the mapped line for Razor code. For RR-roslyn-05, state the limit in the Design
region and the readme. If Q5 is answered yes, widen the walk instead.

## Findings

### RR-roslyn-05

- **Where:** `source/timewarp-muundo-roslyn/namespace-use-walker.cs:180-182` and `:234-259`
- **Fix:** record the containing type when a simple name binds to a static member, or a call binds to an extension
  method, declared outside the current type. If the limit stays, state it in the Design region and the readme.

### RR-roslyn-06

- **Where:** `source/timewarp-muundo-roslyn/namespace-graph-builder.cs:87`;
  `source/timewarp-muundo-roslyn/namespace-read-options.cs:5-6` and `:16-19`
- **Fix:** decide by the used type: keep the edge when the type has a source location. The namespace name is then not
  needed for the filter.

### RR-roslyn-09

- **Where:** `source/timewarp-muundo-roslyn/namespace-use-walker.cs:196-202`
- **Fix:** use `GetMappedLineSpan` and take the file from it when a mapping exists.

### RR-roslyn-10

- **Where:** `source/timewarp-muundo-roslyn/namespace-read-options.cs:21-31`;
  `source/timewarp-muundo-roslyn/namespace-reader.cs:126-128` and `:145-175`;
  `source/timewarp-muundo-roslyn/source-package-files.cs:85-104`
- **Fix:** delete both options, their helpers, and their tests. A caller can already filter edges by `SourcePackageId`.

## Constraints

- Check that each place still looks as described before changing it. The review read snapshot 720d86197.
- Change only what this card names. Stop before a release.

## Session

- Created: 7ef948fc-fb79-4fad-a956-513f8ad91c1d (2026-12-26), from CodeAlta session 01a2a7af-473b-7716-8c09-1d6a65247058

## Notes

Steven asked on 2026-12-26 to file the recommendations of the finished repository reviews, with the suggested answers, and to start them. This card is recommendation T15 of the repository review in task 020. The evidence is in `repo-review/boundaries/` there, and the final wording in `repo-review/disposition.md`.
