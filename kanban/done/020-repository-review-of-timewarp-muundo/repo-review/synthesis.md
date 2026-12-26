# Synthesis

- Author: claude-opus-5-6 / 0c3062e0-dbf8-4e8b-b59d-6f42177352c8
- Input: the five boundary files, `architecture.md`, `findings.md`, and the source checkout at the revision in `scope.md`
- Independence: the same model wrote the inventory, all five boundary reviews, and this file. Agreement between them is
  not independent. No finding has been challenged yet.

Paths are relative to the source checkout. Paths that start with another repository name are sibling checkouts. Nothing
was built or run.

## Result

- 50 findings came in. One was merged, so 49 are open: 12 Violations and 37 Opportunities.
- No `RR-x` finding was raised. Every cross-boundary lead ended at a finding that already exists.
- Five findings are restated below because reading both sides of a boundary changed the claim or the fix. Where a
  restatement and a boundary file differ, challenge the restatement.
- Two orderings matter: RR-conformance-08 has to be fixed before or with RR-conformance-04, and RR-build-release-04 is
  the only way to prove the fix for RR-roslyn-01.

## Merged

| Merged | Survivor | Why |
|--------|----------|-----|
| RR-conformance-01 | RR-core-01 | One missing fact seen from two sides. Core does not report a project reference that leaves the project set, so conformance cannot fail on it |

RR-roslyn-03 has the same trigger but stays open. Its defect is the loop in `NamespaceReader`, which a core fix does not
change. See decision 1 for when it stops mattering.

## Restated findings

### RR-core-01

**Violation: a project reference that leaves the project set is not reported, and a conformance check can pass without
judging it.** Includes RR-conformance-01.

- **Location:** `source/timewarp-muundo/project-set-reader.cs:146`; `source/timewarp-muundo/solution-reader.cs:142-154`;
  `source/timewarp-muundo-conformance/solution-conformance.cs:134-137` and `:185-188`
- **What happens:** the graph gets an edge to a project that is not in the set. Conformance has no assembly name for it,
  so `AssemblyOf` returns the file name. The model does not bind that name, so the edge becomes an unclaimed-name warning.
- **Three ways to get there:**
  1. A `.csproj` read whose include starts with a property. This is the produced trigger in both boundary files.
  2. A solution whose listed project references an unlisted one. No organization solution does this today.
  3. A solution or directory read whose project references a file that is not on disk. `FromSolution` and
     `FromDirectory` do not look at references, so `MissingProjects` stays empty. A core test asserts this for a directory
     (`solution-reader.read.cs:309-311`).
- **Reach today:** both organization callers of `Check` pass a solution, so neither hits case 1.
- **Fix:** report by edge, not by include text. After the read, every project edge whose target is not in the set goes on
  the result with its file and line, and conformance fails on each one. The include text is the wrong test: in a solution
  read, an include that starts with `$(SourceDirectory)` usually does reach a listed project.
- **Recurrence:** one fixture for each of the three cases.

### RR-core-04

**Opportunity: one malformed project file ends the read, and the error does not name the file.**

- **What the boundary file did not have:** the two readers disagree about the same solution. `NamespaceReader` promises
  that "a load failure is recorded and the remaining projects are still read" (`namespace-reader.cs:8-9`).
  `SolutionConformance.Check` runs the core reader first (`solution-conformance.cs:61`), and that one throws an
  `XmlException`. So the promise cannot be kept in a check, and `Check` does not document the exception.
- **Also affected:** `AssemblyNames` loads the same files a second time (`assembly-names.cs:68`).
- **Fix:** this settles the choice the boundary file left open. Report the unreadable project on the result. The type for
  it exists, `ProjectReadFailure`, but it lives in the Roslyn package and has to move to core. Conformance already fails
  on that list. A malformed solution file should still throw, with its path in the message.

### RR-roslyn-01

**Violation: a project that references only the package does not build or run.** The claim stands. The fix is not
complete for the package people reference.

- **Gap:** consumers reference `TimeWarp.Muundo.Conformance`, which reaches the workspace package through
  `TimeWarp.Muundo.Roslyn`. The published 1.0.0-beta.12 packages exclude build assets on both steps, and NuGet leaves
  content files out by default on each step. Setting `PrivateAssets="none"` only on the workspace reference opens the
  second step and leaves the first one closed.
- **Fix:** also set it on the reference from Conformance to Roslyn (`timewarp-muundo-conformance.csproj:17`). That NuGet
  combines the two steps this way is a hypothesis here. The packed consumer project in RR-build-release-04 settles it.
- **Correction to RR-conformance-04:** that finding says a project-level check would remove the need for all of the
  consumer's MSBuild setup. It would not. MSBL001 comes from a target in the locator's `buildTransitive` folder, so it runs
  when the consumer builds, whatever `Check` is asked to do. Only the build host files are needed at run time.

### RR-conformance-04

**Opportunity: every check compiles the whole solution, even when the model has no namespace rule.** The claim stands.

- **Confirmed for the consumer:** the timewarp-architecture model binds project file names such as `foundation-domain`,
  and `Web.Spa`. No namespace declared under its `source/` folder has one of those names, so the namespace step judges
  nothing there.
- **New condition:** compiling is what hides RR-conformance-08 today. A project that was not restored normally fails to
  compile, and that fails the check. A project-level check does not compile, so a source-only package in an unrestored
  project would pass as an ordinary reference with no notice. RR-conformance-08 therefore has to be fixed first or in the
  same change.
- **Effect on RR-conformance-05:** the one consumer that sets a build configuration does so only for this compile step.
  With a project-level check it no longer needs to.

### RR-conformance-06

**Opportunity: known out-of-solution projects cannot be excluded.** The claim stands. A list of project paths does not
fit this repository, which has 50 fixture projects in 25 folders. Accept folders as well as files, so that
`tests/*/fixtures/` takes five entries or fewer. Keep the rule that an entry matching nothing is an error.

## Root causes

### A. A reader could not establish a fact, and the check passes or blames something else

| Finding | What gets lost |
|---------|----------------|
| RR-core-01 | A project reference that leaves the set |
| RR-conformance-08 | A package whose kind is unknown |
| RR-roslyn-02 | MSBuild's own error for a project that did not load |
| RR-roslyn-03 | That the namespace reader walked projects outside the set |
| RR-core-04 | Which file could not be parsed, and every other project with it |

The Design region of `conformance-check-result.cs:6-8` already states the rule: absent edges "must not look allowed".
The five findings are the places where it does not hold. The shared fix is that each reader puts the fact on its result
and conformance decides whether it is an error.

### B. The conformance result and options need one redesign, not seven edits

RR-conformance-02, 05, 06, 08, and 09, RR-diagrams-01, and the option in RR-conformance-04 all change
`ConformanceCheckResult` or `ConformanceCheckOptions`. One shape covers them:

- **Result:** hold the two read results instead of copying lists from them. That covers RR-conformance-08, and it gives a
  caller the graphs it needs to draw. The consumer test reads the solution a second time today
  (`architecture-conformance-tests.cs:109`).
- **Violation:** carry the `ObservedEdge` itself in place of its evidence alone. The edge already has the observed names,
  the kind, and the evidence, which is all RR-diagrams-01 asks for.
- **Errors:** one list, from which `HasErrors` and `FailureMessage` are derived (RR-conformance-09).
- **Unclaimed names:** a closed kind on each, with unclaimed projects as errors by default (RR-conformance-02).
- **Options:** project-level check, accepted unlisted paths, and MSBuild properties if decision 2 keeps them.

RR-conformance-03 follows: once unclaimed projects are errors, this repository's own test fails until its model names
Pele, DevTools, and the test projects.

### C. Nothing uses the packages the way a consumer does

RR-roslyn-01 is the defect, RR-build-release-04 is the missing gate, and RR-roslyn-11 is the missing instruction. Add the
gate first and watch it fail, then fix the package. The gate also shows whether the two properties in RR-roslyn-11 are
needed in an ordinary project or only in a file-based app.

### D. Facts about a project have more than one owner

- RR-conformance-07 (assembly name), RR-core-06 (set invariants), RR-core-05 and RR-conformance-09 (constructors kept for
  old callers), RR-core-07 and RR-core-08 (weak type, wrong name).
- In one check of a `.csproj`, each project file is parsed three times: by `FromProject`, by `SolutionReader.Read`, and by
  `AssemblyNames`. One reader that fills `ProjectSetEntry` removes the third.
- RR-core-06 makes a smaller fix possible for RR-core-09. Once `SolutionReadResult` exposes the `ProjectSet`, the search
  for unlisted projects can run only when a caller asks for it. The DevTools reader never does, and it repeats the read on
  every project file change.

### E. The release pipeline is a copy

RR-build-release-07 is the cause. RR-build-release-05 and two of the comments in RR-build-release-13 are symptoms. They
stay separate because they can be fixed here today, while 07 needs a change in `timewarp-nuru`.

### F. Settings that look like checks and are not

RR-build-release-08 (993 warnings that cannot fail), RR-build-release-09 (rules with no analyzer), RR-build-release-10
(a command that always succeeds), and RR-build-release-06 (a clean that misses what is built).

## Leads settled

| Lead | Answer |
|------|--------|
| RR-core-01, RR-conformance-01, and RR-roslyn-03 share a trigger | Merged the first two; the third stays open |
| RR-conformance-04 and RR-roslyn-08 address the same run time | Not duplicates. 04 removes the step for the one recorded consumer. 08 makes it faster for a model with namespace rules, and no organization repository has a slow one today. Do 04 first |
| RR-build-release-04 is the gate behind RR-roslyn-01 | Yes, root cause C |
| RR-build-release-05 is a symptom of 07 | Yes, root cause E; kept separate |
| RR-conformance-02, 05, and 06 change the same options | Yes, root cause B |
| `UnknownPackageKinds` has no consumer outside core | Confirmed by search. RR-conformance-08 |
| RR-diagrams-01 is a fact the check drops | Yes, root cause B |
| RR-core-04 shows up in the DevTools reader | Yes. The restated fix keeps the drawing for the other projects |
| Does the fix for RR-roslyn-04 break the drawing? | No. `package-diagram-writer.cs:216-232` already merges edges with the same ends and kind, so two edges are drawn as one arrow. `ObservedGraph` does need a wider duplicate rule and one more sort key (`observed-graph.cs:77-97`). `NamePairs` will hold the pair twice, and no caller outside this repository uses it |

## Ranking

Violations first, by who is affected today. Then Opportunities, by how much risk or code they remove.

| Rank | Findings | Reason |
|------|----------|--------|
| 1 | RR-roslyn-01 | Every consumer of the conformance package hits it |
| 2 | RR-build-release-01 | Affects every CI run and every published package |
| 3 | RR-core-01 | A check can pass without judging an edge. Ranked third because both callers read solutions |
| 4 | RR-roslyn-02 | Any project that does not load reports the wrong error |
| 5 | RR-core-03 | Recorded: it breaks this repository's test build until files are deleted by hand |
| 6 | RR-build-release-02 | Blocks a release after a readme-only merge. Has not happened yet |
| 7 | RR-core-02, RR-roslyn-04 | Wrong edges, in repositories that do not run a check today |
| 8 | RR-roslyn-03 | Only on a `.csproj` read, and no caller does one |
| 9 | RR-build-release-05, RR-build-release-06 | A misleading message, and an unused flag |
| 10 | RR-core-11 | Constructed trigger |
| 11 | RR-conformance-04 with 08 | Removes most of a recorded check time of about 150 seconds |
| 12 | RR-conformance-02, 03, 06 | A new project fails the check until someone decides about it |
| 13 | RR-build-release-04 | Would have caught rank 1 before publishing |
| 14 | RR-build-release-03, RR-build-release-08 | Publishing permission on pull requests; warnings nobody can act on |
| 15 | RR-core-04, RR-conformance-09, RR-diagrams-01 | Results that say what happened |
| 16 | RR-build-release-07 | The largest deletion, but mostly in other repositories |
| 17 | RR-core-05, 06, 07, 08; RR-conformance-07; RR-roslyn-10; RR-diagrams-03, 04, 05; RR-build-release-09, 10, 11, 12 | Deletions and single owners |
| 18 | RR-conformance-05; RR-roslyn-05, 06, 07, 09; RR-diagrams-02 | Better reports and options |
| 19 | RR-core-09, RR-roslyn-08 | Performance hypotheses. Measure first |
| 20 | RR-core-10, RR-conformance-10, RR-roslyn-11, RR-build-release-13 | Documentation drift. Edit after the code changes settle |

## Decisions for disposition

1. **Should core resolve literal MSBuild properties (RR-core-01)?** Recommended: no, only report. Both callers read
   solutions, where the property does not matter. If the answer is yes, a `.csproj` read becomes useful in the
   organization's repositories and the known trigger for RR-roslyn-03 disappears. RR-conformance-07 already needs core to
   read one property, the assembly name, so the recorded choice "PropertyGroups are not read" changes a little either way.
2. **Is RR-conformance-05 still wanted after RR-conformance-04?** Recommended: defer it until a model with a namespace rule
   needs it.
3. **What happens to the two naming and comment rules behind the 993 warnings (RR-build-release-08), and is Roslynator
   referenced or removed (RR-build-release-09)?** The boundary file recommends making the other warnings errors now. The
   two rules are a question for the owner.
4. **Do extension method calls and `using static` members count as uses (RR-roslyn-05)?** Either answer is defensible.
   Recommended: state the limit in the Design region and the readme now, and widen the walk when a namespace rule needs it.

## Architecture

The synthesis changes no package edge. The observed diagram in `architecture.md` still holds, with no cycle, leak, or
forbidden edge. Two proposals touch it and add no edge: moving `ProjectReadFailure` to core (RR-core-04), and naming all
five packages in the self-check model (RR-conformance-03), which would enforce R5 to R7. Gaps G1 and G2 stay open until
that model is written.

## Coverage limits

- Fixtures were sampled: 47 files in `core` and 25 in `conformance` were not read. No finding rests on an unread one.
- Nothing was built, so three claims need a run: the packed consumer (RR-roslyn-01), the CS5001 message (RR-roslyn-02),
  and where the check time goes (RR-roslyn-08).
- One boundary review of six is unspent. A second reviewer for `core` on a different model is the best use of it.

Status: complete
