## Session

- Implementation: 01a2b4f4-6352-74f1-88fd-704b773f4a3e (2026-12-27), uncapped.
- Implement oracle: implemented by implementer-codex (codex, vendor openai, model gpt-6.3-astra), session not reported, max-turns uncapped (no --max-turns flag; bound 500), Done — 2026-12-27T00:47:55Z
- Review oracle: review by reviewer-claude (claude, vendor anthropic, model claude-opus-5-6, response model claude-opus-5-6), session 9c36fec9-34c0-4689-8cd4-a81310953b38, max-turns 80, artifacts verdict.json — 2026-12-27T00:50:13Z

## Goal (implementer restatement)

- Honor `Remove` items, and accept a directory path that ends in a slash.
- RR-core-02: `Remove` items are ignored, so removed references stay on the graph.
- Make the evaluation order explicit first.
- When a project file or its targets hold a literal `Remove` with no `Condition` on it or its parents, drop the matching reference declared earlier in evaluation order.
- Conditional removes must stay ignored, as conditions are not evaluated.
- RR-core-11: Constructed: a trailing slash defeats the preferred-solution rule.
- Apply `Path.TrimEndingDirectorySeparator` once in `ProjectSetReader.Read`.
- Check that each place still looks as described before changing it.
- Change only what this card names. Stop before a release.

## Review

- Round 1: Done

## Notes

Confirmed that ProjectFileReader queued the project before props and skipped items without Include. ProjectSetReader passed the trailing separator to Path.GetFileName when choosing between solutions.

## Results

The reader now processes props, the project, and targets in order, following imports where they appear. Unconditional literal removals drop earlier matching package and project references. Conditional removals leave the graph intact, and a later include can restore a reference. Project set discovery now prefers the solution named after its directory even when the path ends in a separator.

### How to validate

- Smoke with `./bin/dev build`. Passed with 452 warnings and zero errors.
- Run `dotnet run --file tests/timewarp-muundo-tests/solution-reader.read.cs`. All 19 tests passed.
- Expect duplicate and imported packages removed by the project to disappear, a project removed by targets to produce no missing project, and conditional removes to preserve both packages. Expect the reintroduced package to point to the project's declaration.
- Expect `ListProjects` on a directory ending in a slash with two solutions to select the one named after the directory.
- `ganda repo audit --fix` passed with 47 checks passed, 0 failures and 4 warnings.

### Review disposition

- Round 1, effort 1, roster `general`, reviewed commit 8e09da7. Disposition: accepted-exceptions, 0 open.
- Counts: 0 bugs, 0 suggestions, 2 nits (both `wontfix`, constructed triggers that no organization repository has).
- M1: a `Remove` in a file reached through a conditional `Import`, or under `Otherwise`, is treated as unconditional.
- M2: the public `SolutionReader.Resolve` still fails on a trailing slash when a directory holds several `.slnx` files. The card limits the fix to `ProjectSetReader.Read`.
- Files: `review/review-framework.md` and `review/round-1/merged.md`.
