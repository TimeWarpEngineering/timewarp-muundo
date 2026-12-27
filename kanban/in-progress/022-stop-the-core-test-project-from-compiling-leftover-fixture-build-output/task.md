# Stop the core test project from compiling leftover fixture build output

## Description

The repository review found the problems below. This task fixes them together.

## Checklist

- [x] **RR-core-03:** Core test project compiles leftover fixture `obj` output.

## What to do

The shortest fix is the `Compile Remove="fixtures/**"` line that two other test projects already have. To cover new test
projects too, add `fixtures/**` to `DefaultItemExcludes` in `tests/Directory.Build.props` and delete the two copies. A
`Compile Remove` in that props file would do nothing, because the SDK adds its default files later.

Done when: the tests build with a leftover `fixtures/**/obj/*.AssemblyInfo.cs` file in place.

## Findings

### RR-core-03

- **Where:** `tests/timewarp-muundo-tests/timewarp-muundo-tests.csproj:10-12`
- **Fix:** add the same `Compile Remove` line.

## Constraints

- Check that each place still looks as described before changing it. The review read snapshot 720d86197.
- Change only what this card names. Stop before a release.

## Session

- Created: 7ef948fc-fb79-4fad-a956-513f8ad91c1d (2026-12-26), from CodeAlta session 01a2a7af-473b-7716-8c09-1d6a65247058

## Notes

Steven asked on 2026-12-26 to file the recommendations of the finished repository reviews, with the suggested answers, and to start them. This card is recommendation T1 of the repository review in task 020. The evidence is in `repo-review/boundaries/` there, and the final wording in `repo-review/disposition.md`.
