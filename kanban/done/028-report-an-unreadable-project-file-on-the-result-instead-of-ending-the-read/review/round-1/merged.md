# Review round 1 — merged

Written by the host from review/round-1/verdict.json.

- Scope reviewed: 89f595e82c7fc54ad55b266997f45629d9437d9c..97556bfac6977699e0561822d52f0b5e7a3571e5
- Round: 1
- Axis: merged
- Reviewer: reviewer-claude (claude-opus-5-6)
- Answer: Blocked
- Sources: general

## Counts

| Severity | open | fixed | wontfix |
|----------|------|-------|---------|
| bug | 1 | 0 | 0 |
| suggestion | 0 | 0 | 0 |
| nit | 3 | 0 | 0 |

## Issues


### M1 — Severity: bug — Status: open

- Axis: general
- Location: source/timewarp-muundo-conformance/conformance-check-result.cs:213

Violation. Conformance gives a false cause for an edge to an unreadable project. Trigger (produced): app.csproj references broken.csproj, and broken.csproj is on disk and in the set but half-saved or holds merge conflict markers. SolutionReader now puts that edge on UnresolvedProjectEdges, so FailureMessage says the edge 'cannot be judged because the target is missing or outside the project set'. The target is neither. Before this change the read threw, so the message could not be wrong this way. Impact: the user is sent to look for a missing file or a solution entry, and the text contradicts the 'Project broken failed' line beside it. The same stale rule is in the Design region (line 8) and the XML docs (lines 101 and 137); the readme was updated to 'missing, unreadable, or outside'. Fix: say 'missing, unreadable, or outside the project set' in all four places. Recurrence: add a conformance test with a healthy project that references a malformed one and assert the edge line's text; the current test has only the broken project, so it never reaches this line.

### M2 — Severity: nit — Status: open

- Axis: general
- Location: source/timewarp-muundo/slnx-document.cs:25

Violation. The malformed solution message repeats its position. Trigger (produced): any truncated .slnx. XmlException(message, inner, line, position) appends 'Line x, position y.' to the message, and xmlException.Message already ends with it. Confirmed with one targeted command, `dotnet run --file check.cs` in a temp folder, run to check this suspected bug: the output ended '... not closed: Project. Line 1, position 10. Line 1, position 10.' Impact: DevTools shows this text in its error diagnostic. Fix: keep LineNumber and LinePosition on the exception but do not repeat the text, for example by wording the outer message as '<path> is not valid XML.' and leaving the parser detail on the inner exception, or by removing the position suffix from the inner text. If the parser detail moves to the inner exception, note that DevTools prints only exception.Message. Recurrence: assert in MalformedSolution_Should_ThrowWithItsPath that the position text appears once.

### M3 — Severity: nit — Status: open

- Axis: general
- Location: source/timewarp-muundo/project-file-reader.cs:34

Opportunity. The project diagnostic starts with XmlException.SourceUri, which is an absolute file URI. Trigger (produced): any malformed project or imported props file. The same targeted command as M2 printed 'file:///tmp/.../a b/broken.csproj: Unexpected end of file ...'. Impact: ProjectReadFailure.Diagnostics holds a machine-specific URI, while evidence files are relative to the set root and NamespaceReader.WalkProjectAsync rewrites its diagnostic paths to be relative to that root. DevTools prints 'Unreadable project: broken.csproj — file:///home/.../broken.csproj: ...', and conformance failure text differs between machines. Fix: carry the failing file path and have SolutionReader format it with RelativeTo(root, file), keeping the file name so a broken import is still named. Recurrence: assert in the malformed project and malformed import tests that the diagnostic starts with 'broken.csproj:' and 'broken.props:'.

### M4 — Severity: nit — Status: open

- Axis: general
- Location: source/timewarp-muundo-dev-tools/observed-package-reader.cs:12

Opportunity. Design regions and exception docs do not describe the new behavior. Trigger: reading these files after the change. The Design region here lists a missing project as a warning and an unresolved reference as info, but not an unreadable project as a warning on the .slnx at line 0. solution-reader.cs:7-8 still says only a file that is not on disk is reported and skipped. project-set-reader.cs:143 discards the diagnostic with `out _`, and its Design region does not say that traversal stops at an unreadable project, which stays in the set so the graph read reports it. SolutionConformance.Check (solution-conformance.cs:43-48) and NamespaceReader.Read(string) call ListProjects and can throw the XmlException now documented on SolutionReader, but neither lists it. Impact: Design regions are the intent source for later changes, and callers of the other two entry points are not told about the exception. Fix: add one sentence to each of the three Design regions and the XmlException tag to those two methods. Recurrence: none beyond review; this is wording that code cannot check.

## Reviewer summary

Round 1 review of 97556bfac6977699e0561822d52f0b5e7a3571e5. The change does what the card asks. ProjectReadFailure moved to core, a malformed project is named on SolutionReadResult.ProjectFailures while the other projects keep their edges, DevTools draws with a warning, conformance fails on the project, and a malformed .slnx throws with its path. The implementer restatement matches the task, so there is no misread to record.

Four findings are open, one bug and three nits:
- M1 (bug): conformance tells the user that an unreadable target is "missing or outside the project set", which is false for the case this task adds.
- M2 (nit): the malformed .slnx message prints its line and position twice.
- M3 (nit): project diagnostics carry an absolute file:// URI, where Roslyn diagnostics are relative to the set root.
- M4 (nit): Design regions and two exception docs do not describe the new behavior.

Gates: I did not run build, test, audit or the hooks. I relied on the recorded Results, which list a passing build, the new failure tests, the affected suites and the audit. They list no full `./bin/dev test` run, and no run of the list-projects suite, although project-set-reader.cs changed. The new app.csproj case covers that path, so I did not file a finding; CI still has to run the full suite.

One targeted command was run outside the repo: `dotnet run --file check.cs` in a temp folder. It loaded a truncated XML file and printed the two message formats the code builds, to confirm M2 and M3.

The branch is 4 commits behind master, and a trial merge with `git merge-tree` reported no conflicts.

Accepted consequence of the card: if a shared Directory.Build.props is malformed, every project under it is reported unreadable, so the DevTools drawing shows projects without edges instead of keeping the last good drawing.

## Reviewer detail

fix pass needed for open findings M1, M2, M3, M4
