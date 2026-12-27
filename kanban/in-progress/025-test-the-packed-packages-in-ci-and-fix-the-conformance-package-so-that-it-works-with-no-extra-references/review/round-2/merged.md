# Review round 2 — merged

Written by the host from review/round-2/verdict.json.

- Scope reviewed: 9e547cfa7878f9067cf7b21b8295419a1310739c..2c2edc1a9b440ca4aa88c21ff1751bdb06fdc6b2
- Round: 2
- Axis: merged
- Reviewer: reviewer-claude (claude-opus-5-6)
- Answer: Done
- Sources: general

## Counts

| Severity | open | fixed | wontfix |
|----------|------|-------|---------|
| bug | 0 | 0 | 0 |
| suggestion | 0 | 0 | 0 |
| nit | 0 | 0 | 1 |

## Issues


### M1 — Severity: nit — Status: wontfix

- Axis: general
- Location: tools/dev-cli/endpoints/workflow-command.cs:14

Opportunity. Two comments do not mention the new package smoke step. The Design region says a pull request with only non-build paths skips self-install, clean, build, and test, and the header of .github/workflows/workflow.yml gives the push/PR pipeline as clean -> build -> test. Trigger (produced): reading either comment after this change. Impact: a reader of only those lines misses the packed consumer step; behavior is correct, because the early return skips that step too. Fix: add package smoke to both comments. Recurrence: none worth building. Wontfix: the Design region's pipeline line and the printed pipeline already name the step, so this should not hold the walk. Unchanged in round 2.

## Reviewer summary

I reviewed what changed since round 1, at 2c2edc1, and found nothing new. No finding is open.

- **CI fix (6bb8017):** the red run (52032457733) failed because the dev CLI was written against a local development build of TimeWarp.Amuru.Tools 3.0.0-beta.19, whose API differs from the version on nuget.org. The two failing calls now use the published API: `RunTarget.File` for self-install and the numeric run id for the artifact download.
- **Merge of master (943c22d):** the only product conflict was a comment in `namespace-reader.cs`. The resolution keeps task 026's reporting of projects outside the input set and drops the obsolete MSBuild registration text.
- **CI:** run 52034099261 on PR #23 passed at 943c22d. Its log shows both packed consumers, Conformance and DevTools, running after the tests. The only later commit changes this task's `work.md`, so the card's "done when" is met. https://github.com/TimeWarpEngineering/timewarp-muundo/actions/runs/52034099261

M1, the nit about two comments that omit the package smoke step, stays wontfix. The goal restatement matches the task.

I ran no build, tests or audit; I relied on the recorded results and the CI run.

Two things to know:
- This machine's default NuGet cache still holds the development build of Amuru.Tools beta.19, so a local build of the dev CLI from that cache will probably fail. Remove `~/.nuget/packages/timewarp.amuru.tools/3.0.0-beta.19` or use fresh caches.
- The changed artifact download call runs only during a release. It compiles, but CI does not run it.

I updated the review disposition in `work.md` and `review/disposition.md` and left both unstaged.
