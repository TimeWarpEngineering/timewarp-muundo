# Work — 017 Refresh outdated NuGet packages

## Goal (implementer restatement)

Refresh outdated NuGet packages in TimeWarpEngineering/timewarp-muundo (filter TimeWarp*).

- TimeWarp.SourceGenerators 1.0.0-beta.22 -> 1.0.0-beta.23 (dev-only)
- TimeWarp.Build.Tasks 2.0.1-beta.3 -> 2.0.1-beta.4 (dev-only)
- TimeWarp.Terminal 2.0.0-beta.8 -> 2.0.0-beta.9 (dev-only: tools/dev-cli)
- TimeWarp.Ramani.Packages 1.0.0-beta.32 -> 1.0.0-beta.34 (library)
- TimeWarp.Pele 1.0.0-beta.7 -> 1.0.0-beta.8 (library)
- TimeWarp.DevTools.Diagrams 1.0.0-beta.6 -> 1.0.0-beta.8 (library)
- Bump the dev-only pins in this same task, so one release carries them.
- After the bump, build. Commit the bump.
- For each new diagnostic id run `ganda repo fix <ID> --dry-run`; apply shipped code fixes with `ganda repo fix <ID>` and commit; hand-fix ids with no code fix and leftover sites; hand-fix ids whose fix deletes text (TWA0053).
- Edit Directory.Packages.props in this repo only.
- Set `<Version>` in source/Directory.Build.props from 1.0.0-beta.9 to 1.0.0-beta.10 (`-beta.N`, never `+beta.N`).
