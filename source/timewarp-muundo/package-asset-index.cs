#region Purpose
// Tells a source-only package from an ordinary one by obj/project.assets.json.
#endregion
#region Design
// A csproj cannot say which kind a package is. The assets file can. Source-only means compile-time
// source under content/ or contentFiles/ (.cs, .vb, .fs, .fsx, .csx, or buildAction Compile) and no
// lib/**/*.dll in libraries[].files or in a target compile or runtime group. TimeWarp.Nuru.DevCli is
// that shape: content/any/**/*.cs and no lib assembly. Analyzer dlls under analyzers/ are not lib
// assemblies. A missing, unreadable, or incomplete assets file leaves the kind unknown.
#endregion

namespace TimeWarp.Muundo;

internal sealed class PackageAssetIndex
{
  private readonly string? FileReason;
  private readonly Dictionary<string, bool> SourceOnlyById;

  private PackageAssetIndex(string? fileReason, Dictionary<string, bool> sourceOnlyById)
  {
    FileReason = fileReason;
    SourceOnlyById = sourceOnlyById;
  }

  internal static PackageAssetIndex Load(string projectDirectory)
  {
    string path = Path.Combine(projectDirectory, "obj", "project.assets.json");
    if (!File.Exists(path))
    {
      return new PackageAssetIndex(UnknownPackageKind.AssetsFileAbsent, new Dictionary<string, bool>(StringComparer.OrdinalIgnoreCase));
    }

    try
    {
      using FileStream stream = File.OpenRead(path);
      using JsonDocument document = JsonDocument.Parse(stream);
      return new PackageAssetIndex(fileReason: null, ReadPackages(document.RootElement));
    }
    catch (JsonException)
    {
      return Absent(UnknownPackageKind.AssetsFileUnreadable);
    }
    catch (IOException)
    {
      return Absent(UnknownPackageKind.AssetsFileUnreadable);
    }
  }

  internal bool TryClassify(string packageId, out bool sourceOnly, out string? unknownReason)
  {
    if (FileReason is not null)
    {
      sourceOnly = false;
      unknownReason = FileReason;
      return false;
    }

    if (!SourceOnlyById.TryGetValue(packageId, out sourceOnly))
    {
      unknownReason = UnknownPackageKind.PackageAbsent;
      return false;
    }

    unknownReason = null;
    return true;
  }

  private static PackageAssetIndex Absent(string reason)
  {
    return new PackageAssetIndex(reason, new Dictionary<string, bool>(StringComparer.OrdinalIgnoreCase));
  }

  private static Dictionary<string, bool> ReadPackages(JsonElement root)
  {
    Dictionary<string, (bool Content, bool Lib)> found = new(StringComparer.OrdinalIgnoreCase);
    ReadLibraries(root, found);
    ReadTargets(root, found);
    Dictionary<string, bool> sourceOnly = new(StringComparer.OrdinalIgnoreCase);
    foreach (KeyValuePair<string, (bool Content, bool Lib)> package in found)
    {
      sourceOnly[package.Key] = package.Value.Content && !package.Value.Lib;
    }

    return sourceOnly;
  }

  private static void ReadLibraries(JsonElement root, Dictionary<string, (bool Content, bool Lib)> found)
  {
    if (root.ValueKind != JsonValueKind.Object
      || !root.TryGetProperty("libraries", out JsonElement libraries)
      || libraries.ValueKind != JsonValueKind.Object)
    {
      return;
    }

    foreach (JsonProperty library in libraries.EnumerateObject())
    {
      if (!TryPackageId(library.Name, out string packageId)) continue;
      (bool Content, bool Lib) current = found.GetValueOrDefault(packageId);
      InspectFiles(library.Value, ref current);
      found[packageId] = current;
    }
  }

  private static void ReadTargets(JsonElement root, Dictionary<string, (bool Content, bool Lib)> found)
  {
    if (root.ValueKind != JsonValueKind.Object
      || !root.TryGetProperty("targets", out JsonElement targets)
      || targets.ValueKind != JsonValueKind.Object)
    {
      return;
    }

    foreach (JsonProperty framework in targets.EnumerateObject())
    {
      if (framework.Value.ValueKind != JsonValueKind.Object) continue;
      foreach (JsonProperty package in framework.Value.EnumerateObject())
      {
        if (!TryPackageId(package.Name, out string packageId)) continue;
        (bool Content, bool Lib) current = found.GetValueOrDefault(packageId);
        InspectTarget(package.Value, ref current);
        found[packageId] = current;
      }
    }
  }

  private static void InspectFiles(JsonElement library, ref (bool Content, bool Lib) current)
  {
    if (!library.TryGetProperty("files", out JsonElement files) || files.ValueKind != JsonValueKind.Array) return;
    foreach (JsonElement file in files.EnumerateArray())
    {
      if (file.ValueKind != JsonValueKind.String) continue;
      string? path = file.GetString();
      if (path is null) continue;
      Note(path, ref current);
    }
  }

  private static void InspectTarget(JsonElement target, ref (bool Content, bool Lib) current)
  {
    if (target.ValueKind != JsonValueKind.Object) return;
    if (target.TryGetProperty("contentFiles", out JsonElement contentFiles) && contentFiles.ValueKind == JsonValueKind.Object)
    {
      foreach (JsonProperty entry in contentFiles.EnumerateObject())
      {
        if (IsCompileTimeSource(entry.Name) || BuildActionIsCompile(entry.Value)) current.Content = true;
      }
    }

    NoteGroup(target, "compile", ref current);
    NoteGroup(target, "runtime", ref current);
  }

  private static void NoteGroup(JsonElement target, string name, ref (bool Content, bool Lib) current)
  {
    if (!target.TryGetProperty(name, out JsonElement group) || group.ValueKind != JsonValueKind.Object) return;
    foreach (JsonProperty entry in group.EnumerateObject())
    {
      if (IsLibAssembly(entry.Name)) current.Lib = true;
    }
  }

  private static void Note(string path, ref (bool Content, bool Lib) current)
  {
    if (IsCompileTimeSource(path)) current.Content = true;
    if (IsLibAssembly(path)) current.Lib = true;
  }

  private static bool BuildActionIsCompile(JsonElement entry)
  {
    return entry.ValueKind == JsonValueKind.Object
      && entry.TryGetProperty("buildAction", out JsonElement action)
      && action.ValueKind == JsonValueKind.String
      && string.Equals(action.GetString(), "Compile", StringComparison.OrdinalIgnoreCase);
  }

  private static bool IsCompileTimeSource(string path)
  {
    string normalized = path.Replace('\\', '/');
    if (!HasSourceExtension(normalized)) return false;
    return normalized.StartsWith("content/", StringComparison.OrdinalIgnoreCase)
      || normalized.Contains("/content/", StringComparison.OrdinalIgnoreCase)
      || normalized.StartsWith("contentFiles/", StringComparison.OrdinalIgnoreCase)
      || normalized.Contains("/contentFiles/", StringComparison.OrdinalIgnoreCase);
  }

  private static bool HasSourceExtension(string path)
  {
    return path.EndsWith(".cs", StringComparison.OrdinalIgnoreCase)
      || path.EndsWith(".csx", StringComparison.OrdinalIgnoreCase)
      || path.EndsWith(".vb", StringComparison.OrdinalIgnoreCase)
      || path.EndsWith(".fs", StringComparison.OrdinalIgnoreCase)
      || path.EndsWith(".fsx", StringComparison.OrdinalIgnoreCase);
  }

  private static bool IsLibAssembly(string path)
  {
    string normalized = path.Replace('\\', '/');
    if (!normalized.EndsWith(".dll", StringComparison.OrdinalIgnoreCase)) return false;
    return normalized.StartsWith("lib/", StringComparison.OrdinalIgnoreCase)
      || normalized.Contains("/lib/", StringComparison.OrdinalIgnoreCase);
  }

  private static bool TryPackageId(string key, out string packageId)
  {
    int slash = key.IndexOf('/');
    if (slash <= 0)
    {
      packageId = string.Empty;
      return false;
    }

    packageId = key[..slash];
    return true;
  }
}
