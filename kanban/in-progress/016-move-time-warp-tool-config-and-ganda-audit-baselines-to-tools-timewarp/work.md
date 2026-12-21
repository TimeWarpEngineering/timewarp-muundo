# Work: 016 Move TimeWarp tool config and Ganda audit baselines to .tools/timewarp

## Goal (implementer restatement)

- Move this repository's TimeWarp tool config and Ganda audit baselines from `.timewarp/` to `.tools/timewarp/`, following the TimeWarp tooling path migration specification, revision 2 (timewarp-flow blob `cfcfe8af0b830cce7e33a44af5bdc19ac3c87198`).
- Follow its Procedure in the claimed worktree: save `tools-timewarp-path-migration.sh` outside the checkout, run pre-checks P1 to P9, `ttp plan`, `ttp apply`, `ttp refs` and `ttp triggers` with only the edits its Allowed updates table permits, one commit, then post-checks Q1 to Q9 on it. Record Q10 (host) and Q11 (after merge) by kind.
- Move only the six mapped files, with unchanged bytes and mode. Change no key, value, or baseline entry.
- Leave Git hooks, `core.hooksPath`, every other `.timewarp/` file, the flat pilot paths, and every path ADR-0015 keeps where they are.
- On a `divergent`, `unreadable`, or `flat-pilot` row, a `paths-ignore` filter that `ttp triggers` stops on, a failed pre-check, or a stopping match under Allowed updates, change nothing and end Blocked, naming each path.
- When every row is `missing` or `migrated`, record `No product change: already current under repo change spec tools-timewarp-paths`.
- No package bump and no release.
- Under `## Results`, write a `### Migration evidence` section: the plan lines, then one line per check id with its kind and its result.
- Done when, on the merged default branch, `.timewarp/dev.jsonc`, `.timewarp/ganda.jsonc`, `.timewarp/suppression-baseline.json`, `.timewarp/line-cap-baseline.json`, `.timewarp/source-comments-baseline.json` and `.timewarp/region-annotations-baseline.json` are all missing.
- Recheck first: test those conditions again in the claimed worktree before changing anything.

## Results

Moved timewarp-muundo's three tracked TimeWarp tool files from `.timewarp/` to their ADR-0015 canonical paths under `.tools/timewarp/`, following the tools-timewarp-paths migration spec revision 2: `.timewarp/dev.jsonc` to `.tools/timewarp/dev-cli/dev.jsonc`, `.timewarp/ganda.jsonc` to `.tools/timewarp/ganda/ganda.jsonc`, and `.timewarp/suppression-baseline.json` to `.tools/timewarp/ganda/audit/suppression-baseline.json`. Each is a 100% rename with its bytes and mode unchanged; no key, value or baseline entry changed. The other three mapped files were never tracked (`missing`). The same commit points two code comments in `tools/dev-cli/endpoints/` at the moved `dev.jsonc`, the only edit the spec's Allowed updates table permits for them. Git hooks, the flat pilot paths, and every other path were left alone. No package bump and no release.

Commit: `91b8c22` (migration only: three renames and two comment lines).

### Migration evidence

Spec: tools-timewarp-paths revision 2, sha256 1f9d7f453f3db99d3a0913feef6f1dd1ca35f7bbe73192802b8f5ae5082f5161 (page blob cfcfe8af0b830cce7e33a44af5bdc19ac3c87198, procedure blob 0e503cd45e4fc1e161820052f57c73676cb2a9af)

Plan:

```text
plan .timewarp/dev.jsonc -> .tools/timewarp/dev-cli/dev.jsonc: legacy-only => move
plan .timewarp/ganda.jsonc -> .tools/timewarp/ganda/ganda.jsonc: legacy-only => move
plan .timewarp/suppression-baseline.json -> .tools/timewarp/ganda/audit/suppression-baseline.json: legacy-only => move
plan .timewarp/line-cap-baseline.json -> .tools/timewarp/ganda/audit/line-cap-baseline.json: missing => none
plan .timewarp/source-comments-baseline.json -> .tools/timewarp/ganda/audit/source-comments-baseline.json: missing => none
plan .timewarp/region-annotations-baseline.json -> .tools/timewarp/ganda/audit/region-annotations-baseline.json: missing => none
```

`ttp apply`: `result: moved 3, removed 0 identical legacy copies` (exit 0).

Checks:

- Recheck ran: `.timewarp/dev.jsonc`, `.timewarp/ganda.jsonc` and `.timewarp/suppression-baseline.json` were present before the change, so the Done conditions did not already hold.
- P1 ran: ganda 1.0.0-beta.40+22ec1a3cceac32d267826486346bf9ffc28bad68; `merge-base --is-ancestor 23859d8d 22ec1a3c` exit 0.
- P2 ran: `Directory.Packages.props` pins `TimeWarp.Nuru.DevCli` 4.0.0-beta.26; `tools/dev-cli` has no other pin (`#:package`, `VersionOverride`).
- P3 ran: origin/HEAD `47561be` tracks `.timewarp/dev.jsonc` 100644 841a273c, `.timewarp/ganda.jsonc` 100644 f8975a41, `.timewarp/suppression-baseline.json` 100644 7f7330ac; nothing under `.tools/`.
- P4 ran: `Config file: .timewarp/ganda.jsonc` from the root and from `source/` (legacy-only state); strategy not set (git-tag default), packages not set; no conflict warning.
- P5 source review: `dev.jsonc` declares no `buildPaths` or `nonBuildPaths` (only an empty `checkVersionConfig`).
- P6 ran: `ganda repo audit --verbose` passes (44 passed, 0 failed, 2 advisory warnings: ci-code-coverage, vscode-window-icon); analyzer-suppressions 38, none above the baseline; source-file-line-cap PASS; source-comments SKIP (off in `[ganda.audit]`); region-annotations PASS; dev-audit SKIP (branch diff was kanban only).
- P7 ran: `ttp refs` lists `tools/dev-cli/endpoints/workflow-command.cs:16` and `tools/dev-cli/endpoints/workflow-command.release.cs:9`, both naming `.timewarp/dev.jsonc`; nothing names `.tools/`.
- P8 ran: `ttp triggers` exit 0; `workflow.yml` pull_request runs for every legacy path (no filter); `workflow.yml` push skips every legacy path (its `paths:` list names neither `.timewarp/` nor `.tools/`), so no `=> needs .tools/**` line.
- P9 source review: both P7 matches are code comments naming a moved legacy path (replace with the canonical path); no workflow filter to widen; no `paths-ignore`; no stopping match. `ganda.jsonc` declares no `worktree.onCreate`.
- Q1 ran: `ttp check` prints `check: pass`; each canonical file keeps mode 100644 and its P3 blob.
- Q2 ran: `git diff -M --summary HEAD~1 HEAD` shows the three files as renames at 100%; the only other changes are the two comment lines. (`origin/HEAD...HEAD` also shows this task's kanban files.)
- Q3 ran: `Config file: .tools/timewarp/ganda/ganda.jsonc` from the root and from `source/timewarp-muundo`; same strategy and packages as P4; no conflict warning.
- Q4 source review: as P5, `dev.jsonc` declares neither list.
- Q5 ran: Q3 in the claimed linked worktree (above) and in a `git clone --no-local` scratch clone of the branch at `91b8c22`, from the root and `source/`: `Config file: .tools/timewarp/ganda/ganda.jsonc` each time; clone removed.
- Q5 source review: the Q4 part, as P5: `dev.jsonc` declares neither `buildPaths` nor `nonBuildPaths`, in the linked worktree and the clone alike (same blob).
- Q6 ran: `ganda repo audit --verbose` passes (45 passed, 0 failed, same 2 warnings); analyzer-suppressions 38, source-file-line-cap PASS, source-comments SKIP, region-annotations PASS, all equal to P6. The one other difference is dev-audit, now PASS because the diff touches build paths. Ratchet probe: `#pragma warning disable CA1822` appended to `source/timewarp-muundo-conformance/assembly-names.cs` made analyzer-suppressions FAIL (Error) naming `.tools/timewarp/ganda/audit/suppression-baseline.json`; reverted with `git checkout --`, `git status` clean. No line-cap, source-comments or region-annotations baseline was moved (n/a).
- Q7 ran (scratch detached worktrees, `DEV=<claimed worktree>/bin/dev`, removed afterwards): base `22ed148` to an apply-only commit as pull_request: `Build path changed: .timewarp/dev.jsonc. Full build.` `decision: build`; as push: `decision: build`; migration commit to a probe changing only `.tools/timewarp/dev-cli/dev.jsonc` as pull_request, from the root and from `source/`: `Build path changed: .tools/timewarp/dev-cli/dev.jsonc. Full build.` `decision: build`. No `exist and differ` warning.
- Q8 ran: `ttp triggers` exit 0; pull_request runs for every canonical path, as for the legacy paths; push decisions equal P8 (legacy and canonical both skip).
- Q9 n/a: `ganda.jsonc` declares no `worktree.onCreate`.
- Q10 host: see the walk's audit and attest step and the pull request's checks.
- Q11 after merge: Flow 273. P8/Q8 show no push run for the moved paths alone; the merge commit also changes `tools/**` (the comment edits), so `workflow.yml` push should start for it.

### How to validate

Gates (this tree):

- `./bin/dev build` (after `dev self-install`, since `tools/dev-cli/` changed): passed, 0 errors (pre-existing TWA0023 warnings).
- Test files: none added or edited. The change touches only two comment lines in `tools/dev-cli/endpoints/workflow-command*.cs`, and no test file names the workflow command, so no test file covers it.
- `ganda repo audit --fix`: passed (46 passed, 0 failed, 1 advisory warning: ci-code-coverage). Its only fix wrote `.vscode/settings.json`, which is gitignored, so no tracked file changed.

Smoke:

- `git ls-files .timewarp .tools` lists only `.tools/timewarp/dev-cli/dev.jsonc`, `.tools/timewarp/ganda/ganda.jsonc` and `.tools/timewarp/ganda/audit/suppression-baseline.json`.
- `ganda config repo check-version` prints `Config file: …/.tools/timewarp/ganda/ganda.jsonc`.
- `ganda repo audit` passes, with analyzer-suppressions reading `.tools/timewarp/ganda/audit/suppression-baseline.json`.

Expect: no file under `.timewarp/` is tracked, the three canonical files have the same blobs as the legacy files on master, and the PR's CI builds (not skipped as docs-only).

### Review disposition

Round 1 (effort 1, general) found one open nit (M1), zero bugs and zero suggestions. No findings were fixed or waived. A fix pass is needed to separate the two Q5 evidence kinds. The three renames preserve bytes and modes, and both comment edits match revision 2.

Fix pass 1 (implement-fix-2): M1 fixed. Q5 now has a `ran` line for the executed discovery checks and a separate `source review` line for the Q4 part. Evidence only; no product file changed and no probe was rerun. Gates on this tree: build not rerun (no build input changed since the recorded build); no test file touched; `ganda repo audit --fix` passed (46 passed, 0 failed, 1 warning), no tracked file changed.

Review records are in `review/review-framework.md`, `review/round-1/merged.md` and `review/round-1/verdict.json`.

Round 2 (general, effort 1) closes M1. Q5 now separates the Ganda discovery runs from the DevCli source review as revision 2 requires. The DevCli config at `91b8c22` and the reviewed tip has the same blob and declares neither path list. No product files changed in the fix pass.

Final disposition after two rounds is clean. One nit fixed, zero bugs, zero suggestions, zero open and zero waived. See `review/round-2/merged.md` and `review/round-2/verdict.json`.

## Session

- Round 2 general review by Codex, session 01a297f9-10e0-7b62-9778-470885a4f754, effort 1, uncapped harness. The counts helper checked Q5 evidence.

- Implement oracle: implemented by implementer-claude (claude, vendor anthropic, model claude-opus-5-5, response model claude-opus-5-5), session 485cb840-7aba-4445-99aa-86d3f53d37d8, max-turns 500, Done — 2026-12-21T09:37:32Z
- Round 1 general review by Codex, session 01a297f7-0126-7b22-b7e1-e53543f6404e, effort 1, uncapped harness. The references helper checked tracked paths.
- Review oracle: review by reviewer-codex (codex, vendor openai, model gpt-6.3-astra), session not reported, max-turns uncapped (no --max-turns flag; bound 80), artifacts verdict.json — 2026-12-21T09:38:55Z
- Implement oracle: implement-fix-2 by implementer-claude (claude, vendor anthropic, model claude-opus-5-5, response model claude-opus-5-5), session 44402bf1-7e9c-4035-9c27-8bf46aa48988, max-turns 500, Done — 2026-12-21T09:39:46Z

## Review

- Round 1: Blocked — open M1
- Round 2: Done
