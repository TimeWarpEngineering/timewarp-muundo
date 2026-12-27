## Goal (implementer restatement)

Build with released .NET 11, and build every merge that a release can ship
- **RR-build-release-01:** CI builds, tests, and publishes with a .NET 11 release candidate after GA.
- **RR-build-release-02:** A readme-only, logo-only, or `.editorconfig`-only merge blocks the next release.
- **RR-build-release-13:** Documentation drift: package count and DevCli version in comments.
- Delete `dotnet-quality: 'preview'` and its comment.
- Replace the push path list with `paths-ignore: ['kanban/**']`. That is the release guard's own rule.
- Drop the package count and the DevCli version from the three comments in RR-build-release-13.
Done when: the CI log shows a released SDK, and a readme-only merge produces a `Packages-N` artifact.
- Check that each place still looks as described before changing it. The review read snapshot 720d86197.
- Change only what this card names. Stop before a release.

## Session

- Implementation: Codex task 023 (2026-12-26)
- Implement oracle: implemented by implementer-codex (codex, vendor openai, model gpt-6.3-astra), session not reported, max-turns uncapped (no --max-turns flag; bound 500), Done — 2026-12-27T00:03:48Z
- Review oracle: review by reviewer-claude (claude, vendor anthropic, model claude-opus-5-6, response model claude-opus-5-6), session bf20950b-5684-44d9-958c-8ba6f5d9c672, max-turns 80, artifacts verdict.json — 2026-12-27T00:07:13Z

## Review

- Round 1: Done

## Notes

Confirmed the preview setting, the 17 push paths, and all three stale comments before editing. The repository has five library projects and pins TimeWarp.Nuru.DevCli at 4.0.0-beta.28.

## Results

CI now requests released .NET 11 and skips only kanban-only pushes to master and main. This lets a readme, logo, or editor configuration change on master produce the package artifact required by the release guard. Three comments now omit the package count or DevCli version.

### How to validate

- `dotnet run --file tools/dev-cli/dev.cs -- self-install` passed.
- `./bin/dev build` passed on SDK 11.0.101 with 993 warnings, zero errors and five NuGet packages.
- No test files changed. The C# changes are comments only. A local PyYAML comparison against HEAD confirmed only the SDK quality and push path settings changed. The filter included readme, logo, .editorconfig and mixed pushes and excluded a kanban-only push.
- `ganda repo audit --fix` passed with 47 checks passed, zero failures and four warnings (build code style, CI coverage, pull request OIDC and written paths). The audit updated the Amuru skill reference and bumped the package version.
- `./bin/dev build` after the audit passed with 993 warnings and zero errors. All five 1.0.0-beta.13 packages were present.
- `git diff --check` passed.
- Smoke — After merge, inspect Setup .NET and Upload Artifacts on a successful readme-only master push.
- Expect — The log shows a released 11.0.x SDK and the run has a Packages-N artifact containing the packages. This hosted check requires a master push and remains unverified locally.

### Review disposition

- Round 1, effort 1, roster `general` (Claude Opus 5.6), reviewed commit 317dc86846dd497a891f4a819792611d2797a965.
- Findings: 0 bug, 0 suggestion, 0 nit. Disposition: clean.
- Commit 317dc86 (`chore(audit)`) also stops suppressing IL2026 and IL3050 in `tools/dev-cli/Directory.Build.props` and lowers the suppression baseline to match.
- Still unverified until after merge: the released SDK in the hosted CI log, and a `Packages-N` artifact from a readme-only master push.
- Files: `review/review-framework.md`, `review/round-1/`.
