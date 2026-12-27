## Session

- Implementation: 01a2b514-136c-7a52-a7d9-8fe2f8e3b0d4 (2026-12-27)
- Implement oracle: implemented by implementer-codex (codex, vendor openai, model gpt-6.3-astra), session not reported, max-turns uncapped (no --max-turns flag; bound 500), Done — 2026-12-27T01:23:46Z

## Goal (implementer restatement)

Correct and simplify how the namespace reader records uses
- **RR-roslyn-05:** Extension method calls and `using static` members are not edges, and nothing says so.
- **RR-roslyn-06:** The solution filter matches a namespace name, so framework types pass it.
- **RR-roslyn-09:** Evidence for Razor code points at a generated file.
- **RR-roslyn-10:** Delete the two exclusion options that nothing sets.

- Delete both options, their helpers, and their tests first.
- Keep the edge when the used type has a source location.
- Use `GetMappedLineSpan` and take the file from it when a mapping exists.
- State the limit in the Design region and the readme.

## Results

NamespaceReader now checks each target type for a source location before grouping uses. Framework types can no longer displace evidence or inflate counts when a project declares the same namespace. Generated code reports mapped source files and lines. The reader always includes generated and source-package code, and callers can filter edges by SourcePackageId. The readme and walker document the limit on extension calls and unqualified static members.

### How to validate

- Smoke by reading the generated fixture with the default options and with SolutionNamespacesOnly disabled.
- Expect app/Widget.razor line 42 for the mapped use. Only System.LocalMarker counts by default. Disabling the filter also counts System.DateTime.
- `./bin/dev build` passed with 50 warnings and 0 errors on the final incremental build.
- `dotnet run --file tests/timewarp-muundo-roslyn-tests/namespace-reader.generator.cs` passed 2 of 2 tests. Setup builds the emit-generator.cs fixture, which has no standalone Jaribu guard.
- `dotnet run --file tests/timewarp-muundo-roslyn-tests/namespace-reader.source-package.cs` passed 2 of 2 tests.
- `ganda repo audit --fix` passed 48 checks with 0 failures and 3 advisory warnings for build code style, CI coverage and the unmatched _Imports.cs pattern.
