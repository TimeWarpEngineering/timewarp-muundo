# Round 2 — general
**Date:** 2026-12-03
**Scope reviewed:** fix-pass commit `4f3040f` (delta since round 1: `6df037c..4f3040f`): `namespace-use-walker.cs`,
`namespace-reader.cs`, `namespace-read-options.cs`, `timewarp-muundo-roslyn.csproj`, `readme.md`, the
`uses` fixture, and the read, generator, and new `source-package-files.try-get-id` tests; plus the updated
`task.md` restatement and `## Results`.

## Summary

The fix pass closes all six round-1 findings. The walker now walks the left of a qualified name, array rank
sizes, and function-pointer parameters; records a member access that binds to a type at the member-access
node (and skips the right-hand name so it is not counted twice); skips `var`; and names a field or event
field by its first declarator. `ExcludeGeneratedCode` now also drops project documents under the
project's `obj/`. Each change has a fixture line or test whose expected count would fail if the fix were
reverted. No new defects found in the delta.

## Re-verification of round-1 findings

- **M1 (bug) — fixed.** `namespace-use-walker.cs:109-113` visits `qualified.Left`; `:88-95` visits rank
  specifiers; `:125-131` visits function-pointer parameters (the return type is the last parameter in
  Roslyn's list, so it is covered). Fixture lines `LeftOfQualified` (Iota), `LeftArguments` (Mu),
  `RankSized` (Kappa, count 2 = field type + `new` element + `Kappa.Limits.Max`), `Stack` (Sigma, same
  shape through `stackalloc`), and `Pointer` (Nu) are asserted in `namespace-reader.read.cs`.
- **M2 (suggestion) — fixed.** `Visit` returns on `TypeSyntax { IsVar: true }` (`:49`) and
  `TryGetNamedType` repeats the guard (`:213`). `Beta -> Theta` count 2 pins it: the three named uses
  (return type, `Array.Empty<Theta.Made>` argument, `out Theta.Made`) count; `var hidden`, `foreach (var …)`
  and `out var` would have pushed it to 5. The deconstruction resolves to a `System` tuple and was never an
  edge under the solution filter. Design region and readme say so.
- **M3 (suggestion) — fixed.** `## Results` records `./bin/dev test`: timewarp-muundo-tests 13,
  timewarp-muundo-roslyn-tests 12, 0 failed (3 + 3 + 2 + 3 per-file runs plus 1 failures test = 12).
- **M4 (suggestion) — fixed.** The fixture adds named `new` (Rho, count 1), static member access (Tau,
  count 0, so no double count from the skipped right-hand name), `typeof` (Upsilon), cast (Phi, count 1),
  `is` (Chi), `catch` (Psi), and a generic method argument (Omega). `packageFolders` is covered by
  `CustomFolder_Should_ReturnThePackageId` and `AssetsFile_Should_SupplyThePackageFolders`, which writes a
  real `obj/project.assets.json` and reads it through `FoldersFor`.
- **M5 (nit) — fixed.** `FromSymbol` (`:301-313`) takes the first declarator's symbol at a
  `BaseFieldDeclarationSyntax`. Asserted: `Beta -> Epsilon` from `Beta.Dog.Box` (field) and `Beta -> Xi`
  from `Beta.Dog.Rung` (event field).
- **M6 (nit) — fixed.** `IsUnderProjectIntermediate` (`namespace-reader.cs:151-161`) treats documents under
  `<projectDir>/obj/` as generated; the option XML doc and Notes say so.
  `Excluded_Should_DropSdkDocumentsUnderObj` first asserts the `<global> -> System.Runtime.Versioning`
  edge exists with generated code included, then that it is gone when excluded while the checked-in
  `checked-in.g.cs` edge stays — so the test proves the change rather than passing vacuously.

## Delta scan

Traced by reading (no command run):

- `Gamma.Limits.Max`-style chains: the inner member access binds to the type and is recorded once; the
  leftmost identifier binds to a namespace and is dropped by `NamesAType`; the right-hand name is skipped.
- `Alpha.Box<Epsilon.Item>.Make()`: the inner member access records `Box`; the generic right-hand name still
  has its arguments visited.
- A nested type written `Outer.Inner` now records both `Inner` and `Outer` (left walk). Both are named in
  the source, the dedupe key includes the to-symbol, and the count is "every occurrence of the pair", so
  this is consistent with the stated rule, not a defect.
- `IsUnderProjectIntermediate` assumes the default `obj/` location. No project in this repo sets
  `UseArtifactsOutput` or `BaseIntermediateOutputPath`, and the restatement names `obj/` explicitly, so no
  finding.

## Issues

None.
