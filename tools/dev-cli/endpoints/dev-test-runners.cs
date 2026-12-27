#region Purpose
// Run the solution through Microsoft.Testing.Platform and named files through Jaribu.
#endregion
#region Design
// DevTestSession calls only RunFileAsync when files are present. The first file
// satisfies Jaribu's required suite path without introducing a separate suite runfile.
// DevCli beta.31's Jaribu runner still calls WithFile. Published Amuru.Tools
// beta.19 takes a typed run target instead.
// Delete JaribuRunfileExtensions when DevCli's Jaribu runner calls WithTarget.
#endregion

namespace DevCli;

internal static partial class DevTestRunners
{
  static partial void ConfigureRunner(TestCommand testCommand, ref IDevTestRunner? devTestRunner) =>
    devTestRunner = testCommand.Files is { Length: > 0 } files
      ? new JaribuDevTestRunner(files[0])
      : new DotNetDevTestRunner();
}

internal static class JaribuRunfileExtensions
{
  public static DotNetRunBuilder WithFile(this DotNetRunBuilder dotNetRunBuilder, string runfile) =>
    dotNetRunBuilder.WithTarget(RunTarget.File(runfile));
}
