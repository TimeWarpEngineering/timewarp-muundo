## Session

- Implementer: Codex session 01a2b56d-1d58-7ac0-934c-f8486b361e0e (2026-12-27)
- Implement oracle: implemented by implementer-codex (codex, vendor openai, model gpt-6.3-astra), session not reported, max-turns uncapped (no --max-turns flag; bound 500), Done — 2026-12-27T03:02:29Z
- Review oracle: review by reviewer-claude (claude, vendor anthropic, model claude-opus-5-6, response model claude-opus-5-6), session b8a99a11-5ee6-46c4-9f64-da8699136001, max-turns 80, artifacts verdict.json — 2026-12-27T03:05:54Z

## Goal (implementer restatement)

- Make banned API uses and compiler warnings fail the build.
- RR-build-release-08: The build prints 993 warnings and none can fail it.
- Make RS0030 and compiler warnings errors now. Confirm that with a build.
- The TWA0053 and TWA0023 warnings stay warnings for now. The two TWA rules stay as they are until Q3 is answered.
- Check that each place still looks as described before changing it. The review read snapshot 720d86197.
- Change only what this card names. Stop before a release.

## Review

- Round 1: Done

## Notes

The root Directory.Build.props still loads BannedApiAnalyzers and BannedSymbols.txt without promoting warnings. Since 720d86197 only the skill name in the ProcessStartInfo message changed. Both it and Console remain banned.

## Results

The shared Directory.Build.props now promotes warnings to errors, including compiler diagnostics and RS0030. TWA0053 and TWA0023 remain visible as warnings pending Q3. The suppression baseline records those two exceptions. The policy also promotes other enabled analyzer warnings.

### How to validate

- **Smoke** Run `./bin/dev build` from the repository root.
- **Expect** The build passed with 922 warnings (only TWA0023 and TWA0053) and zero errors. The count can vary with incremental compilation.
- **Negative smoke** Temporarily add a C# file in `source/timewarp-muundo` containing `#warning task 039 probe` and a method calling `System.Console.WriteLine()`. Run `./bin/dev build` and remove the file. The probe exited 1 with CS1030 and RS0030 as errors. Its missing Purpose region also triggered TWA0004 as an error.
- No production or test source changed. There are no file-specific tests for this MSBuild policy.
- `ganda repo audit --fix` passed 48 checks with zero failures and three advisories (build-code-style, ci-code-coverage, written-paths) using isolated NuGet caches. The first attempt failed verify-build because the shared cache contains a local build of TimeWarp.Amuru.Tools 3.0.0-beta.19 missing the published APIs, as in task 025. For subsequent audits on this machine use `export NUGET_PACKAGES=$(mktemp -d) NUGET_HTTP_CACHE_PATH=$(mktemp -d)` before running the audit.

### Review disposition

- Round 1, effort 1, roster `general` (reviewer-claude, claude-opus-5-6), reviewed 586b04d. Disposition: `clean`.
- Findings: 0 bug, 0 suggestion, 0 nit.
- The recorded build covers only the solution, so the reviewer compiled two runfiles that sit outside it, using isolated NuGet caches and output in a temp folder. An AOT publish of `tools/dev-cli/dev.cs` passed, because ILC also inherits warnings as errors. `dotnet build tests/timewarp-muundo-roslyn-tests/namespace-reader.read.cs` passed. Both printed only TWA0023 and TWA0053 warnings.
- Not checked: the other standalone test runfiles, and the test suite. CI runs the suite.
- Files: `review/review-framework.md`, `review/round-1/`.

### Evidence boundaries

- **Proved** None.
- **Trusted assumptions** The SDK loads the repository props and the pinned analyzers from the configured feed.
- **Empirical checks** The temporary diagnostic probe, solution build and audit above.
- **Out of scope** Resolving Q3, running the full CI suite and cutting a release.
