# Repository review scope

- Trigger: ganda repo review (comprehensive), 2026-12-23
- Repository: TimeWarpEngineering/timewarp-muundo
- Source checkout: /home/steve/worktrees/github.com/TimeWarpEngineering/timewarp-muundo/master (branch master)
- Host task: 020 (kanban/to-do/020-repository-review-of-timewarp-muundo)

## Snapshot identity

- Reviewed revision: 720d861970a78b1878bd15872d0cc0c5b66a3fbd
- Local change identity: e69de29bb2d1d6434b8b29ae775ad8c2e48c5391
- Excluded host folder: kanban/to-do/020-repository-review-of-timewarp-muundo
- Host checkout (not the reviewed snapshot): /home/steve/worktrees/github.com/TimeWarpEngineering/timewarp-muundo/task-020-repository-review-of-timewarp-muundo at 1bdbf093cb2feb7df7c6222b87f2e4cce5ac49f0

Identity and changed paths are the Flow 253 identity and per-path commands, run in the source
checkout with `<sha>` = the reviewed revision and `<host>` = the excluded host folder.

## Changed paths

- none

## Boundaries

One unit per boundary, one reviewer each, in this order (highest risk first). The boundary list is
the unit list for the `boundary-review` phase. Paths are relative to the source checkout.

| Order | Slug | Paths | Tracked files | Why this rank |
|-------|------|-------|---------------|---------------|
| 1 | `core` | `source/timewarp-muundo/`, `tests/timewarp-muundo-tests/` | 25 source, 3 test, 59 fixture | Every other package builds on it. Hand-written `.slnx`, `.sln`, `.csproj`, `.gitignore`, and assets-file readers with many failure paths; the largest public API |
| 2 | `conformance` | `source/timewarp-muundo-conformance/`, `tests/timewarp-muundo-conformance-tests/` | 9 source, 2 test, 54 fixture | Decides whether a consumer's build passes. A missed edge is a silent pass |
| 3 | `roslyn` | `source/timewarp-muundo-roslyn/`, `tests/timewarp-muundo-roslyn-tests/` | 12 source, 7 test, 35 fixture | MSBuild workspace loading, async over sync, and the syntax walk that decides what a namespace use is |
| 4 | `build-release` | `tools/dev-cli/`, `.github/workflows/workflow.yml`, `.tools/`, root and `source/`, `tests/` `Directory.*.props`, `msbuild/`, `nuget.config`, `global.json`, `.editorconfig`, `BannedSymbols.txt`, `.gitignore`, `.envrc`, `.vscode/` | 10 dev CLI, about 17 config | Publishes to nuget.org; no test project covers it |
| 5 | `diagrams` | `source/timewarp-muundo-pele/`, `source/timewarp-muundo-dev-tools/`, `tests/timewarp-muundo-pele-tests/`, `tests/timewarp-muundo-dev-tools-tests/` | 9 source, 7 test, 9 snapshot | Drawing adapters: no judgment and no publish path. Two small packages, 772 source lines together |

Shared documents, compared last with the code by the boundary that owns the subject:

- `readme.md`: Solution reader section `core`; Namespaces `roslyn`; Package diagram and DevTools
  Diagrams provider `diagrams`; Conformance `conformance`; Install and Releasing `build-release`.
- `glossary.md`: `core`.

A boundary reviewer may read a neighbour's public surface. A finding that needs both sides is
reported by the boundary that owns the code to change, and synthesis follows the edge.

### Out of scope

- `kanban/`: task history. It is read as intent evidence through `ganda why`, not reviewed.
- `assets/`, `license`, `documentation/.gitkeep`, `skills/.gitkeep`, `tests/.gitkeep`: no code.
- `bin/`: ignored build output of the dev CLI.
- Sibling repositories (Ramani, Pele, DevTools, Nuru). Their public surface may be read to check a
  call made from here.

## Budgets

The limits are the ones `state.md` was seeded with; the inventory changes none.

| Budget | Limit | Plan |
|--------|-------|------|
| Boundary reviews | 6 | 5 boundaries above; 1 spare for a second reviewer, `core` first |
| Files per boundary reviewer | 40 | Read all source and test files first, then fixtures up to the limit. `core`, `conformance`, and `roslyn` have more fixture files than fit, so their fixtures are `sampled` |
| Challenge rounds | 2 | |
| Debate iterations each | 3 | |
| Launcher units per run | 24 | |

## Rules for every unit

- Read code only in the source checkout named above. It is read-only.
- No build, restore, test run, format, or audit fix. Results recorded in kitchens are evidence to cite.
- A checkout `HEAD` other than the reviewed revision is not drift by itself: at inventory the source
  checkout differed from the reviewed revision only by the excluded host folder.

Status: complete
