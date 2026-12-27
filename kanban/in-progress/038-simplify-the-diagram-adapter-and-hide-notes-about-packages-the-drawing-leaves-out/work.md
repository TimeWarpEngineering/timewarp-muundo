## Session

- Implementation: Codex task 038 (2026-12-27)
- Implement oracle: implemented by implementer-codex (codex, vendor openai, model gpt-6.3-astra), session not reported, max-turns uncapped (no --max-turns flag; bound 500), Done — 2026-12-27T01:38:07Z
- Review oracle: review by reviewer-claude (claude, vendor anthropic, model claude-opus-5-6, response model claude-opus-5-6), session 2586bf2b-063b-4fdd-b4c1-6f10b99ffc07, max-turns 120, artifacts verdict.json — 2026-12-27T01:40:38Z
- Implement oracle: implement-fix-2 by implementer-codex (codex, vendor openai, model gpt-6.3-astra), session not reported, max-turns 500, Done — 2026-12-27T01:43:25Z
- Conflict: ci found origin/master (61cd1db12) conflicting in source/timewarp-muundo-dev-tools/observed-package-reader.cs; implement merges that commit and resolves (try 1 of 2) — 2026-12-27T01:40:52Z

## Goal (implementer restatement)

- Simplify the diagram adapter, and hide notes about packages the drawing leaves out
- **RR-diagrams-02:** The DevTools diagram lists unresolved packages although it leaves packages out.
- **RR-diagrams-04:** Give every node a prefixed id and delete the loop that searches for unique ones.
- **RR-diagrams-05:** Delete the `Title` and `Direction` options.
- Keep only unresolved project references in the notes.
- Use `kind:name` as every node id, and delete the search loop and the unused CSS classes. The snapshots change.
- Check that clicking a project in DevTools still works, above all for a name with a space.
- Delete the `Title` and `Direction` options.
- Check that each place still looks as described before changing it. The review read snapshot 720d86197.
- Change only what this card names. Stop before a release.

## Review

- Round 1: Done
- Round 2: Done
## Notes

Fix pass 2 merged origin/master at 637ca0d61 (including 61cd1db12) into the task branch to clear the CI conflict. Kept unreadable-project warnings alongside the project-only filter and updated the incoming malformed-project test to expect the prefixed key `project:healthy`.

Confirmed the three findings against the claimed tree. The readme sentence had moved to line 97. The packaged DevTools viewport tries the full data-id before splitting it into tokens. Using that exact id in Elements preserves spaces and keeps the copied name free of the prefix.

## Results

DevTools now reports unresolved project references only and keeps missing-project warnings. The adapter builds Pele nodes directly with stable `kind:name` ids for nodes, parents and edge endpoints. This removes the collision search and unused CSS classes. Callers that used the removed `Title` or `Direction` options can set those properties on the diagram returned by `ToDiagram` before rendering with Pele.

### Review disposition

- Round 1, effort 2, roster `general`: `accepted-exceptions`. Counts: 0 open, 0 fixed, 1 wontfix (nit).
- Round 2, effort 1, roster `general`, on the merge with origin/master: `accepted-exceptions`. Final counts: 0 open, 0 fixed, 1 wontfix (nit, M1). No new findings.
- M1 (nit, wontfix, decided by the reviewer): after a click, the DevTools element bar shows `project:app` and the deep link ends in `elements/project-app`. Both were `app` before. The copied reference is unchanged. The page uses the `Elements` key as the shown name, so a plain name needs a change in timewarp-dev-tools.
- Files: `review/review-framework.md`, `review/round-1/` and `review/round-2/`.

### How to validate

- Smoke — Open a solution with a project named `My App`, an unresolved project reference and an unresolved package include. Click the project in the observed package diagram.
- Expect — The click copies `My App.csproj:1 — My App` for a root-level project. Only the project reference has an informational note.
- `./bin/dev build` passed after conflict resolution with 989 warnings and zero errors.
- `dotnet run --file tests/timewarp-muundo-dev-tools-tests/observed-package-reader.read.cs` passed all 9 tests after conflict resolution, including the unreadable-project warning and the rendered id and reference for a spaced project name.
- `dotnet run --file tests/timewarp-muundo-pele-tests/observed-package-diagram.to-diagram.cs` passed 13 tests.
- `dotnet run --file tests/timewarp-muundo-pele-tests/observed-package-diagram.render.cs` passed 9 tests after reviewing and updating the snapshots. All retained the same view boxes, labels and element counts.
- Chromium smoke passed with the packaged DevTools Diagrams beta.9 viewport in a local harness. Pointer events on a fixture SVG with `project:app` and a renamed `project:My App` selected both full ids and sent the expected references to a clipboard stub.
- `ganda repo audit --fix` passed 48 checks with zero failures and three warnings (build code style, CI coverage and written paths).
