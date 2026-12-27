# Review round 2 — merged

Written by the host from review/round-2/verdict.json.

- Scope reviewed: 437da3979336d49bad642f3212fd01569fcf7b95..4c63aa2fa1ee9af170dbc897b245c3f8000a3df9
- Round: 2
- Axis: merged
- Reviewer: reviewer-claude (claude-opus-5-6)
- Answer: Done
- Sources: general

## Counts

| Severity | open | fixed | wontfix |
|----------|------|-------|---------|
| bug | 0 | 0 | 0 |
| suggestion | 0 | 1 | 0 |
| nit | 0 | 1 | 0 |

## Issues


### M1 — Severity: suggestion — Status: fixed

- Axis: general
- Location: tools/dev-cli/endpoints/verify-samples-command.cs:5

Opportunity. The Design comment gave the wrong condition for deleting this route: it pointed to timewarp-ganda#945, which is already finished and is not the change that drops the requirement. Trigger (produced): a reader sees that 945 is done and deletes the command. Impact: the installed ganda's dev-cli-capabilities check fails. Fixed in c9b16eb: the comment now says to delete the route once the installed ganda requires verify-samples only in repositories with a samples/ folder, and work.md records the correct ganda task (944, commit 14a2a8e56). Recurrence: TWA0054 reports task numbers inside regions once a repository turns it on.

### M2 — Severity: nit — Status: fixed

- Axis: general
- Location: tools/dev-cli/endpoints/dev-test-runners.cs:7

Opportunity. The comment explaining JaribuRunfileExtensions sat outside the Purpose and Design regions and did not say when the shim can go. Trigger (produced): DevCli moves its Jaribu runner to WithTarget and the pin is bumped. Impact: the extension becomes dead code with nothing in the file saying to delete it. Fixed in c9b16eb: the note is now in the Design region and ends with 'Delete JaribuRunfileExtensions when DevCli's Jaribu runner calls WithTarget.' Recurrence: TWA0053 reports comments outside the regions once a repository turns it on.

## Reviewer summary

Round 2 reviewed the fix pass for task 041 at 4c63aa2fa. Both round 1 findings are fixed, I found nothing new, and the disposition is clean.

- M1 (fixed): the comment in `verify-samples` no longer points to the wrong ganda item. It now says to delete the route once the installed ganda requires it only in repositories with a samples/ folder. `work.md` records the correct ganda task, 944.
- M2 (fixed): the note about the `WithFile` shim is now in the Design region and says when to delete the shim.

The fix commit changes only comments in the dev CLI, plus `work.md`. The implementer's restatement changed on one point, when `verify-samples` can go. `work.md` explains that under "Spec corrections", so it is not a misread.

I ran no build, test or audit. The implementer recorded a passing self-install, build, `verify-samples` run and audit for this fix pass.

Risks and follow-ups:
- Nobody has recorded a full-suite run through the new `dev test`; it is left to CI. Check that CI is green before merging.
- The branch is 9 commits behind master. Outside the kanban folder, master changed three files and this branch touches none of them.
- This machine's default NuGet cache holds a different local build of Amuru.Tools beta.19. The implementer reports that the dev CLI does not compile against it, so local installs need a clean cache.

I added the round 2 result and disposition to `work.md` and left it unstaged.
