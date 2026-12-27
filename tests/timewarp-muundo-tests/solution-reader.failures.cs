#!/usr/bin/env -S dotnet --
#:project $(SourceDirectory)timewarp-muundo/timewarp-muundo.csproj

#region Purpose
// Verify that an unreadable project is reported with its path.
#endregion

#if !JARIBU_MULTI
return await TimeWarp.Jaribu.TestRunner.RunAllTests();
#endif

namespace SolutionReader_
{

[TestTag("Reader")]
public class Failures_Given_
{
  [ModuleInitializer]
  internal static void Register() => RegisterTests<Failures_Given_>();

  [Proves(typeof(SolutionReader), nameof(SolutionReader.Read))]
  public static async Task MalformedProject_Should_LeaveOtherProjectsReadable()
  {
    string root = Directory.CreateTempSubdirectory("muundo-read-").FullName;
    try
    {
      string app = Path.Combine(root, "app.csproj");
      string broken = Path.Combine(root, "broken.csproj");
      await File.WriteAllTextAsync(broken, "<Project>");
      await File.WriteAllTextAsync(app, """
        <Project><ItemGroup>
          <ProjectReference Include="broken.csproj" />
          <ProjectReference Include="lib.csproj" />
        </ItemGroup></Project>
        """);
      await File.WriteAllTextAsync(Path.Combine(root, "lib.csproj"), """
        <Project><ItemGroup><PackageReference Include="Useful" /></ItemGroup></Project>
        """);

      foreach (string input in new[] { app, root })
      {
        SolutionReadResult solutionReadResult = SolutionReader.Read(input);
        ProjectReadFailure projectReadFailure = solutionReadResult.ProjectFailures.ShouldHaveSingleItem();
        projectReadFailure.Project.ShouldBe("broken");
        projectReadFailure.Path.ShouldBe("broken.csproj");
        projectReadFailure.Diagnostics.ShouldHaveSingleItem().ShouldStartWith("broken.csproj:");
        solutionReadResult.MissingProjects.ShouldBeEmpty();
        solutionReadResult.UnresolvedProjectEdges.ShouldHaveSingleItem().To.ShouldBe("broken");
        solutionReadResult.Graph.Edges.Single(observedEdge => observedEdge.From == "lib" && observedEdge.To == "Useful").Evidence.File.ShouldBe("lib.csproj");
      }

      SolutionReader.Read(broken).ProjectFailures.ShouldHaveSingleItem().Path.ShouldBe("broken.csproj");
    }
    finally
    {
      Directory.Delete(root, recursive: true);
    }
  }

  [Proves(typeof(SolutionReader), nameof(SolutionReader.Read))]
  public static async Task MalformedImport_Should_DiscardPartialReferencesAndNameTheFile()
  {
    string root = Directory.CreateTempSubdirectory("muundo-import-").FullName;
    try
    {
      string project = Path.Combine(root, "app.csproj");
      await File.WriteAllTextAsync(project, """
        <Project>
          <ItemGroup><PackageReference Include="Partial" /></ItemGroup>
          <Import Project="broken.props" />
        </Project>
        """);
      await File.WriteAllTextAsync(Path.Combine(root, "broken.props"), "<Project>");

      SolutionReadResult solutionReadResult = SolutionReader.Read(project);

      solutionReadResult.Graph.Edges.ShouldBeEmpty();
      ProjectReadFailure projectReadFailure = solutionReadResult.ProjectFailures.ShouldHaveSingleItem();
      projectReadFailure.Path.ShouldBe("app.csproj");
      projectReadFailure.Diagnostics.ShouldHaveSingleItem().ShouldStartWith("broken.props:");
    }
    finally
    {
      Directory.Delete(root, recursive: true);
    }
  }

  [Proves(typeof(SolutionReader), nameof(SolutionReader.Read))]
  public static async Task MalformedSolution_Should_ThrowWithItsPath()
  {
    string root = Directory.CreateTempSubdirectory("muundo-solution-").FullName;
    try
    {
      string solution = Path.Combine(root, "broken.slnx");
      await File.WriteAllTextAsync(solution, "<Solution>");
      System.Xml.XmlException xmlException = Should.Throw<System.Xml.XmlException>(() => SolutionReader.Read(solution));
      xmlException.Message.ShouldContain(solution);
      System.Xml.XmlException cause = xmlException.InnerException.ShouldBeOfType<System.Xml.XmlException>();
      xmlException.LineNumber.ShouldBe(cause.LineNumber);
      xmlException.LinePosition.ShouldBe(cause.LinePosition);
      string position = $"Line {cause.LineNumber}, position {cause.LinePosition}.";
      xmlException.Message.Split(position, StringSplitOptions.None).Length.ShouldBe(2);
    }
    finally
    {
      Directory.Delete(root, recursive: true);
    }
  }
}

}
