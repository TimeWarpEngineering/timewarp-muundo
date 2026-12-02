#region Purpose
// Lists the projects a solution file names.
#endregion
#region Design
// .slnx is XML. .sln is the classic Project("...") = "name", "path", "guid" lines. Both are read
// here so a project that fails to load can be opened on its own and reported. Solution folders
// have no project-file extension and are skipped.
#endregion

namespace TimeWarp.Muundo.Roslyn;

internal static class SolutionProjectList
{
  internal static IReadOnlyList<string> FromSolution(string solutionPath)
  {
    if (solutionPath.EndsWith(".slnx", StringComparison.OrdinalIgnoreCase))
    {
      return FromSlnx(solutionPath);
    }

    return FromSln(solutionPath);
  }

  private static IReadOnlyList<string> FromSlnx(string solutionPath)
  {
    XDocument document = XDocument.Load(solutionPath);
    string directory = Path.GetDirectoryName(solutionPath) ?? "";
    List<string> paths = [];
    if (document.Root is null) return paths;

    foreach (XElement element in document.Root.Descendants())
    {
      if (!string.Equals(element.Name.LocalName, "Project", StringComparison.Ordinal)) continue;
      string? path = element.Attribute("Path")?.Value;
      if (string.IsNullOrWhiteSpace(path)) continue;
      paths.Add(Path.GetFullPath(Path.Combine(directory, path.Trim())));
    }

    return Distinct(paths);
  }

  private static IReadOnlyList<string> FromSln(string solutionPath)
  {
    string directory = Path.GetDirectoryName(solutionPath) ?? "";
    List<string> paths = [];
    foreach (string line in File.ReadLines(solutionPath))
    {
      string trimmed = line.Trim();
      if (!trimmed.StartsWith("Project(", StringComparison.Ordinal)) continue;
      int equals = trimmed.IndexOf('=');
      if (equals < 0) continue;
      string[] quoted = Quoted(trimmed[(equals + 1)..]);
      if (quoted.Length < 2 || !quoted[1].EndsWith("proj", StringComparison.OrdinalIgnoreCase)) continue;
      paths.Add(Path.GetFullPath(Path.Combine(directory, quoted[1].Replace('\\', '/'))));
    }

    return Distinct(paths);
  }

  private static string[] Quoted(string text)
  {
    List<string> values = [];
    int index = 0;
    while (index < text.Length)
    {
      int start = text.IndexOf('"', index);
      if (start < 0) break;
      int end = text.IndexOf('"', start + 1);
      if (end < 0) break;
      values.Add(text[(start + 1)..end]);
      index = end + 1;
    }

    return values.ToArray();
  }

  private static string[] Distinct(List<string> paths)
  {
    HashSet<string> seen = new(StringComparer.OrdinalIgnoreCase);
    List<string> distinct = [];
    foreach (string path in paths)
    {
      if (seen.Add(path)) distinct.Add(path);
    }

    return distinct.ToArray();
  }
}
