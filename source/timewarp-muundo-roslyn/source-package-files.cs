#region Purpose
// Recognises a source file that a NuGet packages folder contributed.
#endregion
#region Design
// A source-only package compiles files that live under the NuGet packages folder into each consumer.
// The package id is the directory name under that folder. NuGet lowercases it. packageFolders in
// obj/project.assets.json is the folder the restore used. The default global folder is recognised
// without that file: a .nuget/packages/&lt;id&gt;/&lt;version&gt;/ path. The version segment starts with a digit.
#endregion

namespace TimeWarp.Muundo.Roslyn;

internal static class SourcePackageFiles
{
  internal static IReadOnlyList<string> FoldersFor(string? projectDirectory)
  {
    if (string.IsNullOrEmpty(projectDirectory)) return [];
    string assets = Path.Combine(projectDirectory, "obj", "project.assets.json");
    if (!File.Exists(assets)) return [];

    try
    {
      using FileStream stream = File.OpenRead(assets);
      using JsonDocument document = JsonDocument.Parse(stream);
      if (!document.RootElement.TryGetProperty("packageFolders", out JsonElement folders)) return [];

      List<string> paths = [];
      foreach (JsonProperty property in folders.EnumerateObject())
      {
        string folder = property.Name.Replace('\\', '/').TrimEnd('/');
        if (folder.Length > 0) paths.Add(folder);
      }

      return paths;
    }
    catch (JsonException)
    {
      return [];
    }
    catch (IOException)
    {
      return [];
    }
  }

  internal static bool TryGetId(string? filePath, IReadOnlyList<string> packageFolders, out string packageId)
  {
    packageId = "";
    if (string.IsNullOrEmpty(filePath)) return false;
    string normalized = filePath.Replace('\\', '/');

    foreach (string folder in packageFolders)
    {
      string prefix = folder + "/";
      if (!normalized.StartsWith(prefix, StringComparison.OrdinalIgnoreCase)) continue;
      if (TrySplitPackage(normalized[prefix.Length..], out packageId)) return true;
    }

    string[] parts = normalized.Split('/');
    for (int index = 1; index < parts.Length - 2; index++)
    {
      if (!parts[index].Equals("packages", StringComparison.OrdinalIgnoreCase)) continue;
      if (!parts[index - 1].Equals(".nuget", StringComparison.OrdinalIgnoreCase)) continue;
      if (!IsVersion(parts[index + 2]) || parts[index + 1].Length == 0) continue;
      packageId = parts[index + 1];
      return true;
    }

    return false;
  }

  internal static string? IdOf(ISymbol symbol, IReadOnlyList<string> packageFolders)
  {
    foreach (Location location in symbol.Locations)
    {
      if (TryGetId(location.SourceTree?.FilePath, packageFolders, out string packageId))
      {
        return packageId;
      }
    }

    return null;
  }

  internal static bool IsPackageOnly(ISymbol symbol, IReadOnlyList<string> packageFolders)
  {
    bool sawSource = false;
    foreach (Location location in symbol.Locations)
    {
      if (location.SourceTree is null) continue;
      sawSource = true;
      if (!TryGetId(location.SourceTree.FilePath, packageFolders, out _)) return false;
    }

    return sawSource;
  }

  internal static bool IsGeneratorOutput(string? filePath)
  {
    if (string.IsNullOrEmpty(filePath)) return false;
    string normalized = filePath.Replace('\\', '/');
    return normalized.Contains("/obj/", StringComparison.OrdinalIgnoreCase)
      && normalized.Contains("/generated/", StringComparison.OrdinalIgnoreCase);
  }

  private static bool TrySplitPackage(string relative, out string packageId)
  {
    packageId = "";
    string[] segments = relative.Split('/');
    if (segments.Length < 2 || segments[0].Length == 0 || !IsVersion(segments[1])) return false;
    packageId = segments[0];
    return true;
  }

  private static bool IsVersion(string segment)
  {
    return segment.Length > 0 && char.IsAsciiDigit(segment[0]);
  }
}
