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
