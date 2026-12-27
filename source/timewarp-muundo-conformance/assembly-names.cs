#region Purpose
// Maps a project file name to the assembly name a package model binds.
#endregion
#region Design
// Package.BoundName is an assembly name or a namespace. SolutionReader names a project by its
// file, so a check has to read AssemblyName before it can match. The project file wins over
// Directory.Build.props, which is the import order MSBuild uses. An AssemblyName is skipped when
// it or any ancestor carries a Condition, and when an ancestor is a Target, When, or Otherwise.
// A value that still contains $( is skipped. The projects come from the same ProjectSet the readers
// use, so a solution, a project, or a directory names the same projects here.
#endregion

namespace TimeWarp.Muundo.Conformance;

internal static class AssemblyNames
{
  internal static Dictionary<string, string> For(IEnumerable<ProjectSetEntry> projects)
  {
    Dictionary<string, string> names = new(StringComparer.Ordinal);
    foreach (ProjectSetEntry project in projects)
    {
      if (names.ContainsKey(project.Name)) continue;
      names.Add(project.Name, Read(project.FullPath, project.Name));
    }

    return names;
  }

  private static string Read(string projectPath, string stem)
  {
    string? fromProject = LastUnconditional(projectPath);
    if (fromProject is not null) return fromProject;

    string? props = Nearest(projectPath, "Directory.Build.props");
    string? fromProps = props is null ? null : LastUnconditional(props);
    return fromProps ?? stem;
  }

  private static string? LastUnconditional(string file)
  {
    if (!File.Exists(file)) return null;

    string? found = null;
    XDocument document = XDocument.Load(file);
    foreach (XElement element in document.Descendants())
    {
      if (!string.Equals(element.Name.LocalName, "AssemblyName", StringComparison.Ordinal)) continue;
      if (IsConditional(element)) continue;

      string value = element.Value.Trim();
      if (value.Length == 0 || value.Contains("$(", StringComparison.Ordinal)) continue;
      found = value;
    }

    return found;
  }

  private static bool IsConditional(XElement element)
  {
    for (XElement? ancestor = element; ancestor is not null; ancestor = ancestor.Parent)
    {
      if (ancestor.Attribute("Condition") is not null) return true;
      if (ReferenceEquals(ancestor, element)) continue;

      string localName = ancestor.Name.LocalName;
      if (localName is "Target" or "When" or "Otherwise") return true;
    }

    return false;
  }

  private static string? Nearest(string projectPath, string fileName)
  {
    DirectoryInfo? directory = new FileInfo(projectPath).Directory;
    while (directory is not null)
    {
      string candidate = Path.Combine(directory.FullName, fileName);
      if (File.Exists(candidate)) return candidate;
      directory = directory.Parent;
    }

    return null;
  }
}
