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
