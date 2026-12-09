#region Purpose
// Reads a classic .sln into projects, folders, and the lines that name them.
#endregion
#region Design
// A Project("{type}") = "name", "path", "{id}" line whose path ends in proj is a project. A line
// whose type is the solution-folder type is a folder. The NestedProjects section maps a child id to
// its parent id, so a project's parent is its chain of folder names joined with '/', outermost
// first, the same shape SlnxDocument gives. Other sections are not read.
#endregion

namespace TimeWarp.Muundo;

internal static class SlnDocument
{
  private const string FolderType = "{2150E333-8FDC-42A3-9474-1A3956D46DE8}";

  internal static IReadOnlyList<SlnxDocument.ProjectEntry> Load(string solutionPath)
  {
    string solutionDirectory = Path.GetDirectoryName(Path.GetFullPath(solutionPath))
      ?? throw new InvalidOperationException($"'{solutionPath}' has no directory.");
    List<(string Id, string Name, string Path, int Line)> projects = [];
    Dictionary<string, string> folders = new(StringComparer.OrdinalIgnoreCase);
    Dictionary<string, string> parents = new(StringComparer.OrdinalIgnoreCase);
    bool inNested = false;
    int lineNumber = 0;

    foreach (string line in File.ReadLines(solutionPath))
    {
      lineNumber++;
      string trimmed = line.Trim();
      if (trimmed.StartsWith("GlobalSection(NestedProjects)", StringComparison.Ordinal))
      {
        inNested = true;
        continue;
      }

      if (inNested)
      {
        if (trimmed.StartsWith("EndGlobalSection", StringComparison.Ordinal))
        {
          inNested = false;
          continue;
        }

        int split = trimmed.IndexOf('=', StringComparison.Ordinal);
        if (split > 0) parents[trimmed[..split].Trim()] = trimmed[(split + 1)..].Trim();
        continue;
      }

      if (!trimmed.StartsWith("Project(", StringComparison.Ordinal)) continue;
      int equals = trimmed.IndexOf('=', StringComparison.Ordinal);
      if (equals < 0) continue;
      string[] head = Quoted(trimmed[..equals]);
      string[] values = Quoted(trimmed[(equals + 1)..]);
      if (values.Length < 3) continue;

      string type = head.Length > 0 ? head[0] : string.Empty;
      if (string.Equals(type, FolderType, StringComparison.OrdinalIgnoreCase))
      {
        folders[values[2]] = values[0];
        continue;
      }

      if (!values[1].EndsWith("proj", StringComparison.OrdinalIgnoreCase)) continue;
      projects.Add((values[2], values[0], values[1], lineNumber));
    }

    List<SlnxDocument.ProjectEntry> entries = [];
    foreach ((string id, _, string path, int line) in projects)
    {
      string relative = path.Trim().Replace('\\', '/');
      string full = Path.GetFullPath(Path.Combine(solutionDirectory, relative));
      string projectName = Path.GetFileNameWithoutExtension(relative);
      if (string.IsNullOrEmpty(projectName)) continue;
      entries.Add(new SlnxDocument.ProjectEntry(projectName, relative, full, FolderPath(id, folders, parents), line));
    }

    return entries;
  }

  private static string? FolderPath
  (
    string id,
    Dictionary<string, string> folders,
    Dictionary<string, string> parents
  )
  {
    List<string> names = [];
    HashSet<string> seen = new(StringComparer.OrdinalIgnoreCase);
    string current = id;
    while (parents.TryGetValue(current, out string? parent) && seen.Add(parent))
    {
      if (!folders.TryGetValue(parent, out string? name)) break;
      names.Add(name.Trim().Trim('/', '\\'));
      current = parent;
    }

    if (names.Count == 0) return null;
    names.Reverse();
    return string.Join('/', names);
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
}
