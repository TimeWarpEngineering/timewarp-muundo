# Round 1 — merged findings
**Date:** 2026-12-09
**Sources:** general

## Counts

| Severity | open | fixed | wontfix |
|----------|------|-------|---------|
| bug | 0 | 1 | 0 |
| suggestion | 0 | 0 | 0 |
| nit | 0 | 0 | 0 |

## Issues

### M1 — Severity: bug — Status: fixed
- File: license:1
- Description: `PackageLicenseExpression` is `Unlicense` (`source/Directory.Build.props:25`, and the same expression in `tools/dev-cli/source/Directory.Build.props:12`), but the root `license` file is the MIT License. The task requires both to be verified before these packages go to nuget.org and the repo is made public. nuget.org will show Unlicense. GitHub will show MIT. Those are different terms. timewarp-nuru and timewarp-pele, which already publish this way, use the Unlicense text in `license` together with `PackageLicenseExpression` Unlicense. The diff does not touch either file. `## Results` records the nuspec expression and does not mention the root file.
- Suggestion: Replace the root `license` file with the Unlicense text the expression already names, the same text as timewarp-nuru and timewarp-pele. Leave `PackageLicenseExpression` as Unlicense.
- Source: general
- Disposition notes: fixed 2026-12-09 in fix pass 1. Root `license` replaced with the Unlicense text from timewarp-nuru; `PackageLicenseExpression` stays Unlicense.

## Duplicates / conflicts

- None. Single reviewer.

## Evidence

The review prompt listed no screenshots under `evidence/`. None were viewed.
