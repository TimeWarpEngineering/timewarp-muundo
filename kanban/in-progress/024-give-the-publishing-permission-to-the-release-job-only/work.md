## Session

- Task 024, implementer-codex, 2026-12-27.
- Implement oracle: implemented by implementer-codex (codex, vendor openai, model gpt-6.3-astra), session not reported, max-turns uncapped (no --max-turns flag; bound 500), Done — 2026-12-27T00:16:52Z

## Goal (implementer restatement)

- Give the publishing permission to the release job only.
- RR-build-release-03: Pull request builds hold the OIDC permission that allows publishing.
- Copy the job split in `timewarp-pele`'s workflow.
- The `ci` job has `contents: read` only, and the `release` job is the only one with `id-token: write`.
- Keep the probe and break-glass modes working.
- No job that runs for a pull request has `id-token: write`, and `mode=probe` still passes.
- Limiting the nuget.org policy to a GitHub environment is a useful extra, but it needs someone with access to the nuget.org account.
- Check that each place still looks as described before changing it. The review read snapshot 720d86197.
- Change only what this card names. Stop before a release.

## Notes

- Task 023 merged in 0be2381. The current workflow still grants OIDC to the shared CI job. Pele separates CI, release and failed confirmation into three jobs.

## Results

Pull request builds now run with only `contents: read`. The release job alone can request an OIDC token and download CI artifacts. A probe logs in without publishing, and a separate job with no permissions rejects unconfirmed break-glass requests.

### How to validate

- Smoke — dispatch `workflow.yml` on the task branch with `mode=probe`.
- Expect — NuGet login and the probe succeed. CI, release promotion and the confirmation failure job are skipped.
- `./bin/dev build` passed with 993 warnings and zero errors.
- No test files or production types changed. A local Python/PyYAML check of job permissions and conditions passed for pull request, push, merge dispatch, probe, unconfirmed and confirmed release dispatch, and published release. Only the last two select promotion.
- `ganda repo audit --fix` passed 48 checks with no failures and three warnings (build-code-style, ci-code-coverage, written-paths).
- [GitHub probe on 84b77c8](https://github.com/TimeWarpEngineering/timewarp-muundo/actions/runs/52030231095) passed. NuGet exchanged the token successfully. GitHub skipped CI, release-confirm and Run release pipeline.
