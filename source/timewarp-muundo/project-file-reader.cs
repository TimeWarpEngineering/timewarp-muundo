#region Purpose
// Collects the assembly name and ProjectReference and PackageReference items from a project file and the props it imports.
#endregion
#region Design
// The reader does not evaluate MSBuild. It reads the project file, the nearest Directory.Build.props
// and Directory.Build.targets walking up from the project, and Import paths it can resolve: a literal
// path, $(MSBuildThisFileDirectory), $(MSBuildProjectDirectory), and
// $([MSBuild]::GetPathOfFileAbove('file', 'start')). A Condition is not evaluated; the declared item
// is still collected. An import whose path contains '$' or that is not on disk is skipped.
// A failed import discards the partial references for that project.
// Read props, project, then targets, expanding each import in place once. Only unconditional literal
// removes cancel earlier includes of the same item type. A later include can add the item again.
// After those two substitutions, SolutionReader leaves off the graph an Include whose node name
// contains $(. A package name is the Include text. A project name is the file name without an
// extension, so $(SourceDirectory)x/x.csproj stays a project named x. The include is reported on
// UnresolvedReferences with the declaring file and line. The last nonempty unconditional
// AssemblyName wins in import order. Keep its source so an unevaluated name can be reported.
#endregion

namespace TimeWarp.Muundo;

internal sealed class ProjectFileReader
{
  internal readonly record struct DeclaredReference(bool IsProject, string Include, string File, int Line);

  internal readonly record struct AssemblyDeclaration(string Value, string File, int Line);

  private readonly List<DeclaredReference> ReferencesList = [];

  internal IReadOnlyList<DeclaredReference> References => ReferencesList;
  internal AssemblyDeclaration? LastAssemblyDeclaration { get; private set; }
  internal (string? File, string Message)? Diagnostic { get; private set; }

  internal ProjectFileReader(string projectPath)
  {
    if (!File.Exists(projectPath)) return;
    string directory = Path.GetDirectoryName(projectPath) ?? string.Empty;
    HashSet<string> visited = new(StringComparer.Ordinal);
    try
    {
      ReadFile(visited, projectPath, PathOfFileAbove("Directory.Build.props", directory));
      ReadFile(visited, projectPath, projectPath);
      ReadFile(visited, projectPath, PathOfFileAbove("Directory.Build.targets", directory));
      return;
    }
    catch (XmlException xmlException)
    {
      string file = Uri.TryCreate(xmlException.SourceUri, UriKind.Absolute, out Uri? sourceUri) && sourceUri.IsFile
        ? sourceUri.LocalPath
        : projectPath;
      Diagnostic = (file, xmlException.Message);
    }
    catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
    {
      Diagnostic = (null, exception.Message);
    }

    ReferencesList.Clear();
    LastAssemblyDeclaration = null;
  }

  private void ReadFile(HashSet<string> visited, string projectPath, string? file, bool conditional = false)
  {
    if (file is null || !visited.Add(file) || !File.Exists(file)) return;
    XDocument document = XDocument.Load(file, LoadOptions.SetLineInfo);
    if (document.Root is null) return;

    foreach (XElement element in document.Descendants())
    {
      string localName = element.Name.LocalName;
      if (string.Equals(localName, "Import", StringComparison.Ordinal))
      {
        string? import = ResolveImport(projectPath, file, element.Attribute("Project")?.Value);
        ReadFile(visited, projectPath, import, conditional || IsConditional(element));
        continue;
      }

      if (localName == "AssemblyName" && element.Parent?.Name.LocalName == "PropertyGroup")
      {
        string value = element.Value.Trim();
        if (!conditional && !IsConditional(element) && value.Length > 0)
        {
          LastAssemblyDeclaration = new AssemblyDeclaration(value, file, LineOf(element));
        }

        continue;
      }

      bool isProject = string.Equals(localName, "ProjectReference", StringComparison.Ordinal);
      bool isPackage = string.Equals(localName, "PackageReference", StringComparison.Ordinal);
      if (!isProject && !isPackage) continue;

      if (element.Attribute("Remove") is XAttribute removeXAttribute)
      {
        if (!element.AncestorsAndSelf().Any(ancestorXElement => ancestorXElement.Attribute("Condition") is not null))
        {
          RemoveReference(ReferencesList, isProject, removeXAttribute.Value.Trim());
        }

        continue;
      }

      string? include = element.Attribute("Include")?.Value;
      if (string.IsNullOrWhiteSpace(include)) continue;

      string resolved = ReplaceProperties(projectPath, file, include.Trim());
      ReferencesList.Add(new DeclaredReference(isProject, resolved, file, LineOf(element)));
    }
  }

  private static bool IsConditional(XElement xElement)
  {
    return xElement.AncestorsAndSelf().Any(ancestorXElement =>
      ancestorXElement.Attribute("Condition") is not null
      || ancestorXElement.Name.LocalName is "Target" or "When" or "Otherwise");
  }

  private static void RemoveReference(List<DeclaredReference> references, bool isProject, string value)
  {
    if (value.Length == 0 || value.AsSpan().ContainsAny('*', '?', ';')
      || value.Contains("$(", StringComparison.Ordinal)
      || value.Contains("@(", StringComparison.Ordinal)
      || value.Contains("%(", StringComparison.Ordinal)) return;

    if (isProject)
    {
      string path = value.Replace('\\', '/');
      references.RemoveAll(declaredReference => declaredReference.IsProject
        && ProjectSetReader.PathComparer.Equals(declaredReference.Include.Replace('\\', '/'), path));
    }
    else
    {
      references.RemoveAll(declaredReference => !declaredReference.IsProject
        && string.Equals(declaredReference.Include, value, StringComparison.OrdinalIgnoreCase));
    }
  }

  private static string? ResolveImport(string projectPath, string importingFile, string? raw)
  {
    if (string.IsNullOrWhiteSpace(raw)) return null;
    string resolved = ReplaceFunctions(ReplaceProperties(projectPath, importingFile, raw.Trim()), importingFile);
    if (resolved.Contains('$', StringComparison.Ordinal) || resolved.Contains('[', StringComparison.Ordinal)) return null;

    string baseDirectory = Path.GetDirectoryName(importingFile) ?? importingFile;
    return Path.GetFullPath(resolved, baseDirectory);
  }

  private static string ReplaceProperties(string projectPath, string importingFile, string text)
  {
    string projectDirectory = Path.GetDirectoryName(projectPath) ?? string.Empty;
    string thisDirectory = (Path.GetDirectoryName(importingFile) ?? string.Empty) + Path.DirectorySeparatorChar;
    return text
      .Replace("$(MSBuildThisFileDirectory)", thisDirectory, StringComparison.OrdinalIgnoreCase)
      .Replace("$(MSBuildProjectDirectory)", projectDirectory, StringComparison.OrdinalIgnoreCase);
  }

  private static string ReplaceFunctions(string text, string importingFile)
  {
    const string Token = "$([MSBuild]::GetPathOfFileAbove(";
    int start = text.IndexOf(Token, StringComparison.OrdinalIgnoreCase);
    if (start < 0) return text;

    int cursor = start + Token.Length;
    if (!TryReadQuoted(text, ref cursor, out string fileName)) return text;
    if (!SkipComma(text, ref cursor)) return text;
    if (!TryReadQuoted(text, ref cursor, out string startDirectory)) return text;
    if (!SkipToken(text, ref cursor, ')')) return text;
    if (!SkipToken(text, ref cursor, ')')) return text;

    string baseDirectory = Path.GetDirectoryName(importingFile) ?? importingFile;
    string? found = PathOfFileAbove(fileName, startDirectory, baseDirectory);
    string replacement = found ?? string.Empty;
    string updated = string.Concat(text.AsSpan(0, start), replacement, text.AsSpan(cursor));
    return ReplaceFunctions(updated, importingFile);
  }

  private static string? PathOfFileAbove(string fileName, string startDirectory)
  {
    return PathOfFileAbove(fileName, startDirectory, startDirectory);
  }

  private static string? PathOfFileAbove(string fileName, string startDirectory, string baseDirectory)
  {
    if (string.IsNullOrEmpty(fileName) || string.IsNullOrEmpty(startDirectory)) return null;
    string start = Path.IsPathRooted(startDirectory)
      ? startDirectory
      : Path.Combine(baseDirectory, startDirectory);
    string? directory;
    try
    {
      directory = Path.GetFullPath(start);
    }
    catch (ArgumentException)
    {
      return null;
    }

    while (!string.IsNullOrEmpty(directory))
    {
      string candidate = Path.Combine(directory, fileName);
      if (File.Exists(candidate)) return Path.GetFullPath(candidate);
      directory = Path.GetDirectoryName(directory);
    }

    return null;
  }

  private static bool TryReadQuoted(string text, ref int cursor, out string value)
  {
    SkipWhitespace(text, ref cursor);
    value = string.Empty;
    if (cursor >= text.Length) return false;
    char quote = text[cursor];
    if (quote is not '\'' and not '"') return false;
    cursor++;
    int end = text.IndexOf(quote, cursor);
    if (end < 0) return false;
    value = text[cursor..end];
    cursor = end + 1;
    return true;
  }

  private static bool SkipComma(string text, ref int cursor)
  {
    SkipWhitespace(text, ref cursor);
    if (cursor >= text.Length || text[cursor] != ',') return false;
    cursor++;
    return true;
  }

  private static bool SkipToken(string text, ref int cursor, char token)
  {
    SkipWhitespace(text, ref cursor);
    if (cursor >= text.Length || text[cursor] != token) return false;
    cursor++;
    return true;
  }

  private static void SkipWhitespace(string text, ref int cursor)
  {
    while (cursor < text.Length && char.IsWhiteSpace(text[cursor])) cursor++;
  }

  private static int LineOf(XElement element)
  {
    IXmlLineInfo info = element;
    if (!info.HasLineInfo() || info.LineNumber < 1)
    {
      throw new InvalidOperationException($"Project element {element.Name.LocalName} has no line number.");
    }

    return info.LineNumber;
  }
}
