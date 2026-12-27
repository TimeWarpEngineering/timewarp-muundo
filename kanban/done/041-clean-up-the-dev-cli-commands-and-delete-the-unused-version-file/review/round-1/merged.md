# Review round 1 — merged

Written by the host from review/round-1/verdict.json.

- Scope reviewed: 76af3fa85190583327f32923d70a9be04073a4a1..437da3979336d49bad642f3212fd01569fcf7b95
- Round: 1
- Axis: merged
- Reviewer: reviewer-claude (claude-opus-5-6)
- Answer: Blocked
- Sources: general

## Counts

| Severity | open | fixed | wontfix |
|----------|------|-------|---------|
| bug | 0 | 0 | 0 |
| suggestion | 1 | 0 | 0 |
| nit | 1 | 0 | 0 |

## Issues


### M1 — Severity: suggestion — Status: open

- Axis: general
- Location: tools/dev-cli/endpoints/verify-samples-command.cs:5

Opportunity. The Design comment gives the wrong condition for deleting this route. It says to keep the route until TimeWarpEngineering/timewarp-ganda#945. On GitHub, #945 is a merged pull request that mints task 909. Ganda kanban task 945 is also done, and it covers other shared audit checks. The requirement was dropped by ganda task 944 (commit 14a2a8e56), which is on ganda master but not in the installed ganda (1.0.0-beta.40+7c37fd4f9). The wrong number came from the card. Trigger (produced): a reader sees that 945 is finished and deletes the command. Impact: the installed ganda still lists verify-samples in RequiredCommands, so its dev-cli-capabilities check fails with an error. Fix: state the condition instead of a number, for example: 'Ganda's dev-cli-capabilities check requires this route. Delete it once the installed ganda requires verify-samples only in a repository with a samples/ folder.' Keep the command for now, and note the correct ganda task (944) in work.md. Recurrence: TWA0054 reports task numbers inside regions once a repository turns it on.

### M2 — Severity: nit — Status: open

- Axis: general
- Location: tools/dev-cli/endpoints/dev-test-runners.cs:19

Opportunity. The comment explaining JaribuRunfileExtensions sits outside the Purpose and Design regions, where the TimeWarp C# convention does not allow comments. It also does not say when the shim can go; that condition is only in work.md. Trigger (produced): DevCli moves its Jaribu runner to WithTarget(RunTarget.File(...)) and the pin is bumped. Impact: the extension becomes dead code and nothing in the file says to delete it. Fix: move the two lines into the file's Design region and add 'Delete JaribuRunfileExtensions when DevCli's Jaribu runner calls WithTarget.' The shim itself is needed: a targeted check of the nuget.org TimeWarp.Amuru.Tools 3.0.0-beta.19 assembly found WithTarget and RunTarget but no WithFile. Recurrence: TWA0053 reports comments outside the regions once a repository turns it on.

## Reviewer summary

Round 1 reviewed task 041 at 437da3979. All four checklist items are done and I found no behaviour bugs. Two comment findings are open, so the walk needs a short fix pass.

What I confirmed by reading the code:
- `dev build --clean` and `CleanAsync` are gone, and nothing in the repository used the flag.
- `verify-samples` prints "No samples in this repository".
- `dev test` with no files uses DevCli's `DotNetDevTestRunner`. It makes the same Release `dotnet test` call at the repository root as the deleted command. The root has one solution, and it lists all five test projects. Named files go to the Jaribu runner.
- The unused version props file and its readme step are gone.
- The implementer's restatement matches the task, so there is no misread to record.

Open findings:
- M1 (suggestion): the comment that says when `verify-samples` can be deleted points to the wrong ganda item. The card has the same wrong number. The change that drops the requirement is ganda task 944. It is on ganda master but not in the installed ganda.
- M2 (nit): the note on the `WithFile` shim sits outside the Design region and does not say when to remove the shim.

I ran no build, test or audit. I made one targeted check: I downloaded the nuget.org package TimeWarp.Amuru.Tools 3.0.0-beta.19 to see whether the shim is needed. That package has `WithTarget` and `RunTarget` but no `WithFile`, so it is.

Risks and follow-ups:
- Nobody has run the full suite through the new `dev test` yet. The implementer's record says so and leaves it to CI, so check that CI is green before merging.
- This machine's default NuGet cache holds a different local build of Amuru.Tools beta.19. The implementer reports that the dev CLI does not compile against it, so local installs need a clean cache.

I added the round 1 status to `work.md`.

## Reviewer detail

fix pass needed for open findings M1, M2
