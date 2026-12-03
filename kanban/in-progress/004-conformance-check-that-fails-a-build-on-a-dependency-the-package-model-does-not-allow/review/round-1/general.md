# Round 1 — general
**Date:** 2026-12-03
**Scope reviewed:** branch `task/004-conformance-check-that-fails-a-build-on-a` vs `master`: `source/timewarp-muundo-conformance/**`, `tests/timewarp-muundo-conformance-tests/**`, `nuget.config`, `Directory.Packages.props`, `timewarp-muundo.slnx`, `readme.md`, `tools/dev-cli/{dev.cs,github-packages-restore.cs,Directory.Build.props}`, `.github/workflows/workflow.yml`, and the task's `## Results`. Cross-checked against `PackageConformance` in timewarp-ramani master (`source/timewarp-ramani-packages/package-conformance.cs`) and Muundo's `SolutionReader` / `NamespaceGraphBuilder`.

No commands were run beyond read-only `git diff`/`git show`, `grep`, and reading the local NuGet cache metadata and the timewarp-ramani checkout. No build, test, or audit was run.

## Summary

The change adds `TimeWarp.Muundo.Conformance`, whose `SolutionConformance.Check` reads the project graph and the namespace graph, maps project stems to assembly names, judges each edge one at a time with Ramani's `PackageConformance.Check` (safe: Ramani judges edges independently), and keeps Muundo's file and line on each violation. The core and Roslyn projects stay free of Ramani, the message shape matches the requirement, and the fixture genuinely distinguishes assembly name from file stem (`App` vs `app`). The main gap is the record: the requirement's `./bin/dev test` gate was replaced by a single runfile run, so the new test project's suite mode is unproven. Smaller themes: two places where an edge is silently dropped or judged as the wrong kind, a publish-feed mismatch for the new package, and missing coverage for the error paths.

## Issues

### Issue 1 — Severity: bug
- File: kanban/in-progress/004-conformance-check-that-fails-a-build-on-a-dependency-the-package-model-does-not-allow/task.md:69
- Description: The task requires `./bin/dev build`, `./bin/dev test`, and `ganda repo audit` to pass. `## Results` records build, audit, and only `dotnet run --file tests/timewarp-muundo-conformance-tests/solution-conformance.check.cs` (runfile mode). There is no `./bin/dev test` record. That gap matters here: the new test project runs in suite mode (`JARIBU_MULTI`, Testing Platform under `dotnet test`), where `ThisRepository_Should_MatchItsPackageModel` loads an MSBuild workspace over the whole solution, including the test project that is running; and the new `nuget.config` (`<clear />` plus source mapping) changes restore for every existing test project. Neither is covered by the recorded runfile run. The restatement dropped this gate (see `## Learnings`).
- Suggestion: Run `./bin/dev test` and record the result (pass counts per project) under `### How to validate`. Fix anything it turns up.
- Status: open

### Issue 2 — Severity: suggestion
- File: source/timewarp-muundo-conformance/solution-conformance.cs:116
- Description: `AddNamespaceEdges` passes every namespace edge as `ObservedDependencyKind.Reference` and ignores `ObservedEdge.SourcePackageId`, which `NamespaceGraphBuilder` sets when the target namespace comes from a source-only package's files. Ramani says a SourcePackage edge conforms only through a merge (PK011); a Depends does not allow it. So the same source-package dependency is judged two ways: the project-level edge (`SourcePackage`) is refused with PK011, while the namespace-level edge (`Reference`) is allowed by a plain Depends. The restatement's "`SourcePackage` stays a source-package edge" is only honored for the project graph.
- Suggestion: Map a namespace edge whose `SourcePackageId` is not null to `ObservedDependencyKind.SourcePackage`, and add a Design note; or record in Notes why namespace edges into source-package namespaces stay `Reference`.
- Status: open

### Issue 3 — Severity: suggestion
- File: source/timewarp-muundo-conformance/solution-conformance.cs:93
- Description: The Design note says a partial read must not look clean, and missing projects and compile failures are errors. But `SolutionReadResult.UnresolvedReferences` (a `ProjectReference` or `PackageReference` whose include still contains `$(`) is dropped: Muundo leaves that include off the graph, and the check never mentions it. A project edge the model forbids can disappear this way and the result stays clean.
- Suggestion: Carry `UnresolvedReferences` on `ConformanceCheckResult` and report them (at least the `Project` kind) as errors, or as warnings with a Notes entry on why. Cover it with a fixture.
- Status: open

### Issue 4 — Severity: suggestion
- File: source/timewarp-muundo-conformance/timewarp-muundo-conformance.csproj:9
- Description: `TimeWarp.Muundo.Conformance` is packable, and this repo's release publishes the packable set to nuget.org (no `.timewarp/dev.jsonc` feed split; the workflow logs in to nuget.org only). Its dependency `TimeWarp.Ramani.Packages` is GitHub-Packages-only: timewarp-ramani publishes only `TimeWarp.Ramani`, `.Classes`, and `.UseCases` to nuget.org (its `workflow.yml` header and `.timewarp/dev.jsonc` `"feeds": "nuget.org,github-packages"`), and the local cache records the package's source as `nuget.pkg.github.com`. A nuget.org listing of Conformance would carry a dependency nuget.org cannot serve. Org consumers already map the GitHub feed for Ramani.Packages, so this may be acceptable, but the task does not record the decision.
- Suggestion: Either publish Conformance to GitHub Packages only (mirror Ramani's split) or record in Notes that a nuget.org listing with a GitHub-only dependency is accepted and why.
- Status: open

### Issue 5 — Severity: suggestion
- File: tests/timewarp-muundo-conformance-tests/solution-conformance.check.cs:66
- Description: The restatement's acceptance says a missing project or a project the namespace reader could not compile is an error. No test proves that path: every test asserts `MissingProjects`/`ProjectFailures` empty. `BuildFailureMessage`'s missing-project and failure lines are unexercised.
- Suggestion: Add a fixture (or a second `.slnx` in the existing fixture) that names a missing project, and assert `HasErrors` and the `Missing project '…' at …:{line}` line.
- Status: open

### Issue 6 — Severity: nit
- File: source/timewarp-muundo-conformance/assembly-names.cs:67
- Description: `LastUnconditional` skips a Condition only on the element and its parent. An `AssemblyName` inside `<Choose><When Condition="…"><PropertyGroup>` or inside a `<Target>` is read as unconditional.
- Suggestion: Skip when any ancestor has a `Condition` attribute or is a `Target`/`When`/`Otherwise`.
- Status: open

### Issue 7 — Severity: nit
- File: source/timewarp-muundo-conformance/assembly-names.cs:90
- Description: `Resolve` re-implements `SolutionReader`'s private solution resolution ("matches SolutionReader"). If the two drift, `AssemblyNames` reads a different `.slnx` than `SolutionReader` and `NamespaceReader`, and project stems map to the wrong assembly names silently.
- Suggestion: Expose the resolved solution path from Muundo (for example on `SolutionReadResult`) and use it, or add a test that pins the two to the same choice.
- Status: open

### Issue 8 — Severity: nit
- File: tools/dev-cli/dev.cs:34
- Description: `GitHubPackagesRestore.PrepareAsync()` spawns `gh auth token` on every `dev` invocation, including commands that never restore (for example `--help`, `--capabilities`), whenever the variable is unset.
- Suggestion: Call it only from the commands that run a restore (build, test, workflow), or accept and note the cost.
- Status: open

## Not findings (checked)

- Per-edge `PackageConformance.Check` calls: Ramani judges each edge independently (no cross-edge rule), so splitting loses nothing and keeps evidence per edge.
- Self-model: `Muundo` declares no Depends and has no parent, so `Muundo -> Roslyn` or `Muundo -> Conformance` would be PK010; `Roslyn` declares a Depends, so it does not inherit; the "any other claimed edge fails" claim holds.
- Fixture isolation: empty `Directory.Build.props`/`.targets` keep the repo's analyzers and `AssemblyName` out of the fixture.
- CI credential: `NuGetPackageSourceCredentials_github-timewarp` with a hyphen is a valid Actions env key and is inherited by nested `dotnet` processes. Operational risk only: GitHub Packages may also require muundo to be granted read access on the Ramani.Packages package; CI will show it.
