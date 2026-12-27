## Session

- Implementation: 01a2b4c8-c804-74d2-b9f4-15b79f8179ed (2026-12-27)
- Implement oracle: implemented by implementer-codex (codex, vendor openai, model gpt-6.3-astra), session not reported, max-turns uncapped (no --max-turns flag; bound 500), Done — 2026-12-27T00:02:02Z

## Goal (implementer restatement)

- Stop the core test project from compiling leftover fixture build output.
- **RR-core-03:** Core test project compiles leftover fixture `obj` output.
- Check that each place still looks as described before changing it.
- To cover new test projects too, add `fixtures/**` to `DefaultItemExcludes` in `tests/Directory.Build.props` and delete the two copies.
- The tests build with a leftover `fixtures/**/obj/*.AssemblyInfo.cs` file in place.
- Change only what this card names. Stop before a release.

## Results

The shared test props now exclude `fixtures/**` from SDK default items. This keeps generated assembly attributes from fixture builds out of the core test assembly and replaces the duplicate exclusions in the Roslyn and conformance projects.

### How to validate

- Smoke — Create `tests/timewarp-muundo-tests/fixtures/task-022/obj/Leftover.AssemblyInfo.cs` containing `[assembly: System.Reflection.AssemblyTitle("Leftover")]` and leave it in place during the build.
- Expect — The solution builds without duplicate attributes. The core project includes its own test sources and skips the leftover file.
- `./bin/dev build` passed with the leftover file present, 993 warnings and zero errors.
- `dotnet msbuild <project> -getItem:Compile` listed the leftover file in core before the change. Afterward all five test projects had nonempty compile lists with no fixture paths. Removed the temporary file after validation.
- No test runfiles or production code changed. CI runs the full suite.
- `ganda repo audit --fix` passed with 47 checks passed, zero failures and four warnings (build code style, CI coverage, OIDC scope and written paths).

## Notes

The claim already had IL2026 and IL3050 removed from the dev CLI warning suppressions. The audit shrank the baseline to match, so the two files travel together.
