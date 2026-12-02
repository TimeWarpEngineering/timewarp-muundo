# Round 1 — merged findings
**Date:** 2026-12-03
**Sources:** general

## Counts

| Severity | open | fixed | wontfix |
|----------|------|-------|---------|
| bug | 1 | 0 | 0 |
| suggestion | 3 | 0 | 0 |
| nit | 2 | 0 | 0 |

## Issues

### M1 — Severity: bug — Status: open
- File: source/timewarp-muundo-roslyn/namespace-use-walker.cs:89
- Description: The walker stops at the outermost `TypeSyntax`, and `VisitOuterType` re-enters only
  a few children. It drops (1) generic arguments on the left of a qualified name
  (`List<Alpha.Animal>.Enumerator`, `Dictionary<Alpha.Key, int>.KeyCollection`), (2) array rank-size
  expressions (`new Alpha.Animal[Gamma.Limits.Max]`, `stackalloc`), and (3) function pointer
  parameter types (`delegate*<Alpha.Animal, void>`). Each is a generic-argument or body use the task
  says must produce an edge.
- Suggestion: Recurse into `QualifiedNameSyntax.Left` and visit generic arguments at every level;
  visit `ArrayTypeSyntax.RankSpecifiers` sizes; visit `FunctionPointerTypeSyntax` parameter types.
  Add a fixture line for each shape.
- Source: general
- Disposition notes:

### M2 — Severity: suggestion — Status: open
- File: source/timewarp-muundo-roslyn/namespace-use-walker.cs:185
- Description: `var` resolves to the inferred type through `GetSymbolInfo`, so `var x = F.Make();`,
  `foreach (var a in …)`, `out var`, and deconstruction record an edge to the inferred type's
  namespace with no type named. The walker Design region and `## Results` say a value that merely has
  a foreign type is not an edge.
- Suggestion: Skip `TypeSyntax { IsVar: true }`, or keep the edge and document the rule (Design,
  readme, Results). Pin it with a fixture line either way.
- Source: general
- Disposition notes:

### M3 — Severity: suggestion — Status: open
- File: kanban/in-progress/002-namespace-level-dependency-reader-over-roslyn-symbols/task.md:94
- Description: The task requires `./bin/dev test` to pass. `## Results` records `./bin/dev build`,
  the audit, and per-file `dotnet run --file` runs, but not `./bin/dev test`, which runs the four new
  test classes together in one Release MTP host (the CI path).
- Suggestion: Run `./bin/dev test` and record per-project pass counts under `### How to validate`.
- Source: general
- Disposition notes:

### M4 — Severity: suggestion — Status: open
- File: tests/timewarp-muundo-roslyn-tests/fixtures/uses/app/types.cs:58
- Description: Fixture gaps. Body uses are covered by one local declaration only (no named object
  creation, static member access, `typeof`, cast, `is`, `catch`, or generic method argument). The
  `packageFolders` (`obj/project.assets.json`) branch of `SourcePackageFiles` is never exercised; only
  the `.nuget/packages` fallback is. None of the M1 shapes is in a fixture.
- Suggestion: Extend `uses/app/types.cs` with those forms and the M1 shapes; add a source-package case
  that goes through `packageFolders` (or a focused test of `SourcePackageFiles.TryGetId` with a
  non-`.nuget` folder).
- Source: general
- Disposition notes:

### M5 — Severity: nit — Status: open
- File: source/timewarp-muundo-roslyn/namespace-use-walker.cs:227
- Description: For a field or event-field type, `FromSymbol` returns the containing type
  (`Beta.Dog`), not the field, because `FieldDeclarationSyntax` has no declared symbol.
- Suggestion: At a `BaseFieldDeclarationSyntax`, use the first `VariableDeclarator`'s declared symbol.
- Source: general
- Disposition notes:

### M6 — Severity: nit — Status: open
- File: source/timewarp-muundo-roslyn/namespace-reader.cs:130
- Description: MSBuild-generated project documents in `obj/` (`*.AssemblyInfo.cs`,
  `*.AssemblyAttributes.cs`) are not treated as generated, so `ExcludeGeneratedCode` keeps them; with
  the solution filter off they add `<global> -> System.Reflection` style edges.
- Suggestion: Treat project documents under the intermediate output path as generated, or state in
  the Notes and the option's XML doc that only source-generator output is excluded.
- Source: general
- Disposition notes:

## Duplicates / conflicts

- None. Single reviewer (general).

## Evidence

- No screenshots were listed for this review; none viewed. The change has no UI.

## Checks against the goal

- Restatement vs task: no misread. The restatement adds `using static`, the earliest-occurrence order,
  and the directory input; all are consistent with the task.
- Core package: no Roslyn or MSBuild reference added to `source/timewarp-muundo`. Files are under 500
  lines (largest: `namespace-reader.cs`, 256).
- Verified by reading: `Beta -> Alpha` `AdditionalCount` 4 matches the fixture (base type, field
  generic, return, parameter, local); `using Zeta` / `using static Zeta.Unused` are skipped by the
  `UsingDirectiveSyntax` guard; dedupe key `(file, span, from, to, symbols)` makes a file compiled into
  two projects count once.
- No gates and no targeted command were run by the reviewer.
