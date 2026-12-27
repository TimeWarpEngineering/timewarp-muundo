#region Purpose
// Report that the repository has no samples
#endregion
#region Design
// Keep this route for dev-cli-capabilities until TimeWarpEngineering/timewarp-ganda#945.
#endregion

namespace DevCli.Commands;

[NuruRoute("verify-samples", Description = "Report sample availability")]
public sealed class VerifySamplesCommand : ICommand<Unit>
{
  internal sealed class Handler : IRequestHandler<VerifySamplesCommand, Unit>
  {
    private readonly ITerminal Terminal;

    public Handler(ITerminal terminal)
    {
      Terminal = terminal;
    }

    public ValueTask<Unit> Handle(VerifySamplesCommand command, CancellationToken ct)
    {
      Terminal.WriteLine("No samples in this repository");
      return ValueTask.FromResult(Unit.Value);
    }
  }
}
