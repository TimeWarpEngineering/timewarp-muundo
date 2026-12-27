## Session

- Fix pass 2 on 2026-12-27 integrated origin/master (67d2900) into task 035. Kept task 032’s internal result constructor and added unresolved assembly names to its error list.
- Implementation by Codex in ganda session 478528 on 2026-12-27.
- Implement oracle: implemented by implementer-codex (codex, vendor openai, model gpt-6.3-astra), session not reported, max-turns uncapped (no --max-turns flag; bound 500), Done — 2026-12-27T02:10:22Z
- Reviewer: Grok review oracle (effort 2, roster general), session not reported, 2026-12-27. Round 1, disposition clean.
- Review oracle: review by reviewer-grok (grok, vendor xai, model grok-4.7, response model grok-4.7-build), session 01a2b543-f2ac-7d93-9d1f-61983b021451, max-turns 120, artifacts verdict.json — 2026-12-27T02:18:35Z
- Implement oracle: implement-fix-2 by implementer-codex (codex, vendor openai, model gpt-6.3-astra), session not reported, max-turns 500, Done — 2026-12-27T02:25:19Z
- Conflict: ci found origin/master (344f41dc2) conflicting in source/timewarp-muundo-conformance/conformance-check-result.cs; implement merges that commit and resolves (try 1 of 2) — 2026-12-27T02:21:10Z
- Reviewer: Grok review oracle (effort 2, roster general), session not reported, 2026-12-27. Round 2, disposition clean.

## Goal (implementer restatement)

- Move the assembly name into the core project reader.
- Depends on 031.
- RR-conformance-07: Assembly names have a second, internal project-file reader. Move the fact to core.
- Fill the name on `ProjectSetEntry` in the one project reader and delete `assembly-names.cs`.
- Consumers then read it from `ListProjects`.
- The core reader does not resolve MSBuild properties. It reports the reference and fails the check.
- Check that each place still looks as described before changing it. The review read snapshot 720d86197.
- Change only what this card names. Stop before a release.

## Review

- Round 1: Done
- Round 2: Done
## Notes

Confirmed that conformance rereads project XML and the nearest Directory.Build.props after core has already walked the imports.

## Results

Core now reads the assembly name alongside project and package references and exposes it through `SolutionReader.ListProjects`. Conformance uses `ProjectSetEntry.AssemblyName` and no longer parses project XML. The last unconditional, nonempty declaration wins in import order. A missing declaration defaults to the project file stem. An unresolved property leaves the name null and fails conformance with the declaration's text, file and line.

### How to validate

- Smoke by listing a project that imports a shared assembly name and overrides it locally. Expect the project override and the referenced project's inherited name, with graph nodes still named by file stem.
- Smoke by checking the unresolved fixture. Expect the assembly name and project reference in the failure message. The unresolved package remains a warning.
- `./bin/dev build` passed with 175 warnings and zero errors after integration.
- `dotnet run --file tests/timewarp-muundo-tests/solution-reader.list-projects.cs` passed all 7 tests.
- `dotnet run --file tests/timewarp-muundo-conformance-tests/solution-conformance.check.cs` passed all 17 tests after integration.
- `dotnet run --file tests/timewarp-muundo-conformance-tests/solution-conformance.failures.cs` passed both tests after integration.
- `ganda repo audit --fix` passed 48 checks with zero failures. Advisory warnings cover build code style, CI coverage and the unmatched `_Imports.cs` path in `.editorconfig`.

### Review disposition

- Round 1, effort 2, roster: general. No findings. Disposition clean.
- Round 2, effort 2, roster: general. Reviewed `fedff45..be32361` (merge of origin/master at `67d2900` into the assembly-name reader). No findings.
- Counts: bug 0 open / 0 fixed / 0 wontfix; suggestion 0; nit 0. Final open count: 0.
- Disposition: clean. The implementer restatement matches the task. No misread.
- Paths: `review/review-framework.md`. The host renders `review/round-2/general.md`, `review/round-2/merged.md`, and `review/round-2/verdict.json` from this round. Round 1 files stay as written.
