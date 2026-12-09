#region Purpose
// Finds every *.csproj under a directory, the way a solution-less read and the unlisted-project check need.
#endregion
#region Design
// The skip rule: a directory named bin or obj (any letter case), a directory whose name starts
// with a dot, a symbolic link to a directory, and a directory or file that the .gitignore files in
// GitIgnoreRules ignore. The scan root itself is never skipped. A project file is a file whose
// extension is .csproj (any letter case). Paths come back full and in ordinal order of the path
// relative to the root, so two scans of the same tree match.
#endregion

namespace TimeWarp.Muundo;

internal static class ProjectDiscovery
{
  private static readonly EnumerationOptions Listing = new()
  {
    RecurseSubdirectories = false,
    IgnoreInaccessible = true,
    AttributesToSkip = 0,
    MatchType = MatchType.Simple
  };

  internal static IReadOnlyList<string> FindProjects(string root)
  {
    string full = Path.GetFullPath(root);
    List<string> found = [];
    Walk(new DirectoryInfo(full), GitIgnoreRules.ForRoot(full), found);
    return found
      .OrderBy(path => Path.GetRelativePath(full, path).Replace('\\', '/'), StringComparer.Ordinal)
      .ToArray();
  }

  private static void Walk(DirectoryInfo directory, GitIgnoreRules rules, List<string> found)
  {
    foreach (FileInfo file in directory.EnumerateFiles("*", Listing))
    {
      if (!file.Extension.Equals(".csproj", StringComparison.OrdinalIgnoreCase)) continue;
      if (rules.IsIgnored(file.FullName, isDirectory: false)) continue;
      found.Add(file.FullName);
    }

    foreach (DirectoryInfo child in directory.EnumerateDirectories("*", Listing))
    {
      if (IsSkippedName(child.Name)) continue;
      if (child.LinkTarget is not null) continue;
      if (rules.IsIgnored(child.FullName, isDirectory: true)) continue;
      Walk(child, rules.With(child.FullName), found);
    }
  }

  private static bool IsSkippedName(string name)
  {
    return name.StartsWith('.')
      || name.Equals("bin", StringComparison.OrdinalIgnoreCase)
      || name.Equals("obj", StringComparison.OrdinalIgnoreCase);
  }
}
