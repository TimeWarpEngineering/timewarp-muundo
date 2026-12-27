#region Purpose
// An observed assembly, namespace, or package id that no package claims.
#endregion

namespace TimeWarp.Muundo.Conformance;

/// <summary>
/// An observed name no package in the model claims.
/// </summary>
public sealed class UnclaimedNameFinding
{
  /// <summary>
  /// Creates a finding.
  /// </summary>
  /// <param name="name">The assembly name, namespace, or package id.</param>
  /// <param name="isError">Whether this finding fails the check.</param>
  /// <param name="evidence">The first file and line that mention <paramref name="name"/>, or <see langword="null"/>.</param>
  /// <exception cref="ArgumentException">Thrown when <paramref name="name"/> is null or empty.</exception>
  internal UnclaimedNameFinding(string name, bool isError, GraphEvidence? evidence)
  {
    ArgumentException.ThrowIfNullOrEmpty(name);
    Name = name;
    IsError = isError;
    Evidence = evidence;
  }

  /// <summary>The assembly name, namespace, or package id.</summary>
  public string Name { get; }

  /// <summary>Whether this finding fails the check. Warnings leave this <see langword="false"/>.</summary>
  public bool IsError { get; }

  /// <summary>The first file and line that mention <see cref="Name"/>, or <see langword="null"/> when the name has no edge.</summary>
  public GraphEvidence? Evidence { get; }

  /// <summary>The finding as <c>Unclaimed name '{name}'</c>, with <c>at {file}:{line}</c> when evidence exists.</summary>
  public string Message => Evidence is GraphEvidence evidence
    ? $"Unclaimed name '{Name}' at {evidence.File}:{evidence.Line}"
    : $"Unclaimed name '{Name}'";
}
