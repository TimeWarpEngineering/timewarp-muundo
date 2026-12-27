# Give the publishing permission to the release job only

## Description

The repository review found the problems below. This task fixes them together.

## Depends on

- 023

## Checklist

- [ ] **RR-build-release-03:** Pull request builds hold the OIDC permission that allows publishing.

## What to do

Copy the job split in `timewarp-pele`'s workflow. Keep the probe and break-glass modes working. Limiting the nuget.org
policy to a GitHub environment is a useful extra, but it needs someone with access to the nuget.org account.

Done when: no job that runs for a pull request has `id-token: write`, and `mode=probe` still passes.

## Findings

### RR-build-release-03

- **Where:** `.github/workflows/workflow.yml:64-69`
- **Fix:** split the job as `timewarp-pele/master/.github/workflows/workflow.yml:52-62` and `:143-161` do. Its `ci` job
  has `contents: read` only, and its `release` job is the only one with `id-token: write`. Naming a GitHub environment
  in the job and in the nuget.org policy would make nuget.org enforce the split too.

## Constraints

- Check that each place still looks as described before changing it. The review read snapshot 720d86197.
- Change only what this card names. Stop before a release.

## Session

- Created: 7ef948fc-fb79-4fad-a956-513f8ad91c1d (2026-12-26), from CodeAlta session 01a2a7af-473b-7716-8c09-1d6a65247058

## Notes

Steven asked on 2026-12-26 to file the recommendations of the finished repository reviews, with the suggested answers, and to start them. This card is recommendation T3 of the repository review in task 020. The evidence is in `repo-review/boundaries/` there, and the final wording in `repo-review/disposition.md`.
