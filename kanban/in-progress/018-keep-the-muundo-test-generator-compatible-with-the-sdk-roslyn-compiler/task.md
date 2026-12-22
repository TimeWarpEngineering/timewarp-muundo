# Keep the Muundo test generator compatible with the SDK Roslyn compiler

## Description

Keep the compiler-hosted generator in the Muundo Roslyn test fixture within the Roslyn version provided by the selected SDK. The unfiltered NuGet refresh proposes changing the central Microsoft.CodeAnalysis.CSharp pin from 5.12.0 to 5.13.0. The fixture generator uses this direct pin and the fixture app loads the generator through an Analyzer project reference. The fixture is restored and built separately by the Muundo Roslyn tests. The current SDK compiler is Roslyn 5.12, which can reject analyzers compiled against 5.13 with CS9057.

Use the `package-pin-currency.ceiling` policy established by SourceGenerators task 061. Begin with the exact `Microsoft.CodeAnalysis.CSharp=sdk-roslyn` ceiling in `.editorconfig` under `[ganda.audit]`. The shipped Muundo Roslyn project uses Microsoft.CodeAnalysis.CSharp.Workspaces and Microsoft.CodeAnalysis.Workspaces.MSBuild as runtime libraries. Leave those workspace pins eligible for updates unless a build or restore demonstrates that the runtime project and compiler-hosted fixture cannot keep independent versions.

## Checklist

- [x] Add the SDK Roslyn ceiling for the compiler-hosted fixture's direct Microsoft.CodeAnalysis.CSharp pin.
- [x] Verify a fresh Roslyn package scan excludes the incompatible core upgrade and still lists eligible runtime workspace updates.
- [x] Verify the isolated fixture restore/build and Muundo Roslyn tests. Check the runtime workspace pair at the proposed versions together in a temporary validation diff for NU1605 and exact-version dependency conflicts, then discard that validation diff. Document any evidence that justifies expanding the ceiling.
- [x] Run the repo audit and record the results.

## Session

- Created: 01a298f1-c3b6-74d3-bd0e-a36f0d16333c (2026-12-22)

## Notes

- Fixture projects: `tests/timewarp-muundo-roslyn-tests/fixtures/generated/{app,generator}`.
- Fixture setup and generated-tree tests: `tests/timewarp-muundo-roslyn-tests/namespace-reader.generator.cs`.
- Runtime workspace dependencies: `source/timewarp-muundo-roslyn/timewarp-muundo-roslyn.csproj`.
