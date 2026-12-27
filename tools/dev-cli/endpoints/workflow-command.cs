#region Purpose
// Executes the CI workflow: verify on push and pull request, promote and push on release.
#endregion
#region Design
// Mode comes from CiModeDetector (TimeWarp.Nuru.DevCli): --mode wins, else
// GITHUB_EVENT_NAME (release -> Release, workflow_dispatch -> Merge, so a plain
// dispatch never publishes). --mode and --api-key match .github/workflows/workflow.yml.
//
// PR/merge: self-install -> clean -> build -> test -> package smoke.
// Self-install uses the runfile because bin/dev is gitignored and missing on a
// fresh CI checkout. Later steps use ./bin/dev (bin/dev.exe on Windows).
// The build decision is PullRequestBuildClassifier.DecideAsync from
// TimeWarp.Nuru.DevCli, the fleet rule (timewarp-nuru 595). A pull_request
// whose every path is a declared non-build path skips self-install, clean,
// build, and test; push, a local run, and anything the classifier cannot read
// build. Repo additions go in .tools/timewarp/dev-cli/dev.jsonc under pullRequestBuild, not
// in this file. The dev-workflow-classifier audit check looks for the call.
// The build step is a Release build, which packs the libraries into
// artifacts/packages (GeneratePackageOnBuild + PackageOutputPath in
// source/Directory.Build.props). The master push upload in workflow.yml
// uploads those nupkgs as Packages-N for `dev release`.
//
// Release: tag gate -> check-version -> locate CI run -> download Packages-* ->
// verify package set -> push. It runs in-process and does not build: it promotes
// the nupkgs the master push uploaded (Nuru 458 build-once/promote). The push
// target is nuget.org (NuGetOrgSource) with --skip-duplicate. The key is --api-key,
// else NUGET_API_KEY; in Actions it is the short-lived key from the nuget/login
// OIDC step (Trusted Publishing, muundo task 012). Release refuses to start without
// a key. The release steps are in workflow-command.release.cs, ported from
// timewarp-pele because the pinned TimeWarp.Nuru.DevCli ships no workflow command
// and no push source setting (muundo task 009).
// This command does not attest. `dev release` is the human tag + GitHub Release cut.
#endregion

namespace DevCli.Commands;

[NuruRoute("workflow", Description = "Execute full CI/CD pipeline (mode-aware)")]
public sealed partial class WorkflowCommand : ICommand<Unit>
{
  internal const string NuGetOrgSource = "https://api.nuget.org/v3/index.json";

  internal const string ApiKeyVariable = "NUGET_API_KEY";

  [Option("mode", "m", Description = "CI mode: pr, merge, or release (auto-detected from GITHUB_EVENT_NAME)")]
  public string? Mode { get; set; }

  [Option("api-key", Description = "nuget.org API key for the release push (the nuget/login OIDC key in Actions; falls back to NUGET_API_KEY)")]
  public string? ApiKey { get; set; }

  internal sealed partial class Handler : IRequestHandler<WorkflowCommand, Unit>
  {
    private readonly ITerminal Terminal;
    private readonly NuGetVersionService NuGetVersionService;
    private readonly IRepoConfigService RepoConfigService;
    private readonly IPackableProjectService PackableProjectService;
    private CancellationToken CancellationToken;
    private string RepoRoot = null!;
    private string DevBin = null!;

    public Handler
    (
      ITerminal terminal,
      NuGetVersionService nuGetVersionService,
      IRepoConfigService repoConfigService,
      IPackableProjectService packableProjectService
    )
    {
      Terminal = terminal;
      NuGetVersionService = nuGetVersionService;
      RepoConfigService = repoConfigService;
      PackableProjectService = packableProjectService;
    }

    public async ValueTask<Unit> Handle(WorkflowCommand command, CancellationToken ct)
    {
      ArgumentNullException.ThrowIfNull(command);
      CancellationToken = ct;

      string? eventName = Environment.GetEnvironmentVariable("GITHUB_EVENT_NAME");
      CiMode ciMode;
      try
      {
        ciMode = CiModeDetector.DetermineMode(command.Mode, eventName);
      }
      catch (ArgumentException argumentException)
      {
        Terminal.WriteErrorLine(argumentException.Message);
        Environment.ExitCode = 1;
        return Unit.Value;
      }

      if (!FindRepoRoot()) return Unit.Value;
      Terminal.WriteLine($"CI mode: {ciMode} (GITHUB_EVENT_NAME: {eventName ?? "(not set)"})");

      if (ciMode == CiMode.Release)
      {
        await RunReleaseAsync(command.ApiKey);
        return Unit.Value;
      }

      PullRequestBuildDecision pullRequestBuildDecision = await PullRequestBuildClassifier.DecideAsync(RepoRoot, ct);
      Terminal.WriteLine(pullRequestBuildDecision.Message);
      if (!pullRequestBuildDecision.RequiresBuild)
      {
        Terminal.WriteLine("\nWorkflow completed successfully!".Green());
        return Unit.Value;
      }

      Terminal.WriteLine("Pipeline: self-install -> clean -> build -> test -> package smoke");
      if (!await SelfInstallAsync()) return Unit.Value;
      if (!await RunStepAsync("clean", "Clean failed!")) return Unit.Value;
      if (!await RunStepAsync("build", "Build failed!")) return Unit.Value;
      if (!await RunStepAsync("test", "Tests failed!")) return Unit.Value;
      int exitCode = await Shell.Builder("pwsh")
        .WithArguments("-NoProfile", "-File", "tools/package-smoke/run.ps1")
        .WithWorkingDirectory(RepoRoot)
        .WithNoValidation()
        .RunAsync(CancellationToken);
      if (exitCode != 0)
      {
        Terminal.WriteErrorLine("Packed consumer tests failed!".Red());
        Environment.ExitCode = exitCode;
        return Unit.Value;
      }

      Terminal.WriteLine("\nWorkflow completed successfully!".Green());
      return Unit.Value;
    }

    private bool FindRepoRoot()
    {
      string? root = Git.FindRoot();
      if (root is null)
      {
        Terminal.WriteErrorLine("Error: could not find repository root.");
        Environment.ExitCode = 1;
        return false;
      }

      RepoRoot = root;
      string binaryName = OperatingSystem.IsWindows() ? "dev.exe" : "dev";
      DevBin = Path.Combine(RepoRoot, "bin", binaryName);
      Terminal.WriteLine("Starting CI workflow...");
      return true;
    }

    private async Task<bool> SelfInstallAsync()
    {
      int exitCode = await DotNet.Run()
        .WithTarget(RunTarget.File("tools/dev-cli/dev.cs"))
        .WithArguments("self-install")
        .WithWorkingDirectory(RepoRoot)
        .WithNoValidation()
        .RunAsync(CancellationToken);

      if (exitCode != 0)
      {
        Terminal.WriteErrorLine("Self-install failed!".Red());
        Environment.ExitCode = exitCode;
        return false;
      }

      return true;
    }

    private async Task<bool> RunStepAsync(string subcommand, string failureMessage)
    {
      int exitCode = await Shell.Builder(DevBin)
        .WithArguments(subcommand)
        .WithNoValidation()
        .RunAsync(CancellationToken);

      if (exitCode != 0)
      {
        Terminal.WriteErrorLine(failureMessage.Red());
        Environment.ExitCode = exitCode;
        return false;
      }

      return true;
    }
  }
}
