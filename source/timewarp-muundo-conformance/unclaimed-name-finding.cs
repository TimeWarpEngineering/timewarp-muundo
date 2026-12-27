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
  /// <param name="kind">What the name identifies.</param>
  /// <param name="isError">Whether this finding fails the check.</param>
  /// <param name="evidence">The first file and line that mention <paramref name="name"/>, or <see langword="null"/>.</param>
  /// <exception cref="ArgumentException">Thrown when <paramref name="name"/> is null or empty.</exception>
  internal UnclaimedNameFinding(string name, ObservedNodeKind kind, bool isError, GraphEvidence? evidence)
  {
    ArgumentException.ThrowIfNullOrEmpty(name);
    Name = name;
    Kind = kind;
    IsError = isError;
    Evidence = evidence;
  }

  /// <summary>The assembly name, namespace, or package id.</summary>
  public string Name { get; }

  /// <summary>Whether the name identifies a project, namespace, or package.</summary>
  public ObservedNodeKind Kind { get; }

  /// <summary>Whether this finding fails the check. Warnings leave this <see langword="false"/>.</summary>
  public bool IsError { get; }

  /// <summary>The first file and line that mention <see cref="Name"/>, or <see langword="null"/> when the name has no edge.</summary>
  public GraphEvidence? Evidence { get; }

  /// <summary>The finding as <c>Unclaimed {Kind} '{name}'</c>, with <c>at {file}:{line}</c> when evidence exists.</summary>
  public string Message => Evidence is GraphEvidence evidence
    ? $"Unclaimed {Kind} '{Name}' at {evidence.File}:{evidence.Line}"
    : $"Unclaimed {Kind} '{Name}'";
}
