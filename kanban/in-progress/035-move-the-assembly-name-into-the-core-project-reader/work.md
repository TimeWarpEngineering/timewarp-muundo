## Session

- Implementation by Codex in ganda session 478528 on 2026-12-27.
- Implement oracle: implemented by implementer-codex (codex, vendor openai, model gpt-6.3-astra), session not reported, max-turns uncapped (no --max-turns flag; bound 500), Done — 2026-12-27T02:10:22Z

## Goal (implementer restatement)

- Move the assembly name into the core project reader.
- Depends on 031.
- RR-conformance-07: Assembly names have a second, internal project-file reader. Move the fact to core.
- Fill the name on `ProjectSetEntry` in the one project reader and delete `assembly-names.cs`.
- Consumers then read it from `ListProjects`.
- The core reader does not resolve MSBuild properties. It reports the reference and fails the check.
- Check that each place still looks as described before changing it. The review read snapshot 720d86197.
- Change only what this card names. Stop before a release.

## Notes

Confirmed that conformance rereads project XML and the nearest Directory.Build.props after core has already walked the imports.

## Results

Core now reads the assembly name alongside project and package references and exposes it through `SolutionReader.ListProjects`. Conformance uses `ProjectSetEntry.AssemblyName` and no longer parses project XML. The last unconditional, nonempty declaration wins in import order. A missing declaration defaults to the project file stem. An unresolved property leaves the name null and fails conformance with the declaration's text, file and line.

### How to validate

- Smoke by listing a project that imports a shared assembly name and overrides it locally. Expect the project override and the referenced project's inherited name, with graph nodes still named by file stem.
- Smoke by checking the unresolved fixture. Expect the assembly name and project reference in the failure message. The unresolved package remains a warning.
- `./bin/dev build` passed with 973 warnings and zero errors.
- `dotnet run --file tests/timewarp-muundo-tests/solution-reader.list-projects.cs` passed all 7 tests.
- `dotnet run --file tests/timewarp-muundo-conformance-tests/solution-conformance.check.cs` passed all 17 tests.
- `ganda repo audit --fix` passed 48 checks with zero failures. Advisory warnings cover build code style, CI coverage and the unmatched `_Imports.cs` path in `.editorconfig`.
