#region Purpose
// Records namespace declarations and type uses in one syntax tree.
#endregion
#region Design
// Uses come from syntax that names a type: base lists, signatures, attributes, generic arguments,
// and type names in method bodies. A using directive is not visited. `var` names no type, so an
// inferred local, foreach, out var, or deconstruction is not an edge. A qualified name is walked
// on the left as well as the right, so a generic argument there counts. Array rank sizes and
// function-pointer parameter types are walked too. A member access that binds to a type is a use.
// Extension calls and unqualified members imported with using static add no edge to their
// declaring type because neither names that type.
// The from-namespace is the enclosing namespace declaration. The from-symbol is the enclosing
// member; a field or event field uses its first declarator, because the declaration itself has
// no symbol. Lambdas and local functions are skipped on the way out.
#endregion

namespace TimeWarp.Muundo.Roslyn;

internal sealed class NamespaceUseWalker : CSharpSyntaxWalker
{
  private readonly SemanticModel SemanticModel;
  private readonly string Project;
  private readonly string SolutionDirectory;
  private readonly IReadOnlyList<string> PackageFolders;
  private readonly string? TreePackageId;
  private readonly bool SolutionNamespacesOnly;
  private readonly NamespaceGraphBuilder Builder;

  internal NamespaceUseWalker
  (
    SemanticModel semanticModel,
    string project,
    string solutionDirectory,
    IReadOnlyList<string> packageFolders,
    string? treePackageId,
    bool solutionNamespacesOnly,
    NamespaceGraphBuilder builder
  )
  {
    SemanticModel = semanticModel;
    Project = project;
    SolutionDirectory = solutionDirectory;
    PackageFolders = packageFolders;
    TreePackageId = treePackageId;
    SolutionNamespacesOnly = solutionNamespacesOnly;
    Builder = builder;
  }

  public override void Visit(SyntaxNode? node)
  {
    if (node is null || node is UsingDirectiveSyntax || node is TypeSyntax { IsVar: true }) return;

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
      if (typeSyntax.Parent is MemberAccessExpressionSyntax member && ReferenceEquals(member.Name, typeSyntax))
      {
        if (typeSyntax is GenericNameSyntax generic) VisitArguments(generic);
        return;
      }

      VisitOuterType(typeSyntax);
      return;
    }

    base.Visit(node);
  }

  public override void VisitMemberAccessExpression(MemberAccessExpressionSyntax node)
  {
    if (BindsToType(node, out _)) RecordUse(node);
    base.VisitMemberAccessExpression(node);
  }

  private void VisitOuterType(TypeSyntax typeSyntax)
  {
    switch (typeSyntax)
    {
      case ArrayTypeSyntax array:
        VisitOuterType(array.ElementType);
        foreach (ArrayRankSpecifierSyntax rank in array.RankSpecifiers)
        {
          Visit(rank);
        }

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
        VisitOuterType(qualified.Left);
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
      case FunctionPointerTypeSyntax functionPointer:
        foreach (FunctionPointerParameterSyntax parameter in functionPointer.ParameterList.Parameters)
        {
          VisitOuterType(parameter.Type);
        }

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

  private void RecordUse(ExpressionSyntax expression)
  {
    if (!TryGetNamedType(expression, out ITypeSymbol? type) || type is null) return;
    while (type is IArrayTypeSymbol array) type = array.ElementType;
    while (type is IPointerTypeSymbol pointer) type = pointer.PointedAtType;
    if (type.TypeKind is TypeKind.Error or TypeKind.TypeParameter or TypeKind.Dynamic) return;
    if (SolutionNamespacesOnly && !type.Locations.Any(location => location.IsInSource)) return;

    INamespaceSymbol namespaceSymbol = type.ContainingNamespace;
    if (namespaceSymbol is null || namespaceSymbol.IsGlobalNamespace) return;

    string to = namespaceSymbol.ToDisplayString();
    string from = EnclosingNamespace(expression);
    if (string.Equals(from, to, StringComparison.Ordinal)) return;

    string? packageId = SourcePackageFiles.IdOf(type, PackageFolders);
    FileLinePositionSpan span = expression.GetLocation().GetMappedLineSpan();
    int line = span.StartLinePosition.Line + 1;
    Builder.AddUse
    (
      from,
      to,
      Relative(span.Path),
      line < 1 ? 1 : line,
      expression.SpanStart,
      FromSymbol(expression),
      SymbolNames.Of(type),
      packageId
    );
  }

  private bool TryGetNamedType(ExpressionSyntax expression, out ITypeSymbol? type)
  {
    if (expression is TypeSyntax { IsVar: true })
    {
      type = null;
      return false;
    }

    if (expression is TypeSyntax typeSyntax)
    {
      if (!NamesAType(typeSyntax))
      {
        type = null;
        return false;
      }

      type = Resolve(typeSyntax);
      return type is not null;
    }

    return BindsToType(expression, out type);
  }

  private bool BindsToType(ExpressionSyntax expression, out ITypeSymbol? type)
  {
    type = null;
    ISymbol? symbol = SemanticModel.GetSymbolInfo(expression).Symbol;
    if (symbol is ITypeSymbol { TypeKind: not TypeKind.Error and not TypeKind.Dynamic } typeSymbol)
    {
      type = typeSymbol;
      return true;
    }

    if (symbol is IMethodSymbol { MethodKind: MethodKind.Constructor } method
      && method.ContainingType.TypeKind != TypeKind.Error)
    {
      type = method.ContainingType;
      return true;
    }

    return false;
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
      if (current is BaseFieldDeclarationSyntax field)
      {
        foreach (VariableDeclaratorSyntax declarator in field.Declaration.Variables)
        {
          if (SemanticModel.GetDeclaredSymbol(declarator) is ISymbol fieldSymbol
            and (IFieldSymbol or IEventSymbol))
          {
            return SymbolNames.Of(fieldSymbol);
          }

          break;
        }
      }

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
    string relative = Path.IsPathFullyQualified(filePath)
      ? Path.GetRelativePath(SolutionDirectory, filePath)
      : filePath;
    return relative.Length == 0 ? "generated" : relative.Replace('\\', '/');
  }
}
