#region Purpose
// One dependency the package model refuses, with the file and line that declare it.
#endregion

namespace TimeWarp.Muundo.Conformance;

/// <summary>
/// An observed edge <see cref="SolutionConformance.Check"/> refused.
/// </summary>
public sealed class ConformanceViolation
{
  /// <summary>
  /// Creates a violation.
  /// </summary>
  /// <param name="fromPackage">The package that declares the source bound name.</param>
  /// <param name="toPackage">The package that declares the target bound name.</param>
  /// <param name="ruleId">The rule that refuses the edge, such as <c>PK010</c>.</param>
  /// <param name="evidence">The file and line Muundo recorded for the edge.</param>
  /// <exception cref="ArgumentException">Thrown when a name or <paramref name="ruleId"/> is null or empty.</exception>
  public ConformanceViolation(string fromPackage, string toPackage, string ruleId, GraphEvidence evidence)
  {
    ArgumentException.ThrowIfNullOrEmpty(fromPackage);
    ArgumentException.ThrowIfNullOrEmpty(toPackage);
    ArgumentException.ThrowIfNullOrEmpty(ruleId);
    FromPackage = fromPackage;
    ToPackage = toPackage;
    RuleId = ruleId;
    Evidence = evidence;
  }

  /// <summary>The package that declares the source bound name.</summary>
  public string FromPackage { get; }

  /// <summary>The package that declares the target bound name.</summary>
  public string ToPackage { get; }

  /// <summary>The rule that refuses the edge, such as <c>PK010</c>.</summary>
  public string RuleId { get; }

  /// <summary>The file and line that declare the edge.</summary>
  public GraphEvidence Evidence { get; }

  /// <summary>
  /// The finding as <c>{from} -&gt; {to} refused by {rule} at {file}:{line}</c>.
  /// </summary>
  public string Message => $"{FromPackage} -> {ToPackage} refused by {RuleId} at {Evidence.File}:{Evidence.Line}";
}
