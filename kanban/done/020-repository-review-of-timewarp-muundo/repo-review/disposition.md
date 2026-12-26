# Disposition

- Author of every row: claude-opus-5-6 / 6b65dd40-1be2-49ff-a354-4d3a571f889f
- Independence of the author: this session neither raised nor challenged any finding. It is the same model as the
  raiser (claude-opus-5-6), so the independent judgment is the challenge, not this file.
- Input: the host's `Verified` receipts in `state.md`, both challenge rounds, `synthesis.md`, and the source checkout
- Snapshot: outside `kanban/`, the source checkout has no committed or uncommitted change since `720d86197`

Paths are relative to the source checkout. "R1" is the challenge round 1 file (grok-4.7). "R2" is the finding's own
file in `challenge/round-2/` (gpt-6.3-astra). Nothing was built or run.

## Result

| Verdict | Count | IDs |
|---------|-------|-----|
| Accept | 46 | every open finding not listed below |
| Revise | 3 | RR-core-01, RR-roslyn-01, RR-roslyn-02 |
| Reject | 0 | |
| Escalate | 0 | |

- Not double-checked: 0. All 49 open findings have a host receipt from a different model than the raiser.
- Correction not confirmed: 0 by the host's count. One detail to know: R2 changed the wording of RR-core-01 again, and
  the round cap means no third challenger saw that wording. This session checked it against the code (see the row).
- RR-conformance-01 is `merged RR-core-01` and has no verdict of its own.
- `findings.md` has no Double-check column, because the synthesis was written without one. It would change nothing now:
  no finding was skipped.

## Revised findings

Recommendations use the text in this section, not the boundary files or `synthesis.md`.

### RR-core-01

**Violation: when a project reference leads outside the project set, the check is incomplete and can still pass.**

- **What happens:** the graph keeps the edge, but the target project is never read, so its own references are missing.
  Conformance has no assembly name for the target and uses the file name instead. If the model does not bind that name,
  the edge is only an unclaimed-name warning.
- **Correction from R2:** the edge is not always unjudged. `solution-conformance.cs:74-89` sends every edge to Ramani, so
  a model that binds the file name does judge it. The target's own references are missing either way.
- **Fix:** put every project edge whose target is outside the set on the result, with its file and line, and fail
  conformance on it. An include that contains a property but reaches a listed project must not be reported.
- **Tests:** a `.csproj` read with a property in the include, an unlisted target, a target that is not on disk, and a file
  name that the model happens to bind.
- **Not part of this finding:** skipped imports. No lost reference was shown.
- **With the fix:** correct `project-set-reader.cs:11-12`, which says `SolutionReader` reports these includes. It does so
  only when the file name itself contains `$(` (`solution-reader.cs:147`).

### RR-roslyn-01

**Violation: a project that references only the published package does not build or run.**

- **Fix, settled part:** delete `msbuild-registration.cs`, its call, the locator reference, and the two compile-only
  references.
- **Fix, open part:** the build host files must reach a project that references only `TimeWarp.Muundo.Conformance`.
  Nobody has shown that `PrivateAssets="none"` does this, on one reference or on both. R1 names two other shapes: a
  `buildTransitive` target, or packing the host inside the package.
- **Proof:** a consumer of the packed package that builds and completes one read (RR-build-release-04). The finding is
  not fixed until that passes.

### RR-roslyn-02

**Violation: a real load error can be dropped, and one kind of load error ends the whole read.**

- **What happens:** `namespace-reader.cs:190-197` drops a workspace `Failure` when the project is in the workspace.
  `IsLoadFailure` (`:227-242`) does not match `RemoteInvocationException`, so that exception ends the read. The Design
  region (`:8-9`) promises that the remaining projects are still read.
- **Withdrawn:** the claim that CS5001 replaces the real error. No run has shown it. An empty document list alone does
  not prove a failed load either, so it must not be the test for one.
- **Fix:** keep load diagnostics, separate the messages that are not fatal, and catch build host load exceptions for each
  project. Cancellation must still end the read.
- **Tests:** the `unloadable` fixture asserts MSBuild's own message, and healthy projects are still read.

## Verdicts

### core

| ID | Verdict | Rationale | Challenge |
|----|---------|-----------|-----------|
| RR-core-01 | Revise | `project-set-reader.cs:146` skips the include and `solution-reader.cs:144-154` keeps the edge. This session read `solution-conformance.cs:74-89` and agrees with R2 that a bound file name is judged | R1 Revise, R2 Revise |
| RR-core-02 | Accept | `project-file-reader.cs:67-68` skips an item with no `Include`, so a `Remove` has no effect. Two organization repositories have this shape. Leave conditional removes ignored | R1 Uphold |
| RR-core-03 | Accept | `timewarp-muundo-tests.csproj` has no `Compile Remove`; the conformance and Roslyn test projects have one. Task 017 recorded the failure | R1 Uphold |
| RR-core-04 | Accept | As restated in `synthesis.md`: report the unreadable project on the result and move `ProjectReadFailure` to core. A malformed solution file still throws, with its path | R1 Uphold |
| RR-core-05 | Accept | Neither member has a caller that needs it. Breaking changes are allowed | R1 Uphold |
| RR-core-06 | Accept | The same sorting and duplicate rules are in `project-set.cs:47-56` and `solution-read-result.cs:55-65` | R1 Uphold |
| RR-core-07 | Accept | Three fixed reasons are held as a string, and the fallback at `solution-reader.cs:193` cannot run | R1 Uphold |
| RR-core-08 | Accept | A project read stores the declaring project in `SolutionFile` (`project-set-reader.cs:167`) | R1 Uphold |
| RR-core-09 | Accept | Accepted as a measurement only. The repeated work is in the code; its cost is a hypothesis | R1 Uphold |
| RR-core-10 | Accept | Documentation drift. Edit after RR-core-01, which changes the `readme.md:29` sentence | R1 Uphold |
| RR-core-11 | Accept | Constructed trigger; it blocks nothing. One line in `ProjectSetReader.Read` | R1 Uphold |

### conformance

| ID | Verdict | Rationale | Challenge |
|----|---------|-----------|-----------|
| RR-conformance-02 | Accept | One switch covers every kind of name (`conformance-check-options.cs:16`) and it is off by default, so a new project passes | R1 Uphold |
| RR-conformance-03 | Accept | The self-check model does not name Pele or DevTools. Do it with RR-conformance-02, which makes the test fail until it does | R1 Uphold |
| RR-conformance-04 | Accept | As restated in `synthesis.md`. `solution-conformance.cs:63` always compiles. Do RR-conformance-08 first or in the same change | R1 Uphold |
| RR-conformance-05 | Accept | The gap is real (`namespace-reader.cs:62`). Deferred by default, because the one consumer that needs it stops needing it after RR-conformance-04. See question 2 | R1 Uphold |
| RR-conformance-06 | Accept | As restated in `synthesis.md`: accept folders as well as files, and fail on an entry that matches nothing | R1 Uphold |
| RR-conformance-07 | Accept | Two readers for one fact. Not an error in today's names | R1 Uphold |
| RR-conformance-08 | Accept | `solution-conformance.cs:114-122` leaves `UnknownPackageKinds` out, and `:138-140` maps the unknown kind to an ordinary reference | R1 Uphold |
| RR-conformance-09 | Accept | The only call passes six arguments, and `HasErrors` is the length of a text | R1 Uphold |
| RR-conformance-10 | Accept | Documentation drift: the readme does not say that the match is exact | R1 Uphold |

### roslyn

| ID | Verdict | Rationale | Challenge |
|----|---------|-----------|-----------|
| RR-roslyn-01 | Revise | R2 confirmed the dependency chain in the published beta.12 manifests and the three workaround references in two consumers. The `PrivateAssets` fix stays unproven | R1 Revise, R2 Uphold |
| RR-roslyn-02 | Revise | This session read `namespace-reader.cs:190-197` and `:227-242`; both code facts hold. `namespace-reader.failures.cs:43` only asserts that some diagnostic exists | R1 Revise, R2 Uphold |
| RR-roslyn-03 | Accept | The loop at `namespace-reader.cs:88` walks the whole workspace, not the set. RR-core-01 does not change that loop | R1 Uphold |
| RR-roslyn-04 | Accept | `namespace-graph-builder.cs:98-106` gives the whole edge the first package id it finds. The fix also widens the duplicate rule in core's `ObservedGraph` | R1 Uphold |
| RR-roslyn-05 | Accept | The limit is real and not written down. Default: write it down now and widen the walk later. See question 4 | R1 Uphold |
| RR-roslyn-06 | Accept | `namespace-graph-builder.cs:87` filters by namespace name, so framework types in a shared namespace pass | R1 Uphold |
| RR-roslyn-07 | Accept | `namespace-reader.cs:119` keeps the id and message and drops the location | R1 Uphold |
| RR-roslyn-08 | Accept | Accepted as a measurement only. R1 did not confirm that each project starts its own build host. Do RR-conformance-04 first | R1 Uphold |
| RR-roslyn-09 | Accept | `namespace-use-walker.cs:196` uses `GetLineSpan`, which ignores `#line` | R1 Uphold |
| RR-roslyn-10 | Accept | Both options are reached only from tests | R1 Uphold |
| RR-roslyn-11 | Accept | Documentation drift: the two properties are in the Design region and the tests, not in the readme | R1 Uphold |

### build-release

| ID | Verdict | Rationale | Challenge |
|----|---------|-----------|-----------|
| RR-build-release-01 | Accept | `workflow.yml:124` still asks for `preview`, and the comment above it says "until GA". R1 cites the support policy for the 2026-11-10 release | R1 Uphold |
| RR-build-release-02 | Accept | R1 did not read the release guard. This session did: DevCli's `release-guard.cs:64-70` exempts only `kanban/`, while `workflow.yml:19-36` also leaves out the readme, assets, and `.editorconfig` | R1 Uphold |
| RR-build-release-03 | Accept | The only job holds `id-token: write` for every event, pull requests included | R1 Uphold |
| RR-build-release-04 | Accept | No step restores the packed files. This is the proof RR-roslyn-01 needs, so it comes first | R1 Uphold |
| RR-build-release-05 | Accept | `workflow-command.release.cs:136-141` gives one reason for every failure. DevCli has `CheckVersionAbort.FormatAbortReason` | R1 Uphold |
| RR-build-release-06 | Accept | `DotNet.Clean()` has no configuration and the build uses `Release`. Delete the flag | R1 Uphold |
| RR-build-release-07 | Accept | The copy is still here, but the fix has moved. See the note below | R1 Uphold |
| RR-build-release-08 | Accept | No props file makes a warning fail the build. RS0030 and compiler warnings can be errors now; the two TWA rules are question 3 | R1 Uphold |
| RR-build-release-09 | Accept | No project or props file references Roslynator. Do it after RR-build-release-08. The choice is part of question 3 | R1 Uphold |
| RR-build-release-10 | Accept | The command always reports success. An audit check in ganda requires it, so correct the message here first and delete the command after the ganda change | R1 Uphold |
| RR-build-release-11 | Accept | DevCli ships the fuller command. Confirm first that a full run still goes through the solution | R1 Uphold |
| RR-build-release-12 | Accept | Nothing imports the file | R1 Uphold |
| RR-build-release-13 | Accept | Documentation drift in comments: four libraries against five, and an old DevCli version | R1 Uphold |

**RR-build-release-07, new fact.** On 2026-12-26, after the boundary review, `timewarp-nuru` commit `500155897` added a
shared `ReleasePipeline` to DevCli (`source/timewarp-nuru-devcli/content/any/release/`). It already uses
`FormatAbortReason` and has an attestation gate. No published package holds it yet: the restored 4.0.0-beta.31 package
does not have the files, and this repository pins beta.28. The task here is therefore to adopt the published version and
delete the local copy. RR-build-release-05 can wait for that or be fixed in the copy first.

### diagrams

| ID | Verdict | Rationale | Challenge |
|----|---------|-----------|-----------|
| RR-diagrams-01 | Accept | `package-diagram-writer.cs:269-274` compares observed names, and a violation carries the model's names. No caller draws violations yet | R1 Uphold |
| RR-diagrams-02 | Accept | `observed-package-reader.cs:61-71` lists every unresolved reference, packages included. Keep the project ones | R1 Uphold |
| RR-diagrams-03 | Accept | Twenty properties are copied by hand. The fix belongs in `timewarp-pele`. R1 did not check the other six copies | R1 Uphold |
| RR-diagrams-04 | Accept | The prefixed id already exists (`package-diagram-writer.cs:314-323`), so the search loop can go | R1 Uphold |
| RR-diagrams-05 | Accept | No organization caller sets either option, and both can be set on the result of `ToDiagram` | R1 Uphold |

## Order that recommendations must keep

1. RR-build-release-04 before or with RR-roslyn-01. It is the only proof of that fix.
2. RR-conformance-08 before or with RR-conformance-04.
3. RR-conformance-02 with RR-conformance-03.
4. RR-core-01 before RR-core-10.
5. RR-conformance-04 before RR-roslyn-08 is measured.
6. RR-build-release-08 before RR-build-release-09.
7. One redesign of the conformance result and options covers RR-conformance-02, 04, 06, 08, and 09, and RR-diagrams-01
   (`synthesis.md`, root cause B).

## Open questions for the owner

None of these changes a verdict or blocks a recommendation. Each has a default that applies until the owner answers.

| # | Question | Findings | Default |
|---|----------|----------|---------|
| 1 | Should the core reader resolve literal MSBuild properties, so that a `.csproj` read follows `$(SourceDirectory)` references? | RR-core-01, RR-roslyn-03 | No. Report the edge and fail the check |
| 2 | Is a build configuration option still wanted once a project-level check exists? | RR-conformance-05 | Not until a model with a namespace rule needs it |
| 3 | Should the 993 TWA0053 and TWA0023 warnings be fixed in code or turned off with a reason, and should Roslynator be referenced or its settings deleted? | RR-build-release-08, RR-build-release-09 | Make RS0030 and compiler warnings errors now. Leave the TWA rules and Roslynator as they are |
| 4 | Should extension method calls and `using static` members count as namespace uses? | RR-roslyn-05 | Not yet. State the limit in the Design region and the readme |

No debate or ballot is routed.

Status: complete
