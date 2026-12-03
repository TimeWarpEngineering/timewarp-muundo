# timewarp-muundo

TimeWarp.Muundo reads a .NET solution and reports the projects and packages it references.

A picture of those references is a derived view. The rules about which dependencies are allowed live in a Ramani package model. Muundo is the other half: what the code declares, as plain data. It does not judge a dependency, and it does not draw one. It does not reference Ramani, Pele, or Roslyn.

```csharp
using TimeWarp.Muundo;

SolutionReadResult result = SolutionReader.Read("app.slnx");
IReadOnlyList<ObservedNamePair> pairs = result.Graph.NamePairs;
```

`Read` takes a `.slnx` path or a directory that contains one. Nodes and edges are ordered by name. Each edge records the file and line that declare it. A project the solution names that is missing on disk is listed on `SolutionReadResult.MissingProjects` and does not throw.

An include whose node name contains `$(` is left off the graph. The reader substitutes `$(MSBuildThisFileDirectory)` and `$(MSBuildProjectDirectory)` and does not evaluate other properties. `UnresolvedReferences` lists each such include with the file and line that declare it. A project path such as `$(SourceDirectory)x/x.csproj` stays on the graph, because the node name is the file name.

A source-only package, whose files compile into the consumer and which adds no assembly, is an edge of kind `SourcePackage`. The reader tells that apart from an ordinary package by `obj/project.assets.json`. When that file is absent, the edge stays `PackageReference` and `UnknownPackageKinds` says the kind is unknown.

`NamePairs` is the (from, to) projection of every edge, including `SourcePackage`. A caller that must leave source packages out filters `Edges` by `Kind` first.

## Namespaces

`TimeWarp.Muundo.Roslyn` reads namespace-to-namespace uses from compiled symbols. The core package does not reference it.

```csharp
using TimeWarp.Muundo.Roslyn;

NamespaceReadResult namespaces = NamespaceReader.Read("app.slnx");
```

Nodes are kind `Namespace`, nested by dotted name, and each lists the projects that declare it. An edge is a type use: a base type, an interface, a signature, an attribute, a generic argument, or a name in a method body. A `using` alone is not an edge. `var` is not an edge either: the type a value has is not a name, including `foreach`, `out var`, and deconstruction. By default, edges stay inside namespaces the solution declares. A project that fails to load or compile is listed on `ProjectFailures`, and the rest are still read.

## Conformance

`TimeWarp.Muundo.Conformance` judges those edges against a Ramani package model. The core packages do not reference Ramani. A test builds the model and calls the check. A refused edge names the two packages, the rule, and the file and line. A name no package claims is a warning unless the option makes it an error.

```csharp
using TimeWarp.Muundo.Conformance;
using TimeWarp.Ramani.Packages;

PackageModelDefinition model = PackageModel.Named("App")
  .Package("Domain").BoundTo("App.Domain").Done()
  .Package("Infrastructure").BoundTo("App.Infrastructure").Done()
  .Depends("Infrastructure", "Domain")
  .Build();

SolutionConformance.Check(model, "app.slnx").ThrowIfFailed();
```

A project is matched by its assembly name. A namespace is matched by its namespace. A NuGet package is matched by its package id.
