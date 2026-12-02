# Round 1 — general
**Date:** 2026-12-03
**Scope reviewed:** branch `task/002-namespace-level-dependency-reader-over-roslyn` vs `master`
(commits 1d898e5, 0eca027, 6df037c): `source/timewarp-muundo-roslyn/**`, the core graph type
changes in `source/timewarp-muundo/`, `tests/timewarp-muundo-roslyn-tests/**` and fixtures,
`readme.md`, `Directory.Packages.props`, `timewarp-muundo.slnx`, and the task `## Results` record.

## Summary

The change adds `TimeWarp.Muundo.Roslyn` with `NamespaceReader.Read`, a syntax walker that records
type uses per namespace pair, a builder that keeps the earliest occurrence plus a count, source-package
and generated-tree recognition, and per-project failure reporting. The core package gains optional
fields on `ObservedNode`, `ObservedEdge`, and `GraphEvidence` and stays free of Roslyn. Structure is
clean and matches the restatement. The main defect is in the walker: it stops at the outermost
`TypeSyntax` and only re-enters a few known children, so some type names nested inside a type
syntax are never seen. Secondary themes: `var` produces edges the design says should not exist,
the recorded gates omit `./bin/dev test`, and a few branches have no fixture.

No gates were run by this reviewer. No targeted command was run.

## Issues

### Issue 1 — Severity: bug
- File: source/timewarp-muundo-roslyn/namespace-use-walker.cs:89
- Description: `Visit` returns at the outermost `TypeSyntax` and `VisitOuterType` only re-enters
  array element types, nullable/pointer/ref element types, tuple elements, and the type-argument list
  of the **rightmost** generic name. Three nested shapes are dropped:
  1. Generic arguments on the left of a qualified name. `List<Alpha.Animal>.Enumerator e;` or
     `Dictionary<Alpha.Key, int>.KeyCollection` is a `QualifiedNameSyntax` whose `Right` is a plain
     identifier, so `qualified.Left`'s `GenericNameSyntax` arguments are never visited and the
     `-> Alpha` edge is missing (the qualified name itself resolves to a `System.Collections.Generic`
     nested type).
  2. Array rank-size expressions. In `new Alpha.Animal[Gamma.Limits.Max]` the `ArrayTypeSyntax`
     carries the size expression in `RankSpecifiers`; only `ElementType` is visited, so the
     `Gamma.Limits` type name (a body use) is never recorded. Same for `stackalloc`.
  3. Function pointer types. `delegate*<Alpha.Animal, void>` falls to `default`; the pointer type
     has no containing namespace, so `RecordUse` returns and the parameter types are never visited.
  Requirement: "generic arguments, and types named in method bodies" each produce an edge.
- Suggestion: In `VisitOuterType`, for `QualifiedNameSyntax` recurse into `Left` (and visit generic
  arguments at every level), visit `ArrayTypeSyntax.RankSpecifiers` sizes with `base.Visit`, and
  visit `FunctionPointerTypeSyntax.ParameterList` parameter types. Add fixture lines for each shape.
- Status: open

### Issue 2 — Severity: suggestion
- File: source/timewarp-muundo-roslyn/namespace-use-walker.cs:185
- Description: `NamesAType` accepts any `TypeSyntax` whose symbol is an `ITypeSymbol`. For an
  implicitly typed `var` (`var x = Gamma.Factory.Make();`, `foreach (var a in animals)`, `out var`,
  `var (a, b) = …`) `GetSymbolInfo` on the `var` identifier returns the **inferred** type, so an edge
  to that type's namespace is recorded although no type is named. The walker Design region and
  `## Results` both say "a value that merely has a foreign type is not an edge", and the task says
  "types named in method bodies". The behaviour and the stated contract disagree.
- Suggestion: Skip `TypeSyntax { IsVar: true }` in `RecordUse`, or keep the edge and state the rule
  in the Design region, the readme, and `## Results`. Either way add a fixture line that pins it.
- Status: open

### Issue 3 — Severity: suggestion
- File: kanban/in-progress/002-namespace-level-dependency-reader-over-roslyn-symbols/task.md:94
- Description: The task requires `./bin/dev build`, `./bin/dev test`, and `ganda repo audit` to pass.
  `## Results` records `./bin/dev build`, the audit, and five per-file `dotnet run --file` runs, but
  not `./bin/dev test`. `./bin/dev test` runs `dotnet test` in Release on the solution, where the four
  new test classes run together in one MTP host (`JARIBU_MULTI`), the generator `SetupOnce` builds a
  fixture, and MSBuildLocator registers once per process. That is a different path from the per-file
  runs and it is the one CI uses. The record does not cover it.
- Suggestion: Run `./bin/dev test` and record its outcome (pass counts per project) under
  `### How to validate`.
- Status: open

### Issue 4 — Severity: suggestion
- File: tests/timewarp-muundo-roslyn-tests/fixtures/uses/app/types.cs:58
- Description: Coverage gaps against "fixtures that cover each kind of use":
  - Body uses are covered by one form only (a local declaration with target-typed `new()`). Object
    creation with a named type, static member access (`Gamma.Helper.Do()`), `typeof`, cast, `is`
    pattern, `catch (X)`, and generic method arguments (`Make<Alpha.Animal>()`) are not exercised.
  - `SourcePackageFiles.FoldersFor` / the `packageFolders` prefix branch of `TryGetId` is never hit:
    the source-package fixture has no `obj/project.assets.json`, so only the `.nuget/packages`
    fallback is tested. The Notes name `packageFolders` as the first recognition rule, and it is the
    only rule that works for a custom `NUGET_PACKAGES` folder.
  - None of the Issue 1 shapes are in a fixture.
- Suggestion: Extend `uses/app/types.cs` with the body forms above and the Issue 1 shapes, and add a
  source-package case whose package folder is reached through a checked-in or generated
  `project.assets.json` (or a unit test of `SourcePackageFiles.TryGetId` with a non-`.nuget` folder).
- Status: open

### Issue 5 — Severity: nit
- File: source/timewarp-muundo-roslyn/namespace-use-walker.cs:227
- Description: `FromSymbol` calls `GetDeclaredSymbol` on each ancestor. For a field or event-field
  type, the ancestors are `VariableDeclarationSyntax` and `FieldDeclarationSyntax`, which have no
  declared symbol (the declarator does), so the from-symbol is the containing type (`Beta.Dog`)
  rather than the field (`Beta.Dog.Box`). Methods and properties get the member. Evidence is less
  precise for fields only.
- Suggestion: When the walk reaches a `BaseFieldDeclarationSyntax`, use the declared symbol of its
  first `VariableDeclarator`.
- Status: open

### Issue 6 — Severity: nit
- File: source/timewarp-muundo-roslyn/namespace-reader.cs:130
- Description: `IsGenerated` treats a tree as generated only when it has no path, sits under
  `obj/…/generated/`, or is not a project document. MSBuild-generated documents in `obj/` that are
  project documents (`*.AssemblyInfo.cs`, `*.AssemblyAttributes.cs`, `*.GlobalUsings.g.cs`) are kept
  when `ExcludeGeneratedCode` is true. With `SolutionNamespacesOnly = false` they add
  `<global> -> System.Reflection` / `System.Runtime.Versioning` edges that no hand-written code
  causes. The Notes describe source generators only, so this is a scope question rather than a
  contract break.
- Suggestion: Either also treat project documents under the project's `IntermediateOutputPath`
  (`obj/`) as generated, or say in the Notes and the option's XML doc that only source-generator
  output is excluded.
- Status: open
