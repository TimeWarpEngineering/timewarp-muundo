# Bump pins in TimeWarpEngineering/timewarp-muundo

## Description

Bump pins in TimeWarpEngineering/timewarp-muundo.
An upstream repo released these packages in this wave, and the central pin is behind that version:
- TimeWarp.DevTools.Diagrams 1.0.0-beta.9 -> 1.0.0-beta.11 (library: source/timewarp-muundo-dev-tools/timewarp-muundo-dev-tools.csproj has no PrivateAssets=all)
- TimeWarp.Ramani.Packages 1.0.0-beta.39 -> 1.0.0-beta.41 (library: source/timewarp-muundo-conformance/timewarp-muundo-conformance.csproj has no PrivateAssets=all; a dev-only reference does not relax this pin)
Move each pin to the released version.

Version: set <Version> in source/Directory.Build.props from 1.0.0-beta.15 to 1.0.0-beta.16 in this pull request. The prerelease suffix is -beta.N, never +beta.N. The wave releases it after merge.

## Session

- Minted by ganda task wave run 20261231T120234Z-bfd3f2
- Wave plan: release 1.0.0-beta.16
