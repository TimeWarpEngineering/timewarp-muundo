#!/usr/bin/env -S dotnet --
#:project $(SourceDirectory)timewarp-muundo/timewarp-muundo.csproj

#region Purpose
// SolutionReader.ListProjects on directories built in a temp folder: the skip rule and duplicate names.
#endregion
#region Design
// The trees are written at test time because bin/, obj/, and ignored directories cannot be
// committed under this repository's .gitignore. A block namespace, not a file-scoped one: the
// runfile's top-level return has to sit above the namespace.
#endregion

#if !JARIBU_MULTI
return await TimeWarp.Jaribu.TestRunner.RunAllTests();
#endif

namespace SolutionReader_
{

[TestTag("Reader")]
public class ListProjects_Given_
{
  [ModuleInitializer]
  internal static void Register() => RegisterTests<ListProjects_Given_>();

  [Proves(typeof(SolutionReader), nameof(SolutionReader.ListProjects))]
  public static async Task AssemblyNames_Should_FollowUnconditionalImportsAndProjectOverrides()
  {
    string root = TempDirectory();
    try
    {
      Write(root, "Directory.Build.props", "<Project><Import Project='names.props' /></Project>");
      Write(root, "names.props", "<Project><PropertyGroup><AssemblyName>Shared</AssemblyName></PropertyGroup></Project>");
      Write(root, "app.csproj", """
        <Project>
          <PropertyGroup>
            <AssemblyName>$(Prefix).App</AssemblyName>
            <AssemblyName> App </AssemblyName>
            <AssemblyName Condition="false">Conditional</AssemblyName>
          </PropertyGroup>
          <ItemGroup><ProjectReference Include="lib.csproj" /></ItemGroup>
        </Project>
        """);
      Project(root, "lib.csproj");

      ProjectSet projectSet = SolutionReader.ListProjects(Path.Combine(root, "app.csproj"));
      projectSet.Projects[0].Name.ShouldBe("app");
      projectSet.Projects[0].AssemblyName.ShouldBe("App");
      projectSet.Projects[1].AssemblyName.ShouldBe("Shared");
      SolutionReader.Read(projectSet).UnresolvedReferences.ShouldBeEmpty();
    }
    finally
    {
      Directory.Delete(root, true);
    }

    await Task.CompletedTask;
  }

  [Proves(typeof(SolutionReader), nameof(SolutionReader.ListProjects))]
  public static async Task DirectoryWithSkippedFolders_Should_ListOnlyTheProjectsTheRuleKeeps()
  {
    string root = TempDirectory();
    try
    {
      Write(root, ".gitignore", "ignored/\n*.skip.csproj\n# comment\n");
      Project(root, "keep/keep.csproj");
      Project(root, "bin/stale/stale.csproj");
      Project(root, "obj/generated/generated.csproj");
      Project(root, "Bin/upper/upper.csproj");
      Project(root, ".hidden/secret/secret.csproj");
      Project(root, "ignored/dropped/dropped.csproj");
      Project(root, "files/one.skip.csproj");
      Write(root, "nested/.gitignore", "deep/\n!kept.skip.csproj\n");
      Project(root, "nested/deep/deep.csproj");
      Project(root, "nested/inner/inner.csproj");
      Project(root, "nested/kept.skip.csproj");

      ProjectSet projects = SolutionReader.ListProjects(root);

      projects.Kind.ShouldBe(ProjectSetKind.Directory);
      projects.Projects.Select(project => project.Path).ToArray()
        .ShouldBe(["keep/keep.csproj", "nested/inner/inner.csproj", "nested/kept.skip.csproj"]);
      projects.Projects[0].Parent.ShouldBe("keep");
      projects.Projects[0].AssemblyName.ShouldBe("keep");
      projects.Projects[2].Parent.ShouldBe("nested");
      projects.UnlistedProjects.ShouldBeEmpty();
    }
    finally
    {
      Directory.Delete(root, true);
    }

    await Task.CompletedTask;
  }

  [Proves(typeof(SolutionReader), nameof(SolutionReader.ListProjects))]
  public static async Task DirectoryInsideARepository_Should_HonorTheRepositoryGitIgnore()
  {
    string root = TempDirectory();
    try
    {
      Directory.CreateDirectory(Path.Combine(root, ".git"));
      Write(root, ".gitignore", "generated/\n**/[Ss]cratch/*\n");
      Project(root, "sub/generated/made/made.csproj");
      Project(root, "sub/scratch/try/try.csproj");
      Project(root, "sub/real/real.csproj");

      ProjectSet projects = SolutionReader.ListProjects(Path.Combine(root, "sub"));

      projects.Projects.Select(project => project.Path).ToArray().ShouldBe(["real/real.csproj"]);
      projects.RootDirectory.ShouldBe(Path.Combine(root, "sub"));
    }
    finally
    {
      Directory.Delete(root, true);
    }

    await Task.CompletedTask;
  }

  [Proves(typeof(SolutionReader), nameof(SolutionReader.ListProjects))]
  public static async Task DirectoryWithTwoProjectsOfOneName_Should_NameBothPaths()
  {
    string root = TempDirectory();
    try
    {
      Project(root, "one/app/app.csproj");
      Project(root, "two/app/app.csproj");

      InvalidOperationException exception = Should.Throw<InvalidOperationException>(() => SolutionReader.Read(root));

      exception.Message.ShouldContain("'app'");
      exception.Message.ShouldContain("one/app/app.csproj");
      exception.Message.ShouldContain("two/app/app.csproj");
    }
    finally
    {
      Directory.Delete(root, true);
    }

    await Task.CompletedTask;
  }

  [Proves(typeof(SolutionReader), nameof(SolutionReader.ListProjects))]
  public static async Task DirectoryWithASolution_Should_ReadTheSolution()
  {
    string root = TempDirectory();
    try
    {
      Write(root, Path.GetFileName(root) + ".slnx", "<Solution>\n  <Project Path=\"app/app.csproj\" />\n</Solution>\n");
      Project(root, "app/app.csproj");
      Project(root, "loose/loose.csproj");

      ProjectSet projects = SolutionReader.ListProjects(root);

      projects.Kind.ShouldBe(ProjectSetKind.Solution);
      projects.Projects.ShouldHaveSingleItem().Name.ShouldBe("app");
      projects.UnlistedProjects.ShouldBe(["loose/loose.csproj"]);
    }
    finally
    {
      Directory.Delete(root, true);
    }

    await Task.CompletedTask;
  }

  [Proves(typeof(SolutionReader), nameof(SolutionReader.ListProjects))]
  public static async Task SeveralSolutions_Should_PreferTheSolutionNamedAfterTheDirectory()
  {
    string root = TempDirectory();
    try
    {
      string preferred = Path.Combine(root, Path.GetFileName(root) + ".slnx");
      string other = Path.Combine(root, "other.slnx");
      File.WriteAllText(preferred, "<Solution />");
      File.WriteAllText(other, "<Solution />");
      SolutionReader.ListProjects(root).InputPath.ShouldBe(Path.GetFullPath(preferred));

      SolutionReader.ListProjects(root + Path.DirectorySeparatorChar).InputPath.ShouldBe(Path.GetFullPath(preferred));

      File.Delete(other);
      SolutionReader.ListProjects(root).InputPath.ShouldBe(Path.GetFullPath(preferred));
    }
    finally
    {
      Directory.Delete(root, true);
    }

    await Task.CompletedTask;
  }

  [Proves(typeof(SolutionReader), nameof(SolutionReader.ListProjects))]
  public static async Task UnlistedProjects_Should_ScanOnceOnFirstAccessAcrossBothReaders()
  {
    string root = TempDirectory();
    try
    {
      Write(root, "sample.slnx", "<Solution><Project Path=\"missing.csproj\" /></Solution>");
      ProjectSet projects = SolutionReader.ListProjects(root);
      SolutionReadResult result = SolutionReader.Read(projects);
      result.MissingProjects.ShouldBeSameAs(projects.MissingProjects);

      Project(root, "late.csproj");
      result.UnlistedProjects.ShouldBe(["late.csproj"]);
      Project(root, "later.csproj");
      projects.UnlistedProjects.ShouldBeSameAs(result.UnlistedProjects);
      projects.UnlistedProjects.ShouldBe(["late.csproj"]);
    }
    finally
    {
      Directory.Delete(root, true);
    }

    await Task.CompletedTask;
  }

  private static string TempDirectory()
  {
    string root = Path.Combine(Path.GetTempPath(), "muundo-list-" + Guid.NewGuid().ToString("N"));
    Directory.CreateDirectory(root);
    return root;
  }

  private static void Project(string root, string relative)
  {
    Write(root, relative, "<Project Sdk=\"Microsoft.NET.Sdk\">\n</Project>\n");
  }

  private static void Write(string root, string relative, string content)
  {
    string path = Path.Combine(root, relative.Replace('/', Path.DirectorySeparatorChar));
    Directory.CreateDirectory(Path.GetDirectoryName(path)!);
    File.WriteAllText(path, content);
  }
}
}
