#region Purpose
// One dependency the package model refuses, with the file and line that declare it.
#endregion

namespace TimeWarp.Muundo.Conformance;

/// <summary>
/// An observed edge <see cref="SolutionConformance.Check"/> refused.
/// </summary>
public sealed class ConformanceViolation
{
  internal ConformanceViolation(string fromPackage, string toPackage, string ruleId, ObservedEdge observedEdge)
  {
    ArgumentException.ThrowIfNullOrEmpty(fromPackage);
    ArgumentException.ThrowIfNullOrEmpty(toPackage);
    ArgumentException.ThrowIfNullOrEmpty(ruleId);
    FromPackage = fromPackage;
    ToPackage = toPackage;
    RuleId = ruleId;
    ObservedEdge = observedEdge;
  }

  /// <summary>The package that declares the source bound name.</summary>
  public string FromPackage { get; }

  /// <summary>The package that declares the target bound name.</summary>
  public string ToPackage { get; }

  /// <summary>The rule that refuses the edge, such as <c>PK010</c>.</summary>
  public string RuleId { get; }

  public ObservedEdge ObservedEdge { get; }

  public ObservedNamePair ObservedPair => new(ObservedEdge.From, ObservedEdge.To);

  /// <summary>The file and line that declare the edge.</summary>
  public GraphEvidence Evidence => ObservedEdge.Evidence;

  /// <summary>
  /// The finding as <c>{from} -&gt; {to} refused by {rule} at {file}:{line}</c>.
  /// </summary>
  public string Message => $"{FromPackage} -> {ToPackage} refused by {RuleId} at {Evidence.File}:{Evidence.Line}";
}
