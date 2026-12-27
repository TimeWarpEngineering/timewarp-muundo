# Build with released .NET 11, and build every merge that a release can ship

## Description

The repository review found the problems below. This task fixes them together.

## Checklist

- [x] **RR-build-release-01:** CI builds, tests, and publishes with a .NET 11 release candidate after GA.
- [x] **RR-build-release-02:** A readme-only, logo-only, or `.editorconfig`-only merge blocks the next release.
- [x] **RR-build-release-13:** Documentation drift: package count and DevCli version in comments.

## What to do

- Delete `dotnet-quality: 'preview'` and its comment.
- Replace the push path list with `paths-ignore: ['kanban/**']`. That is the release guard's own rule.
- Drop the package count and the DevCli version from the three comments in RR-build-release-13.

Done when: the CI log shows a released SDK, and a readme-only merge produces a `Packages-N` artifact.

## Findings

### RR-build-release-01

- **Where:** `.github/workflows/workflow.yml:118-124`
- **Fix:** delete the `dotnet-quality` line and the comment. `timewarp-ramani`, `timewarp-builder`, and others already
  use `11.0.x` without it.

### RR-build-release-02

- **Where:** `.github/workflows/workflow.yml:19-36` and `:166`
- **Fix:** replace the 17-entry list with `paths-ignore: ['kanban/**']`, which is the release guard's own rule.
  `timewarp-nuru` uses `paths-ignore` and explains that the readme and logo must build because they are packed.

### RR-build-release-13

- **Where:** - `.github/workflows/workflow.yml:6` and `tools/dev-cli/endpoints/workflow-command.cs:18` say the build packs four
    libraries. It packs five since task 014 added `TimeWarp.Muundo.DevTools`. Drop the number.
  - `tools/dev-cli/endpoints/workflow-command.release.cs:6` names DevCli 4.0.0-beta.22 as the pinned version. The pin is
    beta.28. The point it makes still holds: beta.28 has no workflow command and no push-source setting. Drop the
    version.

## Constraints

- Check that each place still looks as described before changing it. The review read snapshot 720d86197.
- Change only what this card names. Stop before a release.

## Session

- Created: 7ef948fc-fb79-4fad-a956-513f8ad91c1d (2026-12-26), from CodeAlta session 01a2a7af-473b-7716-8c09-1d6a65247058

## Notes

Steven asked on 2026-12-26 to file the recommendations of the finished repository reviews, with the suggested answers, and to start them. This card is recommendation T2 of the repository review in task 020. The evidence is in `repo-review/boundaries/` there, and the final wording in `repo-review/disposition.md`.
