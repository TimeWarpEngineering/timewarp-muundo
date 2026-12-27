#region Purpose
// A project file on disk under the solution's directory that the solution does not list.
#endregion

namespace TimeWarp.Muundo.Conformance;

/// <summary>
/// A project file under the solution's directory that the solution does not name, so the check did not read it.
/// </summary>
public sealed class UnlistedProjectFinding
{
  /// <summary>
  /// Creates a finding.
  /// </summary>
  /// <param name="path">The project path relative to the solution's directory.</param>
  /// <param name="solutionFile">The solution file name.</param>
  /// <param name="isError">Whether this finding fails the check.</param>
  /// <exception cref="ArgumentException">Thrown when <paramref name="path"/> or <paramref name="solutionFile"/> is null or empty.</exception>
  internal UnlistedProjectFinding(string path, string solutionFile, bool isError)
  {
    ArgumentException.ThrowIfNullOrEmpty(path);
    ArgumentException.ThrowIfNullOrEmpty(solutionFile);
    Path = path.Replace('\\', '/');
    SolutionFile = solutionFile.Replace('\\', '/');
    IsError = isError;
  }

  /// <summary>The project path relative to the solution's directory, with <c>/</c> separators.</summary>
  public string Path { get; }

  /// <summary>The solution file that does not list <see cref="Path"/>.</summary>
  public string SolutionFile { get; }

  /// <summary>Whether this finding fails the check. Warnings leave this <see langword="false"/>.</summary>
  public bool IsError { get; }

  /// <summary>The finding as <c>Unlisted project '{path}' is not in {solution}</c>.</summary>
  public string Message => $"Unlisted project '{Path}' is not in {SolutionFile}";
}
