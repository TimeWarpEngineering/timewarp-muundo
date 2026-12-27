# Review round 1 — general

Written by the host from review/round-1/verdict.json.

- Scope reviewed: 76af3fa85190583327f32923d70a9be04073a4a1..437da3979336d49bad642f3212fd01569fcf7b95
- Round: 1
- Axis: general
- Reviewer: reviewer-claude (claude-opus-5-6)
- Answer: Blocked

## Findings


### M1 — Severity: suggestion — Status: open

- Location: tools/dev-cli/endpoints/verify-samples-command.cs:5

Opportunity. The Design comment gives the wrong condition for deleting this route. It says to keep the route until TimeWarpEngineering/timewarp-ganda#945. On GitHub, #945 is a merged pull request that mints task 909. Ganda kanban task 945 is also done, and it covers other shared audit checks. The requirement was dropped by ganda task 944 (commit 14a2a8e56), which is on ganda master but not in the installed ganda (1.0.0-beta.40+7c37fd4f9). The wrong number came from the card. Trigger (produced): a reader sees that 945 is finished and deletes the command. Impact: the installed ganda still lists verify-samples in RequiredCommands, so its dev-cli-capabilities check fails with an error. Fix: state the condition instead of a number, for example: 'Ganda's dev-cli-capabilities check requires this route. Delete it once the installed ganda requires verify-samples only in a repository with a samples/ folder.' Keep the command for now, and note the correct ganda task (944) in work.md. Recurrence: TWA0054 reports task numbers inside regions once a repository turns it on.

### M2 — Severity: nit — Status: open

- Location: tools/dev-cli/endpoints/dev-test-runners.cs:19

Opportunity. The comment explaining JaribuRunfileExtensions sits outside the Purpose and Design regions, where the TimeWarp C# convention does not allow comments. It also does not say when the shim can go; that condition is only in work.md. Trigger (produced): DevCli moves its Jaribu runner to WithTarget(RunTarget.File(...)) and the pin is bumped. Impact: the extension becomes dead code and nothing in the file says to delete it. Fix: move the two lines into the file's Design region and add 'Delete JaribuRunfileExtensions when DevCli's Jaribu runner calls WithTarget.' The shim itself is needed: a targeted check of the nuget.org TimeWarp.Amuru.Tools 3.0.0-beta.19 assembly found WithTarget and RunTarget but no WithFile. Recurrence: TWA0053 reports comments outside the regions once a repository turns it on.

## Reviewer notes

Reviewed the product diff from 76af3fa to 437da3979 against the task card and the implementer restatement, plus the code it reaches: the DevCli 4.0.0-beta.31 test command, session and both runners, the DevCli props file, workflow-command.cs, workflow.yml, the solution file and global.json.

Build: the --clean option and CleanAsync are fully removed, with no remaining callers.

Test: with no files, ConfigureRunner returns DotNetDevTestRunner. It issues the same Release dotnet test call at the repository root as the deleted command, and the exit code still reaches the workflow step. With files, DevTestSession only calls RunFileAsync, so passing the first file as Jaribu's suite path is safe. Each runner refuses filter options it does not support. The new Directory.Build.targets is needed because the package sets its content path after Directory.Build.props, and there is no root targets file for it to hide. The WithFile shim is needed against the published Amuru.Tools package.

Samples: the message is honest and the route is correctly kept, because the installed ganda still requires it. The comment names the wrong ganda item (M1).

Version file: deleted, and the readme step is gone.

Master has moved on by 8 commits, including the Roslynator settings removal. Those commits touch none of the product files this branch changes.

The recorded results cover self-install, build, the removed flag, verify-samples, one named test file and the audit. They state openly that the full suite path was checked by reading source and is left to CI. I accept that, because the call is identical to the old one and the CI workflow runs it.

Conclusion: behaviour is correct. Two comment corrections are open.
