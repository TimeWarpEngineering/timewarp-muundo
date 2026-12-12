# Review framework

## Budget (by-diff)

- Lines changed: 114
- Effort: 1
- TCB hits: none
- Roster axes: general
- Turn cap: 80 (--max-turns; cursor uncapped)

## Review framework — task 013

**Date:** 2026-12-12
**Host task:** kanban/in-progress/013-update-outdated-nu-get-packages-to-latest/
**Diff scope:** branch `task/013-update-outdated-nu-get-packages-to-latest` vs `master` (merge base), commits 3f68436..3d16738
**Plan / brief:** move nine outdated pins in `Directory.Packages.props` to the latest versions on nuget.org. Bump the repo `<Version>` to `1.0.0-beta.7` because `1.0.0-beta.6` is already published. Leave the six fixture ids alone.
**Effort:** 1 (general only)
**Reviewer roster:** general
**Session IDs:** review oracle, claude-opus-5-5 (Claude Code, headless ganda task work)

## Ground rules

- Reviewers do not edit product code. They write only under `review/round-N/`.
- Severity is bug, suggestion, or nit. Every new finding starts with status open.
- Do not invent issues to fill space. Zero issues is a valid outcome.
- Review the diff and the code that calls into it. Check any claim that can be checked by reading the diff and the kitchen `## Results` and `### How to validate` record.
- Do not re-run a full build, a full test run, an audit, or the hooks. Those belong to the implementer's recorded results, the host audit node, and CI.
- Exception: one targeted command may check one suspected bug. The finding names the command and the reason. A full build, a full test run, or an audit is never that command.
- A missing or thin recorded result is a finding, not a reason to run the gates.
- Earlier rounds do not change. New work goes in `round-(N+1)/`.
