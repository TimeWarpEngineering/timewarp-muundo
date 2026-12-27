#region Purpose
// Reads a .slnx into projects, folders, and the lines that name them.
#endregion
#region Design
// Folder parentage is the Folder element's Name with slashes trimmed. /source/app/ is the parent
// string source/app. Nested Folder elements use the innermost Name. Projects outside a folder
// have no parent.
#endregion

namespace TimeWarp.Muundo;

internal static class SlnxDocument
{
  internal readonly record struct ProjectEntry(string Name, string RelativePath, string FullPath, string? Parent, int Line);

  internal static IReadOnlyList<ProjectEntry> Load(string solutionPath)
  {
    XDocument solutionXDocument;
    try
    {
      solutionXDocument = XDocument.Load(solutionPath, LoadOptions.SetLineInfo);
    }
    catch (XmlException xmlException)
    {
      throw new XmlException($"'{solutionPath}': {xmlException.Message}", xmlException, xmlException.LineNumber, xmlException.LinePosition);
    }

    if (solutionXDocument.Root is null || !string.Equals(solutionXDocument.Root.Name.LocalName, "Solution", StringComparison.Ordinal))
    {
      throw new InvalidOperationException($"'{solutionPath}' has no Solution root.");
    }

    string solutionDirectory = Path.GetDirectoryName(Path.GetFullPath(solutionPath))
      ?? throw new InvalidOperationException($"'{solutionPath}' has no directory.");
    List<ProjectEntry> projects = [];
    ReadElements(solutionXDocument.Root, parentFolder: null, projects, solutionDirectory);
    return projects;
  }

  private static void ReadElements
  (
    XElement parent,
    string? parentFolder,
    List<ProjectEntry> projects,
    string solutionDirectory
  )
  {
    foreach (XElement element in parent.Elements())
    {
      if (string.Equals(element.Name.LocalName, "Folder", StringComparison.Ordinal))
      {
        string? folderName = NormalizeFolder(element.Attribute("Name")?.Value);
        ReadElements(element, folderName ?? parentFolder, projects, solutionDirectory);
        continue;
      }

      if (!string.Equals(element.Name.LocalName, "Project", StringComparison.Ordinal)) continue;

      string? path = element.Attribute("Path")?.Value;
      if (string.IsNullOrWhiteSpace(path)) continue;

      string relative = path.Trim().Replace('\\', '/');
      string full = Path.GetFullPath(Path.Combine(solutionDirectory, relative));
      string projectName = Path.GetFileNameWithoutExtension(relative);
      if (string.IsNullOrEmpty(projectName)) continue;

      projects.Add(new ProjectEntry(projectName, relative, full, parentFolder, LineOf(element)));
    }
  }

  private static string? NormalizeFolder(string? name)
  {
    if (string.IsNullOrWhiteSpace(name)) return null;
    string trimmed = name.Trim().Replace('\\', '/').Trim('/');
    return trimmed.Length == 0 ? null : trimmed;
  }

  private static int LineOf(XElement element)
  {
    IXmlLineInfo info = element;
    if (!info.HasLineInfo() || info.LineNumber < 1)
    {
      throw new InvalidOperationException($"Solution element {element.Name.LocalName} has no line number.");
    }

    return info.LineNumber;
  }
}
