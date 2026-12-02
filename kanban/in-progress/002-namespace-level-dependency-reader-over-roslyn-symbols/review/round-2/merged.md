# Round 2 — merged findings
**Date:** 2026-12-03
**Sources:** general

## Counts

| Severity | open | fixed | wontfix |
|----------|------|-------|---------|
| bug | 0 | 1 | 0 |
| suggestion | 0 | 3 | 0 |
| nit | 0 | 2 | 0 |

## Issues

### M1 — Severity: bug — Status: fixed
- File: source/timewarp-muundo-roslyn/namespace-use-walker.cs:109
- Description: Left of a qualified name, array rank sizes, and function-pointer parameters were not walked.
- Disposition notes: Fixed in `4f3040f`. Walker visits `qualified.Left`, rank specifiers, and
  function-pointer parameters; fixture lines for Iota, Mu, Kappa, Sigma, and Nu are asserted.

### M2 — Severity: suggestion — Status: fixed
- File: source/timewarp-muundo-roslyn/namespace-use-walker.cs:49
- Description: `var` produced an edge to the inferred type.
- Disposition notes: Fixed in `4f3040f`. `var` is skipped; `Beta -> Theta` count 2 pins it; Design region
  and readme state the rule.

### M3 — Severity: suggestion — Status: fixed
- File: kanban/in-progress/002-namespace-level-dependency-reader-over-roslyn-symbols/task.md
- Description: `./bin/dev test` was not recorded.
- Disposition notes: Fixed. `## Results` records 13 + 12 = 25 passed, 0 failed.

### M4 — Severity: suggestion — Status: fixed
- File: tests/timewarp-muundo-roslyn-tests/fixtures/uses/app/types.cs
- Description: Fixture gaps for body uses, the M1 shapes, and the `packageFolders` branch.
- Disposition notes: Fixed in `4f3040f`. Named `new`, static access, `typeof`, cast, `is`, `catch`, generic
  method argument, and the M1 shapes are in the fixture with counts asserted; `packageFolders` is covered by
  `source-package-files.try-get-id.cs`.

### M5 — Severity: nit — Status: fixed
- File: source/timewarp-muundo-roslyn/namespace-use-walker.cs:301
- Description: A field or event-field type use was attributed to the containing type.
- Disposition notes: Fixed in `4f3040f`. First declarator is used; `Beta.Dog.Box` and `Beta.Dog.Rung`
  asserted.

### M6 — Severity: nit — Status: fixed
- File: source/timewarp-muundo-roslyn/namespace-reader.cs:151
- Description: SDK documents under `obj/` were kept when generated code was excluded.
- Disposition notes: Fixed in `4f3040f`. Documents under the project's `obj/` count as generated; the test
  shows the `<global> -> System.Runtime.Versioning` edge present when included and absent when excluded.

## New findings

None.

## Duplicates / conflicts

- None. Single reviewer (general).

## Evidence

- No screenshots were listed for this review; none viewed. The change has no UI.

## Checks against the goal

- Restatement vs task: no misread. The fix pass extended the restatement with the M1 shapes, the `var` rule,
  first-declarator naming, and the `obj/` rule; each is a narrowing or clarification consistent with the
  task's "generic arguments and types named in method bodies" and "generated code can be excluded".
- Files stay under 500 lines (walker 331). The core package still has no Roslyn reference.
- No gates and no targeted command were run by the reviewer; verification was by reading the diff, the
  fixture, the asserted counts, and the recorded `## Results`.
