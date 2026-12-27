## Session

- Implementation: Codex, task 037 (2026-12-27)
- Implement oracle: implemented by implementer-codex (codex, vendor openai, model gpt-6.3-astra), session not reported, max-turns uncapped (no --max-turns flag; bound 500), Done — 2026-12-27T03:21:38Z

## Goal (implementer restatement)

Measure the two suspected slow paths before changing either.

- RR-core-09: `.gitignore` check repeats work per rule on every solution read.
- Time `ListProjects` against `Read` on the `timewarp-ganda` solution.
- RR-roslyn-08: Loading starts a new build host process for each project it opens.
- On `timewarp-architecture.slnx`, time the open loop, the diagnostics, and the walk separately.
- Check that each place still looks as described before changing it. The review read snapshot 720d86197.
- This task only measures. Propose a change only if the numbers support one.
- Change only what this card names. Stop before a release.

## Measurements

At Muundo `27ab297` on Linux x64 (Ryzen 9 3900X, SDK 11.0.101), I used a temporary net11.0 Release console in the ignored bin directory. It compiled copies of the core and Roslyn sources together with the repository's 5.13.0 workspace packages. All times are elapsed wall time from Stopwatch on a shared machine. Treat them as a comparison of phases on these checkouts, with no fixed performance threshold.

### RR-core-09 — timewarp-ganda.slnx at c82ef8812

`ProjectSetReader.FromSolution` now supplies a deferred discovery function. `ProjectSet.UnlistedProjects` evaluates it once. The rule loop in `GitIgnoreRules.IsIgnored` still computes `RelativeUnder` for each eligible rule.

Each row times three consecutive operations in milliseconds on the same path. Call `SolutionReader.ListProjects(path)`, call `SolutionReader.Read(path)` independently, then get `read.UnlistedProjects.Count` for the first time. Each iteration found 61 listed and two unlisted projects.

| Iteration | ListProjects | Read | First unlisted scan |
| --- | ---: | ---: | ---: |
| 1 | 83.662 | 224.156 | 3790.087 |
| 2 | 66.372 | 196.882 | 2678.890 |
| 3 | 87.586 | 312.848 | 3043.243 |
| 4 | 25.118 | 58.309 | 2373.516 |
| 5 | 22.804 | 54.603 | 2358.101 |
| 6 | 22.688 | 52.913 | 2619.022 |
| 7 | 22.873 | 54.519 | 2450.586 |
| 8 | 35.437 | 55.018 | 2457.627 |
| Median after first | 25.118 | 55.018 | 2457.627 |

A separate five-iteration run timed the body of `IsIgnored` and counted calls, eligible rules and changes of base directory (including the first base for each path). It overlapped the first Architecture load. Both APIs together made zero ignore checks before first access in every iteration. Each scan made 3,802 checks, with 905,717 calls to `RelativeUnder` across just 3,802 contiguous groups. The five scan / ignore times in ms were 3942 / 3560, 2677 / 2424, 3143 / 2868, 2866 / 2588 and 2856 / 2634. The measured 90–92% includes regex matching and counter overhead.

For callers requesting unlisted projects, try computing one relative path per contiguous base and searching backwards until the last applicable match is found. Keep rule order and negations intact. Compare scan time and the actual unlisted paths before adopting it. The counts show redundant work, but do not predict a speedup for ordinary solution reads.

### RR-roslyn-08 — timewarp-architecture.slnx at c85954e63

`NamespaceReader.ReadAsync` still skips projects already in the workspace and awaits each remaining `OpenProjectAsync`. I timed the entire foreach including the skips. In `WalkProjectAsync` I summed separate intervals around `GetCompilationAsync`, the `GetDiagnostics()` loop including failure recording, and folder lookup through the last syntax tree visit. Total covers the public `NamespaceReader.Read(path)`, including workspace setup, failure classification, graph creation and disposal. Times in seconds, two complete calls in one process with a fresh workspace each time. I stopped further repetitions after these two.

| Call | Open loop | Compilation | Diagnostics | Walk | Total |
| --- | ---: | ---: | ---: | ---: | ---: |
| 1 | 131.67 | 29.31 | 34.13 | 125.40 | 321.23 |
| 2 | 143.13 | 24.60 | 43.00 | 113.68 | 324.70 |

Both calls opened 46 projects explicitly, loaded and walked 55, yielded 1,919 edges and reported 22 project failures and zero workspace load messages. All 55 project files existed. On this checkout 22 lacked adjacent `obj/project.assets.json`. These are partial-compilation timings. The matching counts alone cannot establish the cause of each failure.

Sampling the probe's direct children via Linux /proc every 200 ms across the second load identified 91 distinct PIDs with the MSBuild BuildHost DLL in their command line. Sampling can miss short processes. The exact one-host-per-open assumption does not hold here, and the open timer includes MSBuild evaluation as well as host startup.

Opening took 41–44% of total time and the walk took 35–39%. Benchmark a solution-only `OpenSolutionAsync` path first, checking project membership, failure recovery and graph equality on restored and failing inputs. The timings justify that experiment but cannot establish its savings. Keep diagnostics intact. The walk is substantial, but these serial measurements give no estimate of parallel scaling or memory cost.

## Results

On Ganda, median ListProjects and Read times after the first call were 25 and 55 ms. The first unlisted-project scan took 2.46 s at the median. Reusing relative paths could help callers that request that scan. On Architecture the open loop took 132–143 s and the namespace walk took 114–125 s, making solution-wide loading worth testing. Both runs walked all 55 projects with 22 project failures.

No product change: task 037 requests measurements and recommendations only.

### How to validate

- Smoke — Repeat the timed calls above on the named solution revisions with default options and a new result or workspace each time.
- Expect — Ganda defers ignore checks until unlisted discovery. Architecture opens fewer projects explicitly than it walks. Compare timings alongside project failures and edge counts because restore state and machine load affect the result.
- `./bin/dev build` passed with 928 warnings and zero errors.
- No test files apply. Only the task checklist and measurement record changed.
- `ganda repo audit --fix` passed with 46 checks passed, zero failed and four warnings.
