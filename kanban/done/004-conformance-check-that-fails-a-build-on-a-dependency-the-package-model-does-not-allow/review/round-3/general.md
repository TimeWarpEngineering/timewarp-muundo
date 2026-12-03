# Round 3 — general
**Date:** 2026-12-03
**Scope reviewed:** fix delta since round 2: commit 9048d57 (`TimeWarp.Terminal` central pin 2.0.0-beta.3 → 2.0.0-beta.4) and the kanban commits 6caaf8f, cfc3142, 9d4977d, 27b5c60. Branch `task/004-conformance-check-that-fails-a-build-on-a` vs `master`; master is ahead by four kanban-only land commits (no product files).

## Summary

The merge audit parked the walk because `package-pin-currency` refused `TimeWarp.Terminal` 2.0.0-beta.3 once 2.0.0-beta.4 shipped. The pin pass changes only that version in `Directory.Packages.props`; no other pin, product source, test, or fixture moved. The reference is dev-only (`tools/dev-cli/Directory.Build.props`), and the dev CLI uses only `ITerminal.WriteLine`/`WriteErrorLine` and color extensions. `TimeWarp.Nuru` 4.0.0-beta.19 declares `TimeWarp.Terminal` `2.0.0-beta.3` as a minimum, so beta.4 satisfies it. The recorded pin-pass result (`./bin/dev build` clean, `dotnet run --file tools/dev-cli/dev.cs -- --help` compiled against beta.4) covers the change; CI runs the dev CLI through the `workflow` command, so it exercises the new pin too. Round 2's M1–M8 remain fixed; the delta touches none of them.

Targeted command (one, read-only): `grep -i terminal ~/.nuget/packages/timewarp.nuru/4.0.0-beta.19/*.nuspec`, to confirm the task's claim that Nuru accepts beta.4. Result: `<dependency id="TimeWarp.Terminal" version="2.0.0-beta.3" …/>`, a minimum-version range.

## Issues

None.
