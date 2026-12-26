# Recommendations

- Author: claude-opus-5-6 / 0bf2e399-42bc-477e-a0bb-a6c92d2aa7fe
- Input: the 46 Accept and 3 Revise rows in `disposition.md`, its order list, and its owner questions
- This list is a proposal. No task has been filed and nothing has been changed.

Paths are relative to the source checkout. Tasks are for this repository unless the row names another one. The proposed
diagram is in `proposed-architecture.md`.

## Confidence

| Count | Number | IDs |
|-------|--------|-----|
| Findings covered by a task | 49 of 49 open | RR-conformance-01 is merged into RR-core-01 and covered by T5 |
| Not double-checked | 0 | none |
| Correction not confirmed | 0 | none |
| Unverified | 0 | none |

- **RR-core-01:** the second challenger changed its wording again, and nobody has challenged that last wording. The
  disposition checked it against the code.
- **Nothing was built or run in this review.** Three things need a run: the package fix in T4, MSBuild's own message in
  T6, and the timings in T17.
- **Coverage:** every source, test, and config area was read. Test data was only sampled: 47 fixture files in `core` and
  25 in `conformance` were not read, and drawing positions in the SVG snapshots were not checked. No finding rests on an
  unread file.

## Where to start

Start with T1 to T4. T1 and T2 are small, and T2 affects every build and every published package. T4 fixes a failure that
every user of the conformance package hits. T5 is next: it is the case where a check can pass without being complete.

## Tasks

A task can start once everything under "Depends on" is merged. Q numbers are the owner questions below. A task that lists
one there waits for the answer.

| T | Task | Depends on | Findings |
|---|------|------------|----------|
| T1 | Stop the core test project from compiling leftover fixture build output | none | RR-core-03 |
| T2 | Build with released .NET 11, and build every merge that a release can ship | none | RR-build-release-01, RR-build-release-02, RR-build-release-13 |
| T3 | Give the publishing permission to the release job only | T2 | RR-build-release-03 |
| T4 | Test the packed packages in CI, and fix the conformance package so that it works with no extra references | none | RR-roslyn-01, RR-build-release-04, RR-roslyn-11 |
| T5 | Report every project reference that leads outside the project set, and fail the check on it | none | RR-core-01, RR-roslyn-03, RR-core-10 |
| T6 | Keep the real load error, and keep reading the other projects | T4 | RR-roslyn-02, RR-roslyn-07 |
| T7 | Report an unreadable project file on the result instead of ending the read | T6 | RR-core-04 |
| T8 | Honor `Remove` items, and accept a directory path that ends in a slash | none | RR-core-02, RR-core-11 |
| T9 | Keep package uses and ordinary uses on separate namespace edges | none | RR-roslyn-04 |
| T10 | Give each core fact one owner, and delete the unused members | T5, T7 | RR-core-05, RR-core-06, RR-core-07, RR-core-08 |
| T11 | Redesign the conformance result so that it holds every fact the readers report | T5, T7 | RR-conformance-08, RR-conformance-09, RR-diagrams-01 |
| T12 | Fail the check on a project the model does not name, and name all five packages in this repository's model | T11 | RR-conformance-02, RR-conformance-03, RR-conformance-06, RR-conformance-10 |
| T13 | Add a project-level check that does not compile the solution | T11 | RR-conformance-04 |
| T14 | Move the assembly name into the core project reader | T10 | RR-conformance-07 |
| T15 | Correct and simplify how the namespace reader records uses | T9 | RR-roslyn-05, RR-roslyn-06, RR-roslyn-09, RR-roslyn-10 |
| T16 | In `timewarp-architecture` and `timewarp-jenzi`: remove the Muundo workarounds | A Muundo release with T4, T12, and T13 | RR-roslyn-01, RR-conformance-02, RR-conformance-04, RR-conformance-06 |
| T17 | Measure the two suspected slow paths before changing either | T10, T13 | RR-core-09, RR-roslyn-08 |
| T18 | Simplify the diagram adapter, and hide notes about packages the drawing leaves out | none | RR-diagrams-02, RR-diagrams-04, RR-diagrams-05 |
| T19 | In `timewarp-pele`: make `RenderOptions` a record. Then replace the hand-written copy here | none | RR-diagrams-03 |
| T20 | Make banned API uses and compiler warnings fail the build | none | RR-build-release-08 |
| T21 | Reference Roslynator, or delete its settings | T20, Q4 | RR-build-release-09 |
| T22 | Clean up the dev CLI commands and delete the unused version file | none | RR-build-release-06, RR-build-release-10, RR-build-release-11, RR-build-release-12 |
| T23 | Use DevCli's shared release pipeline and delete the local copy | T3, a published DevCli with the pipeline | RR-build-release-05, RR-build-release-07 |
| T24 | In `timewarp-ganda`: stop requiring empty commands and files, and add the missing workflow checks | none | RR-build-release-01, RR-build-release-02, RR-build-release-03, RR-build-release-09, RR-build-release-10, RR-build-release-12 |
| T25 | Let a caller choose the build configuration for the check | T13, Q2 | RR-conformance-05 |

## Task details

Only what the finding's own file does not already say, or what an implementer could get wrong.

### T1

The shortest fix is the `Compile Remove="fixtures/**"` line that two other test projects already have. To cover new test
projects too, add `fixtures/**` to `DefaultItemExcludes` in `tests/Directory.Build.props` and delete the two copies. A
`Compile Remove` in that props file would do nothing, because the SDK adds its default files later.

Done when: the tests build with a leftover `fixtures/**/obj/*.AssemblyInfo.cs` file in place.

### T2

- Delete `dotnet-quality: 'preview'` and its comment.
- Replace the push path list with `paths-ignore: ['kanban/**']`. That is the release guard's own rule.
- Drop the package count and the DevCli version from the three comments in RR-build-release-13.

Done when: the CI log shows a released SDK, and a readme-only merge produces a `Packages-N` artifact.

### T3

Copy the job split in `timewarp-pele`'s workflow. Keep the probe and break-glass modes working. Limiting the nuget.org
policy to a GitHub environment is a useful extra, but it needs someone with access to the nuget.org account.

Done when: no job that runs for a pull request has `id-token: write`, and `mode=probe` still passes.

### T4

This is one task because the new CI step fails until the package is fixed.

1. After the tests, restore a small project against `artifacts/packages`. It references only
   `TimeWarp.Muundo.Conformance` and runs one check. Watch it fail.
2. Delete `msbuild-registration.cs`, its call, the locator reference, and the two compile-only references.
3. Get the build host files to that project. `PrivateAssets="none"` is unproven. If it does not work, use a
   `buildTransitive` target or pack the host inside the package.
4. Add a second project that references only `TimeWarp.Muundo.DevTools`. The two projects cover all five packages.
5. Document the two properties the calling process needs. The new project shows whether an ordinary project needs them or
   only a file-based app.

Done when: both projects build and run in CI with no extra package references.

### T5

- Decide by the target of the edge, not by the text of the include. An include with a property that reaches a listed
  project must not be reported.
- In the namespace reader, report each project it walked that is not in the set. Do not skip it silently.
- Correct the Design region at `project-set-reader.cs:11-12`, then the three document lines in RR-core-10.
- Skipped imports are not part of this task.

Done when: there is a test for each case: a `.csproj` read with a property in the include, an unlisted target, a target
that is not on disk, and a file name that the model happens to bind. All four must fail the check.

The default answer to Q1 applies. If the owner says yes, the core reader also resolves literal properties here.

### T6

An empty document list does not prove that a load failed, so do not use it as the test. MSBuild warnings arrive with the
same `Failure` kind as errors, so list the non-fatal ones separately. Cancellation must still end the read. Add the file
and line to compile failures in the same change.

It follows T4 because T4 removes the MSBuild types that `IsLoadFailure` uses.

Done when: the `unloadable` test asserts MSBuild's own message and that healthy projects are still read.

### T7

Move `ProjectReadFailure` from the Roslyn package to core. A malformed solution file still throws, with its path in the
message.

Done when: a malformed project is named on the result, and the DevTools drawing still shows the other projects.

### T8

Make the evaluation order explicit first; today the project is read before its props. Ignore a `Remove` that has a
condition on it or on a parent. The trailing slash is a one-line change.

### T9

Add the package id to the edge key and to the duplicate rule and sort order of `ObservedGraph`. Use only the used type's
own package id. The drawing does not change, because it already merges such edges.

### T10

- `SolutionReadResult` holds the `ProjectSet` instead of copying its lists.
- The search for unlisted projects can then run only when a caller asks for it. The DevTools reader never does.
- Add all project nodes before reading references, so the flag, the branch, and the throw in `GraphAccumulator` can go.

### T11

Decide the whole shape of the result and the options here, so that T12 and T13 only add to it (`synthesis.md`, root
cause B):

- the result holds the two read results
- each violation carries the observed edge, with the names the drawing uses
- `HasErrors` and the message both come from one list of errors
- an unknown package kind is an error when the model binds that package and the edge passed as an ordinary reference

Done when: a test draws the violations of the `refused` fixture and finds a violation edge.

### T12

- Put a closed kind on each unclaimed name: project, namespace, or package. Unclaimed projects are errors by default.
- Replace the unlisted-project switch with a list of accepted files and folders. An entry that matches nothing is an
  error.
- This repository's test then fails until the model names Pele, DevTools, their two outside packages, and the test
  projects. Declare the dependencies that exist today. That enforces rules R5 to R7 and closes gap G1 in
  `architecture.md`. Record the answer to gap G2 in the core package's Design region.
- Say in the readme that a bound name matches exactly.

### T13

The caller has to ask for this level, because the model cannot say that it has no namespace rule. State in the option's
comment that a project-level check does not see compile failures. T11 comes first: without it, an unrestored source-only
package would pass silently.

### T14

Fill the name on `ProjectSetEntry` in the one project reader and delete `assembly-names.cs`. If Q1 is answered yes, both
use the same property code.

### T15

Delete the two unused options first, because that removes code the other changes would touch. Then decide the filter by
the used type's source location, and use the mapped line for Razor code. For RR-roslyn-05, state the limit in the Design
region and the readme. If Q5 is answered yes, widen the walk instead.

### T16

- Both repositories: delete the three extra package references.
- `timewarp-architecture`: use the project-level check. Then delete the second solution read with its loop, the
  `Configuration` environment variable, and list the five projects its solution leaves out on purpose.

### T17

This task only measures. Time `ListProjects` against `Read` on the `timewarp-ganda` solution. On
`timewarp-architecture.slnx`, time the open loop, the diagnostics, and the walk separately. Propose a change only if the
numbers support one.

### T18

- Keep only unresolved project references in the notes.
- Use `kind:name` as every node id, and delete the search loop and the unused CSS classes. The snapshots change. Check
  that clicking a project in DevTools still works, above all for a name with a space.
- Delete the `Title` and `Direction` options.

### T19

The change here needs a published Pele version. `timewarp-ramani` has six more copies that can go the same way.

### T20

The last build log had only TWA0053 and TWA0023 warnings, so making RS0030 and compiler warnings errors should not break
anything. Confirm that with a build. The two TWA rules stay as they are until Q3 is answered.

### T21

Do it after T20, so that new Roslynator warnings are handled by the rule T20 sets.

### T22

- Delete the `--clean` option of `dev build`.
- Make `verify-samples` say that there are no samples. The command itself can go after T24.
- Use DevCli's `test` command. Confirm first that a full run still goes through the solution.
- Delete `tools/dev-cli/source/Directory.Build.props` and the readme step that updates it.

### T23

`timewarp-nuru` task 647 moved the pipeline into DevCli on 2026-12-26. No published version had it when this was written:
Nuru's master says 4.0.0-beta.32, and the newest restored package is beta.31. The shared version already has the right
abort message, so RR-build-release-05 needs no separate fix. It also requires a valid audit attestation by default, which
this repository's release job does not check today. Prove the change with `dev release --dry-run`.

If the DevCli release is delayed, fix the abort message in the local copy first.

### T24

- Do not require `verify-samples` in a repository without a `samples/` folder.
- Remove the unused version file from the dev CLI template.
- Add four audit checks:
  - no preview SDK for a .NET version that has shipped
  - a push filter that ignores nothing a release can ship
  - no `id-token: write` in a job that runs for pull requests
  - no settings for an analyzer that is not referenced

Six other workflows had the preview setting when this review looked: contracts, dev-tools, dev-tools-app, jaribu,
kiini-site, and multiavatar. `timewarp-flow` has it too.

### T25

Deferred by default. The one caller that sets a configuration no longer needs it after T13.

## Questions for the owner

The defaults come from `disposition.md`. Its question 3 is split into Q3 and Q4 here, because the two answers do not
depend on each other.

| Q | Question | Default until answered | Tasks |
|---|----------|------------------------|-------|
| Q1 | Should the core reader resolve literal MSBuild properties, so that reading a single `.csproj` also follows references that start with `$(SourceDirectory)`? | No. Report the reference and fail the check | T5, T14 |
| Q2 | Do you still want an option to choose the build configuration for the check, once the project-level check exists? | No. Wait until a model with a namespace rule needs it | T25 |
| Q3 | Should the 993 TWA0053 and TWA0023 warnings be fixed in the code, or should the two rules be turned off with a reason? | Leave them as warnings | T20 |
| Q4 | Should this repository reference Roslynator as ten sibling checkouts do, or should its unused settings be deleted? | Leave the settings as they are | T21 |
| Q5 | Should calls to extension methods and members reached through `using static` count as namespace uses? | Not yet. Write the limit down | T15 |

T21 and T25 wait for an answer. Every other task can go ahead on its default.

Status: complete
