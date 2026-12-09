#region Purpose
// What kind of input a project set was read from.
#endregion

namespace TimeWarp.Muundo;

/// <summary>
/// The input <see cref="SolutionReader.ListProjects"/> resolved.
/// </summary>
public enum ProjectSetKind
{
  /// <summary>A <c>.slnx</c> or <c>.sln</c> file, given directly or found in the directory given.</summary>
  Solution,

  /// <summary>A project file and every project it reaches through <c>ProjectReference</c>.</summary>
  Project,

  /// <summary>A directory with no solution: every <c>*.csproj</c> under it.</summary>
  Directory
}
