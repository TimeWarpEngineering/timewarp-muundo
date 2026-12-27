## Goal (implementer restatement)

Clean up the dev CLI commands and delete the unused version file.

- RR-build-release-06: Delete the `--clean` option of `dev build` and `CleanAsync`.
- RR-build-release-10: Make `verify-samples` say "No samples in this repository". Keep the command until the installed ganda requires it only for repositories with a samples/ folder.
- RR-build-release-11: Use DevCli's `test` command. Confirm first that a full run still goes through the solution. Delete the local file, compile the shared one with its Jaribu runner, and register the runner.
- RR-build-release-12: Delete `tools/dev-cli/source/Directory.Build.props` and the readme step that updates it.
- Check that each place still looks as described before changing it.
- Change only what this card names. Stop before a release.

## Spec corrections

- Original line from RR-build-release-10 in What to do — Make `verify-samples` say that there are no samples. The command itself can go after TimeWarpEngineering/timewarp-ganda#945.
- Ganda task 944 (commit `14a2a8e56`) made the requirement conditional. The installed ganda still requires the route even without a samples/ folder, so keep it until that check changes locally.

## Session

Confirmed all four findings in the claim. The release instructions are now at readme.md line 146. No samples directory exists.

DevCli 4.0.0-beta.31 DevTestSession calls RunSuiteAsync for an empty file list. DotNetDevTestRunner builds the same Release dotnet test invocation at the repository root as the local command. The only root solution includes all five test projects and global.json selects Microsoft.Testing.Platform. JaribuDevTestRunner requires a runfile even for its suite, so select it only for named files and use the first file as its required runfile. The workflow passes no files.

The default NuGet cache has a local Amuru.Tools beta.19 build with different APIs from nuget.org. Its workflow compilation failed. Used isolated NUGET_PACKAGES and NUGET_HTTP_CACHE_PATH directories for install and all gates. Published DevCli beta.31's Jaribu runner calls WithFile, so a local extension maps that call to published Amuru's WithTarget(RunTarget.File(...)). Remove the extension when DevCli uses the typed target. Directory.Build.targets includes the opt-in sources after NuGet defines the content path.
- Implement oracle: implemented by implementer-codex (codex, vendor openai, model gpt-6.3-astra), session not reported, max-turns uncapped (no --max-turns flag; bound 500), Done — 2026-12-27T03:32:17Z
- Review oracle: review by reviewer-claude (claude, vendor anthropic, model claude-opus-5-6, response model claude-opus-5-6), session c74fdb89-8f30-4073-9640-4273c267c421, max-turns 120, artifacts verdict.json — 2026-12-27T03:35:09Z
- Implement oracle: implement-fix-2 by implementer-codex (codex, vendor openai, model gpt-6.3-astra), session not reported, max-turns 500, Done — 2026-12-27T03:40:04Z

## Results

Removed the mismatched Debug clean step from Release builds and kept the separate clean command. Sample verification now reports that the repository has no samples. DevCli's shared test command runs the solution in Release by default and runs named Jaribu files individually. The shared command drops the local test quiet option, which had no repository callers. Removed the unused CLI version file and its release instruction.

### How to validate

- Smoke with fresh NuGet package and HTTP caches. Run `dotnet run --file tools/dev-cli/dev.cs -- self-install` (passed), then inspect `./bin/dev --capabilities`. Expect a separate clean command and a files parameter on test. Both were present.
- `./bin/dev build` passed with 928 warnings and zero errors. Expect `./bin/dev build --help` to list only quiet and `./bin/dev build --clean` to reject the option. Confirmed exit 1 for the removed flag.
- `./bin/dev verify-samples` printed exactly "No samples in this repository" as expected.
- `./bin/dev test tests/timewarp-muundo-tests/solution-reader.list-projects.cs` passed all 7 tests through Jaribu. No tests reference the changed commands directly. CI exercises the no-file solution path, verified here by inspecting the pinned runner source.
- `ganda repo audit --fix` passed 48 checks with zero failures and three warnings about build code style, CI coverage and the unmatched _Imports.cs editorconfig pattern.

#### Fix pass 2

- Smoke with the same isolated caches. `dotnet run --file tools/dev-cli/dev.cs -- self-install` succeeded and `./bin/dev build` passed with zero warnings and errors.
- `./bin/dev verify-samples` printed "No samples in this repository" as expected. Only comments changed in the CLI. No test files changed or were named by the findings, so none were rerun.
- `ganda repo audit --fix` passed 48 checks with zero failures and the same three warnings.

### Review

- Round 1 (general, effort 2) at 437da3979: 0 bugs, 1 suggestion open (M1), 1 nit open (M2). Both are comment corrections. Fix pass 2 addressed M1 by tying route removal to the installed audit check and M2 by moving the shim rationale and removal condition into Design. See `review/round-1/`.
- Round 2 (general, effort 1) at 4c63aa2fa: M1 and M2 fixed, no new findings. Final counts: 0 open, 2 fixed, 0 wontfix. Disposition: clean. See `review/round-2/`.

## Review

- Round 1: Blocked — open M1, M2
- Round 2: Done
