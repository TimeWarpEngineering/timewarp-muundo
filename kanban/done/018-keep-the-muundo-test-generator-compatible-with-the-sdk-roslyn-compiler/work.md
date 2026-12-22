## Goal (implementer restatement)

Keep the Muundo test generator compatible with the SDK Roslyn compiler
Keep the compiler-hosted generator in the Muundo Roslyn test fixture within the Roslyn version provided by the selected SDK. The unfiltered NuGet refresh proposes changing the central Microsoft.CodeAnalysis.CSharp pin from 5.12.0 to 5.13.0. The fixture generator uses this direct pin and the fixture app loads the generator through an Analyzer project reference. The fixture is restored and built separately by the Muundo Roslyn tests. The current SDK compiler is Roslyn 5.12, which can reject analyzers compiled against 5.13 with CS9057.
Use the `package-pin-currency.ceiling` policy established by SourceGenerators task 061. Begin with the exact `Microsoft.CodeAnalysis.CSharp=sdk-roslyn` ceiling in `.editorconfig` under `[ganda.audit]`. The shipped Muundo Roslyn project uses Microsoft.CodeAnalysis.CSharp.Workspaces and Microsoft.CodeAnalysis.Workspaces.MSBuild as runtime libraries. Leave those workspace pins eligible for updates unless a build or restore demonstrates that the runtime project and compiler-hosted fixture cannot keep independent versions.
- Add the SDK Roslyn ceiling for the compiler-hosted fixture's direct Microsoft.CodeAnalysis.CSharp pin.
- Verify a fresh Roslyn package scan excludes the incompatible core upgrade and still lists eligible runtime workspace updates.
- Verify the isolated fixture restore/build and Muundo Roslyn tests. Check the runtime workspace pair at the proposed versions together in a temporary validation diff for NU1605 and exact-version dependency conflicts, then discard that validation diff. Document any evidence that justifies expanding the ceiling.
- Run the repo audit and record the results.

## Session

- 2026-12-22, task 018, SDK 11.0.101.
- Implement oracle: implemented by implementer-codex (codex, vendor openai, model gpt-6.3-astra), session not reported, max-turns uncapped (no --max-turns flag; bound 500), Done — 2026-12-22T13:33:23Z
- Review oracle: review by reviewer-claude (claude, vendor anthropic, model claude-opus-5-6, response model claude-opus-5-6), session ade32b6f-5ff6-4b49-9c2e-87a9c9c4fdf6, max-turns 80, artifacts verdict.json — 2026-12-22T13:34:29Z

## Results

Limit the fixture generator's direct Microsoft.CodeAnalysis.CSharp pin to the selected SDK's Roslyn version so the compiler can load the analyzer. Both runtime workspace packages remain eligible for updates. The temporary 5.13.0 workspace upgrade built successfully with the fixture pin at 5.12.0, so the ceiling only covers the direct compiler package.

### How to validate

- Smoke — run `ganda nuget outdated --package 'Microsoft.CodeAnalysis.*' --no-cache` and the generator test below.
- Expect — SDK 11.0.101 selects 5.12.0 and defers CSharp 5.13.0 while offering 5.13.0 for both workspace packages. The scan confirmed this. The isolated fixture should build and expose the generated namespace edge unless excluded.
- Temporary validation — set both workspace pins to 5.13.0 together. `dotnet restore tests/timewarp-muundo-roslyn-tests/timewarp-muundo-roslyn-tests.csproj` and `./bin/dev build` passed without NU1605, NU1107 or NU1608. Runtime assets resolved Common, CSharp and both workspace packages to 5.13.0. Restored Directory.Packages.props and verified no diff.
- `./bin/dev build` passed with 993 warnings and zero errors on the original pins.
- `dotnet run --file tests/timewarp-muundo-roslyn-tests/namespace-reader.failures.cs` passed 1/1.
- `dotnet run --file tests/timewarp-muundo-roslyn-tests/namespace-reader.generator.cs` passed 3/3 including the separate generated.slnx restore and build in SetupOnce.
- `dotnet run --file tests/timewarp-muundo-roslyn-tests/namespace-reader.read.cs` passed 4/4.
- `dotnet run --file tests/timewarp-muundo-roslyn-tests/namespace-reader.source-package.cs` passed 2/2.
- `dotnet run --file tests/timewarp-muundo-roslyn-tests/source-package-files.try-get-id.cs` passed 3/3.
- `ganda repo audit --fix` passed 46 checks with zero failures and one ci-code-coverage warning. CI does not collect coverage.

### Review disposition

- Outcome: clean. One round, effort 1, roster general, reviewed at 6b6f6a7.
- Findings: 0 bug, 0 suggestion, 0 nit. None open, fixed or wontfix.
- Files: `review/review-framework.md` and `review/round-1/`.

## Review

- Round 1: Done
