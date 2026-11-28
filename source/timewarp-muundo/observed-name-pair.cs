#region Purpose
// One (from, to) name pair projected from an observed edge.
#endregion
#region Design
// PackageConformance.Check in timewarp-ramani takes a list of (from, to) bound names. This pair is
// that shape without a reference to Ramani. The edge kind stays on ObservedEdge.
#endregion

namespace TimeWarp.Muundo;

/// <summary>
/// The (from, to) names of one <see cref="ObservedEdge"/>.
/// </summary>
public readonly record struct ObservedNamePair
{
  /// <summary>
  /// Creates a name pair.
  /// </summary>
  /// <param name="from">The project that declares the reference.</param>
  /// <param name="to">The referenced project or package.</param>
  /// <exception cref="ArgumentException">Thrown when <paramref name="from"/> or <paramref name="to"/> is null or empty.</exception>
  public ObservedNamePair(string from, string to)
  {
    ArgumentException.ThrowIfNullOrEmpty(from);
    ArgumentException.ThrowIfNullOrEmpty(to);
    From = from;
    To = to;
  }

  /// <summary>The project that declares the reference.</summary>
  public string From { get; }

  /// <summary>The referenced project or package.</summary>
  public string To { get; }
}
