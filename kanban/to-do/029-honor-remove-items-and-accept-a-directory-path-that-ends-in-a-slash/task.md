# Honor `Remove` items, and accept a directory path that ends in a slash

## Description

The repository review found the problems below. This task fixes them together.

## Checklist

- [ ] **RR-core-02:** `Remove` items are ignored, so removed references stay on the graph.
- [ ] **RR-core-11:** Constructed: a trailing slash defeats the preferred-solution rule.

## What to do

Make the evaluation order explicit first; today the project is read before its props. Ignore a `Remove` that has a
condition on it or on a parent. The trailing slash is a one-line change.

## Findings

### RR-core-02

- **Where:** `source/timewarp-muundo/project-file-reader.cs:63-71`
- **Fix:** when a project file or its targets hold a literal `Remove` with no `Condition` on it or its parents,
  drop the matching reference declared earlier in evaluation order. Conditional removes must stay ignored, as
  conditions are not evaluated:
  `timewarp-ganda/master/source/timewarp-ganda/editions/Directory.Build.targets:53-54` removes every reference, but
  only for one edition. The reader queues the project before the props
  (`project-file-reader.cs:28-30`), so declaration order has to be made explicit first.

### RR-core-11

- **Where:** `source/timewarp-muundo/project-set-reader.cs:62`
- **Fix:** apply `Path.TrimEndingDirectorySeparator` once in `ProjectSetReader.Read` (`:31`).

## Constraints

- Check that each place still looks as described before changing it. The review read snapshot 720d86197.
- Change only what this card names. Stop before a release.

## Session

- Created: 7ef948fc-fb79-4fad-a956-513f8ad91c1d (2026-12-26), from CodeAlta session 01a2a7af-473b-7716-8c09-1d6a65247058

## Notes

Steven asked on 2026-12-26 to file the recommendations of the finished repository reviews, with the suggested answers, and to start them. This card is recommendation T8 of the repository review in task 020. The evidence is in `repo-review/boundaries/` there, and the final wording in `repo-review/disposition.md`.
