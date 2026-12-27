# Test the packed packages in CI, and fix the conformance package so that it works with no extra references

## Description

The repository review found the problems below. This task fixes them together.

## Checklist

- [ ] **RR-roslyn-01:** A consumer of the package needs three hand-added references; the in-process MSBuild setup is obsolete.
- [ ] **RR-build-release-04:** Nothing tests the packages between packing and publishing.
- [ ] **RR-roslyn-11:** Documentation drift: readme omits what the calling process must allow.

## What to do

This is one task because the new CI step fails until the package is fixed.

1. After the tests, restore a small project against `artifacts/packages`. It references only
   `TimeWarp.Muundo.Conformance` and runs one check. Watch it fail.
2. Delete `msbuild-registration.cs`, its call, the locator reference, and the two compile-only references.
3. Get the build host files to that project. `PrivateAssets="none"` is unproven. If it does not work, use a
   `buildTransitive` target or pack the host inside the package.
4. Add a second project that references only `TimeWarp.Muundo.DevTools`. The two projects cover all five packages.
5. Document the two properties the calling process needs. The new project shows whether an ordinary project needs them or
   only a file-based app.

Done when: both projects build and run in CI with no extra package references.

## Findings

### RR-roslyn-01

- **Where:** `source/timewarp-muundo-roslyn/timewarp-muundo-roslyn.csproj:19-23`;
  `source/timewarp-muundo-roslyn/msbuild-registration.cs:11-18`;
  `source/timewarp-muundo-roslyn/namespace-reader.cs:53` and `:239-241`
- **Fix:** delete `msbuild-registration.cs`, its call, the locator reference, and the two compile-only
  references.

### RR-build-release-04

- **Where:** `tools/dev-cli/endpoints/workflow-command.cs:109-113`;
  `tools/dev-cli/endpoints/workflow-command.release.cs:225-248`
- **Fix:** add one step after `test`: restore a small consumer project against `artifacts/packages`, reference
  `TimeWarp.Muundo.Conformance` alone, and run one check. Conformance pulls in the core and Roslyn packages, so one
  consumer covers three of the five. A second one for `TimeWarp.Muundo.DevTools` covers the other two.

### RR-roslyn-11

- **Where:** `readme.md:48-60`
- **Fix:** add the two properties to the readme. After RR-roslyn-01, no package references need explaining.

## Constraints

- Check that each place still looks as described before changing it. The review read snapshot 720d86197.
- Change only what this card names. Stop before a release.

## Session

- Created: 7ef948fc-fb79-4fad-a956-513f8ad91c1d (2026-12-26), from CodeAlta session 01a2a7af-473b-7716-8c09-1d6a65247058

## Notes

Steven asked on 2026-12-26 to file the recommendations of the finished repository reviews, with the suggested answers, and to start them. This card is recommendation T4 of the repository review in task 020. The evidence is in `repo-review/boundaries/` there, and the final wording in `repo-review/disposition.md`.
