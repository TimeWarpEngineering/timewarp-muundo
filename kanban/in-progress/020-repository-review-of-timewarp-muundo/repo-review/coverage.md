# Coverage

One row per area. Statuses: `examined`, `sampled`, `skipped`, `unverified`. An area without a row has not
been reviewed yet.

| Area | Boundary | Status | Reason |
|------|----------|--------|--------|
| `source/timewarp-muundo/` | core | examined | Read all 25 files |
| `tests/timewarp-muundo-tests/*.cs`, `timewarp-muundo-tests.csproj` | core | examined | Read all 3 files; tests were not run |
| `tests/timewarp-muundo-tests/fixtures/` | core | sampled | Read 12 of 59 files; the other 47 skipped, reason `budget` |
| `readme.md` Solution reader section | core | examined | Compared with the code and tests |
| `glossary.md` | core | examined | Compared with the code |
| `source/timewarp-muundo-conformance/` | conformance | examined | Read all 9 files |
| `tests/timewarp-muundo-conformance-tests/solution-conformance.check.cs`, `timewarp-muundo-conformance-tests.csproj` | conformance | examined | Read both files; tests were not run |
| `tests/timewarp-muundo-conformance-tests/fixtures/` | conformance | sampled | Read 29 of 54 files; the other 25 skipped, reason `budget` |
| `readme.md` Conformance section | conformance | examined | Compared with the code and with Ramani's check |
| `source/timewarp-muundo-roslyn/` | roslyn | examined | Read all 12 files |
| `tests/timewarp-muundo-roslyn-tests/` outside `fixtures/` | roslyn | examined | Read all 7 files; tests were not run |
| `tests/timewarp-muundo-roslyn-tests/fixtures/` | roslyn | examined | Read all 35 files, 14 over the file budget |
| `readme.md` Namespaces section | roslyn | examined | Compared with the code |
| `tools/dev-cli/` | build-release | examined | Read all 10 files; nothing was run |
| `.github/workflows/workflow.yml` | build-release | examined | Read in full, with the logs of one push run and one release run |
| `.tools/` | build-release | examined | Read all 3 files |
| Root, `source/`, and `tests/` `Directory.*.props`, `msbuild/` | build-release | examined | Read all 5 files |
| `nuget.config`, `global.json`, `.editorconfig`, `BannedSymbols.txt`, `.gitignore`, `.envrc`, `.vscode/`, `timewarp-muundo.slnx` | build-release | examined | Read all 8 files |
| `readme.md` Install and Releasing sections | build-release | examined | Compared with the code and the workflow |
| `source/timewarp-muundo-pele/` | diagrams | examined | Read all 5 files |
| `source/timewarp-muundo-dev-tools/` | diagrams | examined | Read all 4 files |
| `tests/timewarp-muundo-pele-tests/` outside `snapshots/` | diagrams | examined | Read all 4 files; tests were not run |
| `tests/timewarp-muundo-pele-tests/snapshots/` | diagrams | sampled | Extracted ids, edge classes, and font from all 9 SVG files; positions not checked |
| `tests/timewarp-muundo-dev-tools-tests/` | diagrams | examined | Read all 3 files; tests were not run |
| `readme.md` Package diagram and DevTools Diagrams provider sections | diagrams | examined | Compared with the code |

Challenge round 1 re-read the cited lines. Area statuses are unchanged.

- Coverage: complete
