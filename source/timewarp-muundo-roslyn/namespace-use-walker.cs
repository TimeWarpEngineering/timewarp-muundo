#region Purpose
// Records namespace declarations and type uses in one syntax tree.
#endregion
#region Design
// Uses come from syntax that names a type: base lists, signatures, attributes, generic arguments,
// and type names in method bodies. A using directive is not visited, so a using with no use is
// not an edge. An identifier that names a value is not an edge either, even though its expression
// type lives in another namespace. The from-namespace is the enclosing namespace declaration. The
// from-symbol is the enclosing type or member, skipping lambdas and local functions.
#endregion

namespace TimeWarp.Muundo.Roslyn;

internal sealed class NamespaceUseWalker : CSharpSyntaxWalker
{
  private readonly SemanticModel SemanticModel;
  private readonly string Project;
  private readonly string SolutionDirectory;
  private readonly IReadOnlyList<string> PackageFolders;
  private readonly string? TreePackageId;
  private readonly bool ExcludeSourcePackageTypes;
  private readonly NamespaceGraphBuilder Builder;

  internal NamespaceUseWalker
  (
    SemanticModel semanticModel,
    string project,
    string solutionDirectory,
    IReadOnlyList<string> packageFolders,
    string? treePackageId,
    bool excludeSourcePackageTypes,
    NamespaceGraphBuilder builder
  )
  {
    SemanticModel = semanticModel;
    Project = project;
    SolutionDirectory = solutionDirectory;
    PackageFolders = packageFolders;
    TreePackageId = treePackageId;
    ExcludeSourcePackageTypes = excludeSourcePackageTypes;
    Builder = builder;
  }

  public override void Visit(SyntaxNode? node)
  {
    if (node is null || node is UsingDirectiveSyntax) return;

    if (node is BaseNamespaceDeclarationSyntax namespaceDeclaration)
    {
      DeclareName(namespaceDeclaration.Name);
    }

    if (node is BaseTypeDeclarationSyntax or DelegateDeclarationSyntax)
    {
      DeclareSymbol(SemanticModel.GetDeclaredSymbol(node));
    }

    if (node is TypeSyntax typeSyntax
      && typeSyntax.Parent is not TypeSyntax
      && typeSyntax.Parent is not BaseNamespaceDeclarationSyntax)
    {
      VisitOuterType(typeSyntax);
      return;
    }

    base.Visit(node);
  }

  private void VisitOuterType(TypeSyntax typeSyntax)
  {
    switch (typeSyntax)
    {
      case ArrayTypeSyntax array:
        VisitOuterType(array.ElementType);
        return;
      case NullableTypeSyntax nullable:
        VisitOuterType(nullable.ElementType);
        return;
      case PointerTypeSyntax pointer:
        VisitOuterType(pointer.ElementType);
        return;
      case TupleTypeSyntax tuple:
        foreach (TupleElementSyntax element in tuple.Elements)
        {
          VisitOuterType(element.Type);
        }

        return;
      case QualifiedNameSyntax qualified:
        RecordUse(qualified);
        if (qualified.Right is GenericNameSyntax generic) VisitArguments(generic);
        return;
      case AliasQualifiedNameSyntax alias:
        RecordUse(alias);
        if (alias.Name is GenericNameSyntax aliasGeneric) VisitArguments(aliasGeneric);
        return;
      case GenericNameSyntax genericName:
        RecordUse(genericName);
        VisitArguments(genericName);
        return;
      case RefTypeSyntax reference:
        VisitOuterType(reference.Type);
        return;
      default:
        RecordUse(typeSyntax);
        return;
    }
  }

  private void VisitArguments(GenericNameSyntax genericName)
  {
    foreach (TypeSyntax argument in genericName.TypeArgumentList.Arguments)
    {
      VisitOuterType(argument);
    }
  }

  private void DeclareName(NameSyntax name)
  {
    if (SemanticModel.GetSymbolInfo(name).Symbol is INamespaceSymbol namespaceSymbol)
    {
      DeclareNamespace(namespaceSymbol, packageId: TreePackageId);
      return;
    }

    string text = name.ToString().Replace("global::", "", StringComparison.Ordinal).Trim();
    if (text.Length == 0) return;
    Builder.Declare(text, Project, TreePackageId);
  }

  private void DeclareSymbol(ISymbol? symbol)
  {
    if (symbol is null) return;
    if (ExcludeSourcePackageTypes && SourcePackageFiles.IsPackageOnly(symbol, PackageFolders)) return;
    INamespaceSymbol? namespaceSymbol = symbol.ContainingNamespace;
    if (namespaceSymbol is null) return;
    string? packageId = SourcePackageFiles.IdOf(symbol, PackageFolders) ?? TreePackageId;
    DeclareNamespace(namespaceSymbol, packageId);
  }

  private void DeclareNamespace(INamespaceSymbol namespaceSymbol, string? packageId)
  {
    if (namespaceSymbol.IsGlobalNamespace)
    {
      Builder.Declare("<global>", Project, packageId);
      return;
    }

    Builder.Declare(namespaceSymbol.ToDisplayString(), Project, packageId);
  }

  private void RecordUse(TypeSyntax typeSyntax)
  {
    if (!NamesAType(typeSyntax)) return;
    ITypeSymbol? type = Resolve(typeSyntax);
    if (type is null) return;
    while (type is IArrayTypeSymbol array) type = array.ElementType;
    while (type is IPointerTypeSymbol pointer) type = pointer.PointedAtType;
    if (type.TypeKind is TypeKind.Error or TypeKind.TypeParameter or TypeKind.Dynamic) return;
    if (ExcludeSourcePackageTypes && SourcePackageFiles.IsPackageOnly(type, PackageFolders)) return;

    INamespaceSymbol namespaceSymbol = type.ContainingNamespace;
    if (namespaceSymbol is null || namespaceSymbol.IsGlobalNamespace) return;

    string to = namespaceSymbol.ToDisplayString();
    string from = EnclosingNamespace(typeSyntax);
    if (string.Equals(from, to, StringComparison.Ordinal)) return;

    string? packageId = SourcePackageFiles.IdOf(type, PackageFolders) ?? TreePackageId;
    FileLinePositionSpan span = typeSyntax.GetLocation().GetLineSpan();
    int line = span.StartLinePosition.Line + 1;
    Builder.AddUse
    (
      from,
      to,
      Relative(typeSyntax.SyntaxTree.FilePath),
      line < 1 ? 1 : line,
      typeSyntax.SpanStart,
      FromSymbol(typeSyntax),
      SymbolNames.Of(type),
      packageId
    );
  }

  private bool NamesAType(TypeSyntax typeSyntax)
  {
    ISymbol? symbol = SemanticModel.GetSymbolInfo(typeSyntax).Symbol;
    return symbol is ITypeSymbol or IAliasSymbol
      || symbol is IMethodSymbol { MethodKind: MethodKind.Constructor };
  }

  private static ITypeSymbol? Resolve(SemanticModel semanticModel, TypeSyntax typeSyntax)
  {
    ITypeSymbol? type = semanticModel.GetTypeInfo(typeSyntax).Type;
    if (type is { TypeKind: not TypeKind.Error }) return type;

    ISymbol? symbol = semanticModel.GetSymbolInfo(typeSyntax).Symbol;
    if (symbol is ITypeSymbol typeSymbol && typeSymbol.TypeKind != TypeKind.Error) return typeSymbol;
    if (symbol is IMethodSymbol method && method.ContainingType.TypeKind != TypeKind.Error)
    {
      return method.ContainingType;
    }

    return null;
  }

  private ITypeSymbol? Resolve(TypeSyntax typeSyntax)
  {
    return Resolve(SemanticModel, typeSyntax);
  }

  private string EnclosingNamespace(SyntaxNode node)
  {
    for (SyntaxNode? current = node; current is not null; current = current.Parent)
    {
      if (current is not BaseNamespaceDeclarationSyntax namespaceDeclaration) continue;
      if (SemanticModel.GetSymbolInfo(namespaceDeclaration.Name).Symbol is INamespaceSymbol namespaceSymbol
        && !namespaceSymbol.IsGlobalNamespace)
      {
        return namespaceSymbol.ToDisplayString();
      }
    }

    return "<global>";
  }

  private string FromSymbol(SyntaxNode node)
  {
    for (SyntaxNode? current = node; current is not null; current = current.Parent)
    {
      if (current is AnonymousFunctionExpressionSyntax or LocalFunctionStatementSyntax) continue;
      ISymbol? declared = SemanticModel.GetDeclaredSymbol(current);
      if (declared is IMethodSymbol or IPropertySymbol or IFieldSymbol or IEventSymbol or INamedTypeSymbol)
      {
        return SymbolNames.Of(declared);
      }
    }

    return "";
  }

  private string Relative(string? filePath)
  {
    if (string.IsNullOrEmpty(filePath)) return "generated";
    string relative = Path.GetRelativePath(SolutionDirectory, filePath);
    return relative.Length == 0 ? "generated" : relative.Replace('\\', '/');
  }
}
