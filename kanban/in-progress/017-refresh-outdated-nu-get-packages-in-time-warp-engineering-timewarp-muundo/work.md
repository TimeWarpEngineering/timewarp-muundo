# Work — 017 Refresh outdated NuGet packages

## Goal (implementer restatement)

Refresh outdated NuGet packages in TimeWarpEngineering/timewarp-muundo (filter TimeWarp*).

- TimeWarp.SourceGenerators 1.0.0-beta.22 -> 1.0.0-beta.23 (dev-only)
- TimeWarp.Build.Tasks 2.0.1-beta.3 -> 2.0.1-beta.4 (dev-only)
- TimeWarp.Terminal 2.0.0-beta.8 -> 2.0.0-beta.9 (dev-only: tools/dev-cli)
- TimeWarp.Ramani.Packages 1.0.0-beta.32 -> 1.0.0-beta.34 (library)
- TimeWarp.Pele 1.0.0-beta.7 -> 1.0.0-beta.8 (library)
- TimeWarp.DevTools.Diagrams 1.0.0-beta.6 -> 1.0.0-beta.8 (library)
- Bump the dev-only pins in this same task, so one release carries them.
- After the bump, build. Commit the bump.
- For each new diagnostic id run `ganda repo fix <ID> --dry-run`; apply shipped code fixes with `ganda repo fix <ID>` and commit; hand-fix ids with no code fix and leftover sites; hand-fix ids whose fix deletes text (TWA0053).
- Edit Directory.Packages.props in this repo only.
- Set `<Version>` in source/Directory.Build.props from 1.0.0-beta.9 to 1.0.0-beta.10 (`-beta.N`, never `+beta.N`).

## Results

Bumps the TimeWarp package pins in `Directory.Packages.props` and sets the package version to `1.0.0-beta.10`. Library pins: TimeWarp.Ramani.Packages 1.0.0-beta.34, TimeWarp.Pele 1.0.0-beta.8, TimeWarp.DevTools.Diagrams 1.0.0-beta.8. Dev-only pins: TimeWarp.SourceGenerators 1.0.0-beta.23 and TimeWarp.Build.Tasks 2.0.1-beta.4. `ganda repo audit --fix` also moved the dev-cli pins TimeWarp.Nuru and TimeWarp.Nuru.DevCli to 4.0.0-beta.27 and TimeWarp.Terminal to 2.0.0-beta.10, past the spec's 2.0.0-beta.9; that change is committed as the audit baseline. No source change was needed. The bump adds no new diagnostic id. TimeWarp.SourceGenerators 1.0.0-beta.23 widens the existing TWA0023 rule, which raises its site count from 361 to 448 (87 new sites). The build still passes with those warnings; see Notes.

### Review

Round 1 (general, effort 1) closed clean. No bugs, suggestions or nits were raised. The package pins and release version match the task and recorded audit adjustments. The recorded build, CLI installation and 42 passing tests cover the affected consumers. The 87 additional TWA0023 sites belong to an existing diagnostic ID.

See `review/review-framework.md`, `review/round-1/merged.md` and `review/round-1/verdict.json` for the scope and disposition.

### How to validate

Smoke: `./bin/dev build`, then `dotnet run --file tests/timewarp-muundo-conformance-tests/solution-conformance.check.cs`.
Expect: the build succeeds with 0 errors, and the conformance runfile reports 12 passed, 0 failed.

Gate record (tree = bump commit plus the audit `--fix` commit):

- `./bin/dev build`: pass, 0 errors (warnings: TWA0023, TWA0053 only). Rerun after the audit fix: pass, 0 errors.
- `dotnet run --file tools/dev-cli/dev.cs -- self-install`: pass. The dev CLI compiles on Nuru 4.0.0-beta.27 and Terminal 2.0.0-beta.10.
- `dotnet run --file tests/timewarp-muundo-conformance-tests/solution-conformance.check.cs`: 12/12 pass. The first run failed 1 test because of local artifacts; see Notes.
- `dotnet run --file tests/timewarp-muundo-pele-tests/observed-package-diagram.render.cs`: 9/9 pass
- `dotnet run --file tests/timewarp-muundo-pele-tests/observed-package-diagram.to-diagram.cs`: 14/14 pass
- `dotnet run --file tests/timewarp-muundo-dev-tools-tests/observed-package-reader.read.cs`: 7/7 pass
- `ganda repo audit --fix`: 46 passed, 0 failed, 1 warning (ci-code-coverage, which predates this change). The fix bumped the Nuru, Nuru.DevCli and Terminal pins; that is committed. Rerun on the committed tree: 46 passed, 0 failed, 1 warning, and nothing changed.

The change edits no test file. The test runfiles above cover the projects whose library pins moved (conformance → Ramani.Packages, pele → Pele, dev-tools → DevTools.Diagrams).

## Review

- Round 1: Done

## Notes

- New diagnostic ids after the bump: none. The ids are the same before and after (TWA0023, TWA0053). TWA0053 stays at 1090 lines. TWA0023 goes from 722 to 896 lines (361 to 448 unique sites). `ganda repo fix TWA0023 --dry-run` reports: "no code fix in the project's analyzer packages; 438 remain". TWA0023 is an existing warning id with hundreds of sites the repo already accepts, so this task does not hand-rename the 87 new sites; see Refactor proposal.
- `ganda repo fix --dry-run` does a design-time load of every fixture project. That leaves ignored `obj/**/*.AssemblyInfo.cs` files under `tests/timewarp-muundo-tests/fixtures/`. `tests/timewarp-muundo-tests/timewarp-muundo-tests.csproj` has no `<Compile Remove="fixtures/**" />` (the conformance and roslyn test projects do), so its compile picks those files up. Conformance `ThisRepository_Should_MatchItsPackageModel` then fails with CS0579 duplicate assembly attributes on `timewarp-muundo-tests`. I removed the ignored artifacts (`git clean -fdX tests/timewarp-muundo-tests/fixtures`) and the test passed 12/12.

## Refactor proposal

- Add `<Compile Remove="fixtures/**" />` to `tests/timewarp-muundo-tests/timewarp-muundo-tests.csproj`, as its sibling test projects do, so leftover fixture `obj/` output cannot break the self-conformance test.
- File a follow-up to clear TWA0023 (448 sites, no code fix shipped). That means either a code fix in TimeWarp.SourceGenerators or a rename pass in this repo.

## Spec corrections

- Original: `TimeWarp.Terminal 2.0.0-beta.8 -> 2.0.0-beta.9 (dev-only: tools/dev-cli/Directory.Build.props)`. Change: TimeWarp.Terminal ends at 2.0.0-beta.10, because `ganda repo audit --fix` moved it past beta.9. TimeWarp.Nuru and TimeWarp.Nuru.DevCli move 4.0.0-beta.26 -> 4.0.0-beta.27 in the same fix. These are dev-cli-only pins, and the goal (refresh the outdated TimeWarp pins in one release) is unchanged.

## Session

- Implement oracle: implemented by implementer-claude (claude, vendor anthropic, model claude-opus-5-5, response model claude-opus-5-5), session eac40388-e0e2-47cd-92e0-8312c6f458cd, max-turns 500, Done — 2026-12-21T22:52:41Z
- Round 1 general reviewer — Codex session 01a29ace-fc34-76c2-9a41-f6f534520ae4, effort 1, uncapped. The inventory helper (gpt-6-luna) checked package references.
- Review oracle: review by reviewer-codex (codex, vendor openai, model gpt-6.3-astra), session not reported, max-turns uncapped (no --max-turns flag; bound 80), artifacts verdict.json — 2026-12-21T22:53:42Z
