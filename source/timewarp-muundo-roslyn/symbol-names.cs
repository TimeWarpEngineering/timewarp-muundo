#region Purpose
// Stable display strings for the two symbols stored on a namespace edge.
#endregion
#region Design
// Fully qualified names, without global::, so the same use reads the same on every run.
// Methods keep their containing type and drop parameter lists.
#endregion

namespace TimeWarp.Muundo.Roslyn;

internal static class SymbolNames
{
  internal static readonly SymbolDisplayFormat Format = new
  (
    globalNamespaceStyle: SymbolDisplayGlobalNamespaceStyle.Omitted,
    typeQualificationStyle: SymbolDisplayTypeQualificationStyle.NameAndContainingTypesAndNamespaces,
    genericsOptions: SymbolDisplayGenericsOptions.IncludeTypeParameters,
    memberOptions: SymbolDisplayMemberOptions.IncludeContainingType,
    parameterOptions: SymbolDisplayParameterOptions.None,
    miscellaneousOptions: SymbolDisplayMiscellaneousOptions.None
  );

  internal static string Of(ISymbol symbol)
  {
    return symbol.ToDisplayString(Format);
  }
}
