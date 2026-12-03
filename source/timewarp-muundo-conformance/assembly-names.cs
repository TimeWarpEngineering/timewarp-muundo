#region Purpose
// Maps a project file name to the assembly name a package model binds.
#endregion
#region Design
// Package.BoundName is an assembly name or a namespace. SolutionReader names a project by its
// file, so a check has to read AssemblyName before it can match. The project file wins over
// Directory.Build.props, which is the import order MSBuild uses. A Condition on the element or
// its PropertyGroup is skipped, and so is a value that still contains $(. The path resolution
// matches SolutionReader so a directory argument selects the same .slnx.
#endregion

namespace TimeWarp.Muundo.Conformance;

internal static class AssemblyNames
{
  internal static Dictionary<string, string> For(string solutionPath)
  {
    string solution = Resolve(solutionPath);
    string? directory = Path.GetDirectoryName(solution);
    if (string.IsNullOrEmpty(directory))
    {
      throw new ArgumentException($"'{solutionPath}' has no directory.", nameof(solutionPath));
    }

    Dictionary<string, string> names = new(StringComparer.Ordinal);
    XDocument document = XDocument.Load(solution);
    if (document.Root is null)
    {
      return names;
    }

    foreach (XElement element in document.Descendants())
    {
      if (!string.Equals(element.Name.LocalName, "Project", StringComparison.Ordinal)) continue;
      string? relative = element.Attribute("Path")?.Value;
      if (string.IsNullOrWhiteSpace(relative)) continue;

      string full = Path.GetFullPath(Path.Combine(directory, relative));
      string stem = Path.GetFileNameWithoutExtension(full);
      if (stem.Length == 0 || names.ContainsKey(stem)) continue;
      names.Add(stem, Read(full, stem));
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
      if (element.Attribute("Condition") is not null) continue;
      if (element.Parent?.Attribute("Condition") is not null) continue;

      string value = element.Value.Trim();
      if (value.Length == 0 || value.Contains("$(", StringComparison.Ordinal)) continue;
      found = value;
    }

    return found;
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

  private static string Resolve(string path)
  {
    string full = Path.GetFullPath(path);
    if (File.Exists(full))
    {
      if (!full.EndsWith(".slnx", StringComparison.OrdinalIgnoreCase))
      {
        throw new ArgumentException($"Expected a .slnx file. '{path}' is not one.", nameof(path));
      }

      return full;
    }

    if (!Directory.Exists(full))
    {
      throw new ArgumentException($"'{path}' is not a .slnx file or a directory.", nameof(path));
    }

    string[] matches = Directory.EnumerateFiles(full)
      .Where(file => file.EndsWith(".slnx", StringComparison.OrdinalIgnoreCase))
      .OrderBy(file => file, StringComparer.Ordinal)
      .ToArray();

    if (matches.Length == 1) return Path.GetFullPath(matches[0]);

    string preferredName = Path.GetFileName(full) + ".slnx";
    string? preferred = matches.FirstOrDefault
    (
      file => string.Equals(Path.GetFileName(file), preferredName, StringComparison.OrdinalIgnoreCase)
    );
    if (preferred is not null) return Path.GetFullPath(preferred);

    if (matches.Length == 0)
    {
      throw new ArgumentException($"'{path}' contains no .slnx file.", nameof(path));
    }

    throw new ArgumentException
    (
      $"'{path}' contains more than one .slnx file: {string.Join(", ", matches.Select(Path.GetFileName))}.",
      nameof(path)
    );
  }
}
