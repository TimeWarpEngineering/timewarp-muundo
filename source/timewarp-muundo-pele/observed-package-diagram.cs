#region Purpose
// The public entry point: an observed graph in, a Pele package diagram out.
#endregion
#region Design
// PackageDiagramWriter maps nodes, parents, and edge kinds. Render calls PeleRenderer.RenderPackage.
// The font is pinned to Arial, the family Pele's measurer describes, unless the caller set one.
// PinFont copies every RenderOptions property, including the type-stem names TextMeasurer,
// IconResolver, MathResolver, and PeleConfig. A new property has to be copied there, or a
// caller who set it and left the font unset would lose it.
#endregion

namespace TimeWarp.Muundo.Pele;

/// <summary>
/// Draws an <see cref="ObservedGraph"/> as a package diagram with Pele.
/// </summary>
/// <remarks>
/// A project reference is a dependency, a package reference is an import, a namespace use is an access,
/// and a source-only package is a merge. An edge is observed unless a violation pair names it.
/// </remarks>
public static class ObservedPackageDiagram
{
  /// <summary>
  /// The font family the diagram is drawn in. The widths match Pele's default text measurer.
  /// </summary>
  public const string FontFamily = "Arial, Liberation Sans, sans-serif";

  /// <summary>
  /// Maps <paramref name="graph"/> to a new Pele <see cref="PackageDiagram"/>.
  /// </summary>
  /// <param name="graph">The observed graph.</param>
  /// <param name="options">Nesting, package nodes, title, and direction.</param>
  /// <returns>The diagram model, ready for <see cref="PeleRenderer.RenderPackage"/>.</returns>
  /// <exception cref="ArgumentNullException">Thrown when <paramref name="graph"/> is null.</exception>
  /// <exception cref="ArgumentOutOfRangeException">Thrown when <see cref="PackageDiagramOptions.NamespaceDepth"/> is below 1.</exception>
  public static PackageDiagram ToDiagram(ObservedGraph graph, PackageDiagramOptions? options = null)
  {
    ArgumentNullException.ThrowIfNull(graph);
    return new PackageDiagramWriter(graph, violations: null, Checked(options)).Write();
  }

  /// <summary>
  /// Maps <paramref name="graph"/> to a new Pele <see cref="PackageDiagram"/>
  /// and marks edges named by <paramref name="violations"/>.
  /// </summary>
  /// <param name="graph">The observed graph.</param>
  /// <param name="violations">The (from, to) pairs drawn as violations. A pair that names no edge adds nothing.</param>
  /// <param name="options">Nesting, package nodes, title, and direction.</param>
  /// <returns>The diagram model, ready for <see cref="PeleRenderer.RenderPackage"/>.</returns>
  /// <exception cref="ArgumentNullException">Thrown when <paramref name="graph"/> or <paramref name="violations"/> is null.</exception>
  /// <exception cref="ArgumentException">Thrown when a pair has an empty name.</exception>
  /// <exception cref="ArgumentOutOfRangeException">Thrown when <see cref="PackageDiagramOptions.NamespaceDepth"/> is below 1.</exception>
  public static PackageDiagram ToDiagram
  (
    ObservedGraph graph,
    IEnumerable<ObservedNamePair> violations,
    PackageDiagramOptions? options = null
  )
  {
    ArgumentNullException.ThrowIfNull(graph);
    ArgumentNullException.ThrowIfNull(violations);
    return new PackageDiagramWriter(graph, violations, Checked(options)).Write();
  }

  /// <summary>
  /// Draws <paramref name="graph"/> as SVG.
  /// </summary>
  /// <param name="graph">The observed graph.</param>
  /// <param name="options">Nesting, package nodes, title, and direction.</param>
  /// <param name="renderOptions">Pele's render options. The font family defaults to <see cref="FontFamily"/>.</param>
  /// <returns>The SVG, its size and its links.</returns>
  /// <exception cref="PeleException">The SVG is longer than the output limit.</exception>
  public static RenderResult Render
  (
    ObservedGraph graph,
    PackageDiagramOptions? options = null,
    RenderOptions? renderOptions = null
  )
  {
    return PeleRenderer.RenderPackage(ToDiagram(graph, options), PinFont(renderOptions));
  }

  /// <summary>
  /// Draws <paramref name="graph"/> as SVG and marks edges named by <paramref name="violations"/>.
  /// </summary>
  /// <param name="graph">The observed graph.</param>
  /// <param name="violations">The (from, to) pairs drawn as violations.</param>
  /// <param name="options">Nesting, package nodes, title, and direction.</param>
  /// <param name="renderOptions">Pele's render options. The font family defaults to <see cref="FontFamily"/>.</param>
  /// <returns>The SVG, its size and its links.</returns>
  /// <exception cref="PeleException">The SVG is longer than the output limit.</exception>
  public static RenderResult Render
  (
    ObservedGraph graph,
    IEnumerable<ObservedNamePair> violations,
    PackageDiagramOptions? options = null,
    RenderOptions? renderOptions = null
  )
  {
    return PeleRenderer.RenderPackage(ToDiagram(graph, violations, options), PinFont(renderOptions));
  }

  private static PackageDiagramOptions Checked(PackageDiagramOptions? options)
  {
    options ??= new PackageDiagramOptions();
    if (options.NamespaceDepth is < 1)
    {
      throw new ArgumentOutOfRangeException
      (
        nameof(options),
        options.NamespaceDepth,
        "Namespace depth is at least 1."
      );
    }

    return options;
  }

  private static RenderOptions PinFont(RenderOptions? options)
  {
    if (options is null)
    {
      return new RenderOptions { FontFamily = FontFamily };
    }

    if (options.FontFamily is not null)
    {
      return options;
    }

    return new RenderOptions
    {
      TextMeasurer = options.TextMeasurer,
      FontSize = options.FontSize,
      MaxWidth = options.MaxWidth,
      AutoDirection = options.AutoDirection,
      DirectionBreakpoint = options.DirectionBreakpoint,
      Padding = options.Padding,
      OutputLimit = options.OutputLimit,
      IconResolver = options.IconResolver,
      MathResolver = options.MathResolver,
      PeleConfig = options.PeleConfig,
      FontFamily = FontFamily,
      FontFamilyMono = options.FontFamilyMono,
      Monospace = options.Monospace,
      IdPrefix = options.IdPrefix,
      Responsive = options.Responsive,
      LinkSchemes = options.LinkSchemes,
      ImageSchemes = options.ImageSchemes,
      Links = options.Links,
      Images = options.Images,
      LinkRel = options.LinkRel,
    };
  }
}
