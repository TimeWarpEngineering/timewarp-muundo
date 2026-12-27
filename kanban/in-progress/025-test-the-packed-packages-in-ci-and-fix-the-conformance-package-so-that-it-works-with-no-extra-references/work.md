## Goal (implementer restatement)

Test the packed packages in CI, and fix the conformance package so that it works with no extra references
- **RR-roslyn-01:** A consumer of the package needs three hand-added references; the in-process MSBuild setup is obsolete.
- **RR-build-release-04:** Nothing tests the packages between packing and publishing.
- **RR-roslyn-11:** Documentation drift: readme omits what the calling process must allow.
1. After the tests, restore a small project against `artifacts/packages`. It references only `TimeWarp.Muundo.Conformance` and runs one check. Watch it fail.
2. Delete `msbuild-registration.cs`, its call, the locator reference, and the two compile-only references.
3. Get the build host files to that project. `PrivateAssets="none"` is unproven. If it does not work, use a `buildTransitive` target or pack the host inside the package.
4. Add a second project that references only `TimeWarp.Muundo.DevTools`. The two projects cover all five packages.
5. Document the two properties the calling process needs. The new project shows whether an ordinary project needs them or only a file-based app.

Done when: both projects build and run in CI with no extra package references.
- Check that each place still looks as described before changing it. The review read snapshot 720d86197.
- Change only what this card names. Stop before a release.

## Session

2026-12-27 — Task 025 implementation and packed consumer validation.
- Implement oracle: implemented by implementer-codex (codex, vendor openai, model gpt-6.3-astra), session not reported, max-turns uncapped (no --max-turns flag; bound 500), Done — 2026-12-27T00:25:19Z
- Implement oracle: implemented by implementer-codex (codex, vendor openai, model gpt-6.3-astra), session not reported, max-turns uncapped (no --max-turns flag; bound 500), Done — 2026-12-27T00:33:56Z
- Conflict: verify found origin/master (c1d1ec88b) conflicting in tools/dev-cli/endpoints/workflow-command.cs; implement merges that commit and resolves (try 1 of 2) — 2026-12-27T00:25:20Z
- Review oracle: review by reviewer-claude (claude, vendor anthropic, model claude-opus-5-6, response model claude-opus-5-6), session 97890801-a16d-4c54-a88c-ebf7ab2b734c, max-turns 120, artifacts verdict.json, disposition.md — 2026-12-27T00:36:17Z
- Implement oracle: implement-fix-2 by implementer-codex (codex, vendor openai, model gpt-6.3-astra), session not reported, max-turns 500, Done — 2026-12-27T00:45:26Z
- Implement oracle: implement-fix-2 by implementer-codex (codex, vendor openai, model gpt-6.3-astra), session not reported, max-turns 500, Done — 2026-12-27T00:51:20Z
- Conflict: verify found origin/master (9e547cfa7) conflicting in source/timewarp-muundo-roslyn/namespace-reader.cs; implement merges that commit and resolves (try 2 of 2) — 2026-12-27T00:45:28Z

## Review

- Round 1: Done
- Round 2: Done
## Notes

The original packages built with `./bin/dev build`. The Conformance consumer restored but failed to compile with MSBL001 from Microsoft.Build.Locator. Removing registration and trying `PrivateAssets="none"` exposed the second failure at runtime. Roslyn could not find BuildHost-netcore/Microsoft.CodeAnalysis.Workspaces.MSBuild.BuildHost.dll. Packing the workspace Content items under their existing target paths and copying them with a buildTransitive target fixed the check.

Both consumers run outside the repository with a fresh NuGet package directory. Source mapping restricts TimeWarp.Muundo* to artifacts/packages. Each generated project has one exact-version package reference and no dynamic code or JSON overrides. The two .cs.in files are console program templates, not standalone Jaribu runfiles.

## Results

CI now runs two single-reference console projects after tests and before artifact upload. Conformance checks its own project, and DevTools renders a solution diagram through Pele. Roslyn ships the workspace build hosts and no longer registers MSBuild in the caller. The readme explains the file-based app settings for dynamic code and reflection-based JSON.

### How to validate

- Smoke with `./bin/dev build` then `pwsh -NoProfile -File tools/package-smoke/run.ps1`.
- Expect both consumers to restore from the packed artifacts and exit successfully. Missing host files, a failed conformance check or missing SVG fail the workflow.
- `dotnet run --file tools/dev-cli/dev.cs -- self-install` passed.
- `./bin/dev build` passed with 987 warnings and zero errors after the audit dependency updates.
- `pwsh -NoProfile -File tools/package-smoke/run.ps1` passed for Conformance and DevTools 1.0.0-beta.13.
- `ganda repo audit --fix` passed 48 checks with three advisory warnings and zero failures using the isolated caches. The default cache failed verify-build on the local Amuru variant. Use fresh caches for subsequent host rebuilds on this machine.
- `dotnet run --file tests/timewarp-muundo-roslyn-tests/namespace-reader.failures.cs` passed 1/1.
- `dotnet run --file tests/timewarp-muundo-roslyn-tests/namespace-reader.generator.cs` passed 3/3.
- `dotnet run --file tests/timewarp-muundo-roslyn-tests/namespace-reader.read.cs` passed 4/4.
- `dotnet run --file tests/timewarp-muundo-roslyn-tests/namespace-reader.source-package.cs` passed 2/2.
- `dotnet run --file tests/timewarp-muundo-conformance-tests/solution-conformance.check.cs` passed 12/12.
- `ganda repo audit --fix` passed 46 checks with 5 warnings and no failures. A fresh NUGET_HTTP_CACHE_PATH resolved stale NU1102 listings for SourceGenerators beta.24 during audit and Ramani.Packages beta.37 during rebuild. Both packed consumers passed again with the updated dependencies.

#### Verify fix pass

The workflow conflict with c1d1ec88b was confined to the library count in a comment. Kept the generic wording and the post-test consumer step. The targets file now uses kebab case on disk and retains its NuGet import name in buildTransitive. The audit upgrade to Pele beta.9 broke the DevTools dependency build. The adapter now translates the existing string direction to Pele's enum and omits the two removed image settings.

- `dotnet run --file tools/dev-cli/dev.cs -- self-install` and `./bin/dev workflow --help` passed. There is no dedicated WorkflowCommand runfile.
- `./bin/dev build` passed after the Pele compatibility fix with 145 warnings and no errors.
- `dotnet run --file tests/timewarp-muundo-pele-tests/observed-package-diagram.to-diagram.cs` passed 14/14.
- `dotnet run --file tests/timewarp-muundo-pele-tests/observed-package-diagram.render.cs` passed 9/9.
- `pwsh -NoProfile -File tools/package-smoke/run.ps1` passed both consumers using a fresh NuGet HTTP cache after the default cache missed Ramani.Packages beta.37.
- `ganda repo audit --fix` passed 47 checks with four warnings and no failures after the targets rename.

#### CI fix pass 2

Run 52032457733 failed before the package checks. The local NuGet cache held a development build of TimeWarp.Amuru.Tools 3.0.0-beta.19 with different APIs from the same version on nuget.org. The workflow now selects the dev runfile with RunTarget.File and passes the numeric run ID directly to the artifact download builder.

- Smoke with fresh NUGET_PACKAGES and NUGET_HTTP_CACHE_PATH directories. Expect the CLI to compile against nuget.org and both consumers to exit successfully.
- `dotnet run --file tools/dev-cli/dev.cs -- self-install` passed with isolated caches after replacing the analyzer-rejected shell calls with typed builders.
- `./bin/dev build` passed with 987 warnings and zero errors.
- `./bin/dev workflow --help` passed. No test file changed or was named in the findings, and no standalone test references WorkflowCommand.
- `pwsh -NoProfile -File tools/package-smoke/run.ps1` passed for Conformance and DevTools 1.0.0-beta.13.
- `ganda repo audit --fix` passed 48 checks with three advisory warnings and zero failures using the isolated caches. The default cache failed verify-build on the local Amuru variant. Use fresh caches for subsequent host rebuilds on this machine.

#### Conflict with 9e547cfa7

Kept the reporting of projects outside the input set and removed the obsolete registration instructions. Retained the task log including the published Amuru API fix.

- Smoke with the isolated NuGet caches from the CI fix. Expect unlisted projects to be reported and both single-reference consumers to run.
- `./bin/dev build` passed with 1008 warnings and zero errors.
- `dotnet run --file tests/timewarp-muundo-roslyn-tests/namespace-reader.failures.cs` passed 1/1.
- `dotnet run --file tests/timewarp-muundo-roslyn-tests/namespace-reader.generator.cs` passed 3/3.
- `dotnet run --file tests/timewarp-muundo-roslyn-tests/namespace-reader.read.cs` passed 4/4.
- `dotnet run --file tests/timewarp-muundo-roslyn-tests/namespace-reader.source-package.cs` passed 2/2.
- `dotnet run --file tests/timewarp-muundo-conformance-tests/solution-conformance.check.cs` passed 17/17.
- `pwsh -NoProfile -File tools/package-smoke/run.ps1` passed for both 1.0.0-beta.13 consumers.
- `ganda repo audit --fix` passed 48 checks with three warnings (build code style, CI coverage and written paths) and no failures.

### Review disposition

- Round 1, effort 2, roster `general`, reviewer-claude (claude-opus-5-6), at e051afd.
- Counts: bug 0, suggestion 0, nit 1 (0 open, 0 fixed, 1 wontfix).
- Outcome: accepted-exceptions. M1 (nit, wontfix): the skip sentence in the `workflow-command.cs` Design region and the `workflow.yml` header do not name the package smoke step. The Design region's pipeline line and the printed pipeline do.
- The goal restatement matches the task. No misread.
- Round 2, roster `general`, reviewer-claude (claude-opus-5-6), at 2c2edc1. Scope: the published Amuru API fix (6bb8017) and the merge of 9e547cf (943c22d). No new findings. M1 stays wontfix.
- Final counts and outcome are unchanged: 0 open, 1 wontfix, accepted-exceptions.
- The reviews ran no build, test or audit. CI run 52034099261 passed at 943c22d, including both packed consumers. The only later commit changes this file.
- Files: `review/review-framework.md`, `review/round-1/merged.md`, `review/round-2/merged.md`, `review/disposition.md`.
