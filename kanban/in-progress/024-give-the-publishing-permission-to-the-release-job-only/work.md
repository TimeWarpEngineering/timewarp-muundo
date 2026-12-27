## Session

- Task 024, implementer-codex, 2026-12-27.
- Implement oracle: implemented by implementer-codex (codex, vendor openai, model gpt-6.3-astra), session not reported, max-turns uncapped (no --max-turns flag; bound 500), Done — 2026-12-27T00:16:52Z
- Review oracle, round 1: reviewer (claude, model claude-opus-5-6), effort 2, roster general, 2026-12-27.
- Review oracle: review by reviewer-claude (claude, vendor anthropic, model claude-opus-5-6, response model claude-opus-5-6), session 959892d0-d261-4222-b377-8274a8580418, max-turns 120, artifacts verdict.json — 2026-12-27T00:18:10Z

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

## Review

- Round 1: Done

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

### Review disposition

- Round 1, effort 2, roster general, reviewed a2ea325. Findings: 0 bug, 0 suggestion, 0 nit.
- Disposition: clean. No wontfix and no escalation.
- The restated goal matches the task. The recorded probe run was read back on GitHub: `release` passed on 84b77c8, `ci` and `release-confirm` were skipped, and the workflow file has not changed since.
- Files: `review/review-framework.md` and `review/round-1/`, written by the host.
