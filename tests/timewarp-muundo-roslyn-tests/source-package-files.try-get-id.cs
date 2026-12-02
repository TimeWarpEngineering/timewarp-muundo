#!/usr/bin/env -S dotnet --
#:project $(SourceDirectory)timewarp-muundo-roslyn/timewarp-muundo-roslyn.csproj
#:property AssemblyName=timewarp-muundo-roslyn-tests
#:property JsonSerializerIsReflectionEnabledByDefault=true
#:property DynamicCodeSupport=true

#region Purpose
// SourcePackageFiles recognises a package id from packageFolders, not only from .nuget/packages.
#endregion
#region Design
// A block namespace, not a file-scoped one: the runfile's top-level return has to sit above the
// namespace, and a file-scoped namespace cannot follow other members.
// The assets file is written under this test project and deleted before the method returns.
#endregion

#if !JARIBU_MULTI
return await TimeWarp.Jaribu.TestRunner.RunAllTests();
#endif

namespace SourcePackageFiles_
{

[TestTag("Reader")]
public class TryGetId_Given_
{
  [ModuleInitializer]
  internal static void Register() => RegisterTests<TryGetId_Given_>();

  [Proves(typeof(SourcePackageFiles), nameof(SourcePackageFiles.TryGetId))]
  public static async Task CustomFolder_Should_ReturnThePackageId()
  {
    string root = TempRoot();
    try
    {
      string packages = Path.Combine(root, "vendor");
      string file = Path.Combine(packages, "muundo.folded", "2.0.0", "content", "piece.cs");
      IReadOnlyList<string> folders = [Path.GetFullPath(packages).Replace('\\', '/')];

      bool found = SourcePackageFiles.TryGetId(file, folders, out string packageId);

      found.ShouldBeTrue();
      packageId.ShouldBe("muundo.folded");
      SourcePackageFiles.TryGetId(file, [], out _).ShouldBeFalse();
    }
    finally
    {
      if (Directory.Exists(root)) Directory.Delete(root, recursive: true);
    }

    await Task.CompletedTask;
  }

  [Proves(typeof(SourcePackageFiles), nameof(SourcePackageFiles.TryGetId))]
  public static async Task NugetFallback_Should_ReturnThePackageIdWhenNoFolderMatches()
  {
    string file = "/home/example/.nuget/packages/muundo.source.only/1.0.0/content/packed.cs";

    bool found = SourcePackageFiles.TryGetId(file, [], out string packageId);

    found.ShouldBeTrue();
    packageId.ShouldBe("muundo.source.only");
    await Task.CompletedTask;
  }

  [Proves(typeof(SourcePackageFiles), nameof(SourcePackageFiles.FoldersFor))]
  public static async Task AssetsFile_Should_SupplyThePackageFolders()
  {
    string root = TempRoot();
    try
    {
      string packages = Path.GetFullPath(Path.Combine(root, "vendor")).Replace('\\', '/');
      Directory.CreateDirectory(Path.Combine(root, "obj"));
      string assets = Path.Combine(root, "obj", "project.assets.json");
      await File.WriteAllTextAsync
      (
        assets,
        "{\n  \"packageFolders\": {\n    \"" + packages + "\": {}\n  }\n}\n"
      );

      IReadOnlyList<string> folders = SourcePackageFiles.FoldersFor(root);
      string file = Path.Combine(packages, "muundo.folded", "3.1.0", "lib", "piece.cs");

      folders.ShouldBe([packages]);
      SourcePackageFiles.TryGetId(file, folders, out string packageId).ShouldBeTrue();
      packageId.ShouldBe("muundo.folded");
    }
    finally
    {
      if (Directory.Exists(root)) Directory.Delete(root, recursive: true);
    }

    await Task.CompletedTask;
  }

  private static string TempRoot()
  {
    string root = Path.Combine
    (
      RepoRoot(),
      "tests",
      "timewarp-muundo-roslyn-tests",
      "temp-package-folders-" + Guid.NewGuid().ToString("N")
    );
    Directory.CreateDirectory(root);
    return root;
  }

  private static string RepoRoot()
  {
    DirectoryInfo? directory = new(Directory.GetCurrentDirectory());
    while (directory is not null)
    {
      if (File.Exists(Path.Combine(directory.FullName, "timewarp-muundo.slnx"))) return directory.FullName;
      directory = directory.Parent;
    }

    throw new InvalidOperationException("Repository root was not found from the working directory.");
  }
}

}
