# Review round 2 — general

Written by the host from review/round-2/verdict.json.

- Scope reviewed: 437da3979336d49bad642f3212fd01569fcf7b95..4c63aa2fa1ee9af170dbc897b245c3f8000a3df9
- Round: 2
- Axis: general
- Reviewer: reviewer-claude (claude-opus-5-6)
- Answer: Done

## Findings


### M1 — Severity: suggestion — Status: fixed

- Location: tools/dev-cli/endpoints/verify-samples-command.cs:5

Opportunity. The Design comment gave the wrong condition for deleting this route: it pointed to timewarp-ganda#945, which is already finished and is not the change that drops the requirement. Trigger (produced): a reader sees that 945 is done and deletes the command. Impact: the installed ganda's dev-cli-capabilities check fails. Fixed in c9b16eb: the comment now says to delete the route once the installed ganda requires verify-samples only in repositories with a samples/ folder, and work.md records the correct ganda task (944, commit 14a2a8e56). Recurrence: TWA0054 reports task numbers inside regions once a repository turns it on.

### M2 — Severity: nit — Status: fixed

- Location: tools/dev-cli/endpoints/dev-test-runners.cs:7

Opportunity. The comment explaining JaribuRunfileExtensions sat outside the Purpose and Design regions and did not say when the shim can go. Trigger (produced): DevCli moves its Jaribu runner to WithTarget and the pin is bumped. Impact: the extension becomes dead code with nothing in the file saying to delete it. Fixed in c9b16eb: the note is now in the Design region and ends with 'Delete JaribuRunfileExtensions when DevCli's Jaribu runner calls WithTarget.' Recurrence: TWA0053 reports comments outside the regions once a repository turns it on.

## Reviewer notes

Reviewed the delta since round 1 (437da3979 to 4c63aa2fa), mainly fix commit c9b16eb, and reread the full product diff for context.

M1: the Design comment in verify-samples-command.cs now states the real removal condition and no longer names a ganda item. The installed ganda is still 1.0.0-beta.40+7c37fd4f9, the version round 1 found still requires the route, and the repository has no samples/ folder, so keeping the route is correct.

M2: the shim note in dev-test-runners.cs moved into the Design region and gained a removal condition. No comment remains outside the regions in that file.

The product changes in the fix commit are comments only, so behaviour is the same as in round 1. No reference to timewarp-ganda#945 remains in the .cs, .md or .targets files outside the kanban folder.

The restatement's changed line about verify-samples matches the reason recorded under Spec corrections in work.md, so it is not a misread. The fix pass record covers self-install, build, verify-samples and the audit, which is enough for a comment-only change.

Master changed .editorconfig, the audit suppression baseline and tools/dev-cli/Directory.Build.props since the merge base. Those edits remove Roslynator settings, and this branch touches none of the three files.

Conclusion: both findings are fixed, there are no new findings, and the disposition is clean.
