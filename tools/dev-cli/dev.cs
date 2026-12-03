#!/usr/bin/env -S dotnet --
// ═══════════════════════════════════════════════════════════════════════════════
// DEV CLI - timewarp-muundo DEVELOPMENT TOOL
// ═══════════════════════════════════════════════════════════════════════════════
//
// Usage:
//   As runfile:  dotnet run tools/dev-cli/dev.cs -- <command>
//   As AOT:      ./bin/dev <command>
//
// Run `./bin/dev --help` for available commands.
//
// To bootstrap:
//   dotnet run tools/dev-cli/dev.cs -- self-install
//   direnv allow
//   dev --help
// ═══════════════════════════════════════════════════════════════════════════════

#region Purpose
// Entry point for the dev CLI
#endregion
#region Design
// Thin wrapper around TimeWarp.Nuru. Shared endpoints (clean, self-install,
// check-version, release) come from TimeWarp.Nuru.DevCli and require the DI
// registrations below (NURU050 names any that are missing).
// UseTelemetry is required by the dev-cli-telemetry audit check. A run exports
// spans only when OTEL_EXPORTER_OTLP_ENDPOINT is set; unset exports nothing.
// TimeWarp.Ramani.Packages and TimeWarp.Pele restore from github-timewarp. PrepareAsync fills the
// NuGet credential from gh when the command restores and CI has not already set it.
// build, test, pack, and workflow restore. Other commands do not call gh.
#endregion

// TimeWarp.Ramani.Packages and TimeWarp.Pele restore from the github-timewarp source (nuget.config).
// A command that restores fills NuGetPackageSourceCredentials_github-timewarp from `gh auth token`
// when CI has not set it. Nested dotnet processes inherit it. The token is never printed.
if (GitHubPackagesRestore.CommandRestores(args))
{
  await GitHubPackagesRestore.PrepareAsync();
}

NuruApp app = NuruApp.CreateBuilder()
  .WithName("dev")
  .WithDescription("Development CLI for timewarp-muundo")
  .UseTelemetry(options => options.ServiceName = "timewarp-muundo-dev")
  .ConfigureServices(services =>
  {
    services.AddSingleton<IRepoCleanService, RepoCleanService>();
    services.AddSingleton<NuGetVersionService>();
    services.AddSingleton<IRepoConfigService, RepoConfigService>();
    services.AddSingleton<IPackableProjectService, PackableProjectService>();
  })
  .DiscoverEndpoints()
  .Build();

return await app.RunAsync(args);
