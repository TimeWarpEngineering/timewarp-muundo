# timewarp-muundo

*Muundo* is Swahili for "structure". TimeWarp.Muundo reads the structure of .NET code: a solution, a project, or a directory of projects, and the projects and packages they reference.

A picture of those references is a derived view. The rules about which dependencies are allowed live in a Ramani package model. Muundo is the other half: what the code declares, as plain data. The core package does not judge a dependency and does not draw one. It does not reference Ramani, Pele, or Roslyn.

## Install

The packages are on nuget.org: `TimeWarp.Muundo`, `TimeWarp.Muundo.Roslyn`, `TimeWarp.Muundo.Pele`, `TimeWarp.Muundo.Conformance`, and `TimeWarp.Muundo.DevTools`. Their dependencies are on nuget.org too, so no extra package source or token is needed.

```bash
dotnet add package TimeWarp.Muundo.Conformance --prerelease
```

## Solution reader

```csharp
using TimeWarp.Muundo;

SolutionReadResult result = SolutionReader.Read("app.slnx");
IReadOnlyList<ObservedNamePair> pairs = result.Graph.NamePairs;
```

`Read` takes any of these inputs. A solution is not required.

| Input | Projects read |
|-------|---------------|
| `.slnx` or `.sln` file | Every project the solution names. Solution folders are the parents the diagram nests by. |
| `.csproj` file | That project and the projects it reaches transitively through `ProjectReference` paths that contain no remaining MSBuild properties. |
| Directory with a `.slnx` (or else a `.sln`) | That solution. Several solutions pick the one named after the directory. |
| Directory with no solution | Every `*.csproj` under it. |

```csharp
SolutionReadResult fromProject = SolutionReader.Read("source/app/app.csproj");
SolutionReadResult fromDirectory = SolutionReader.Read("source");
```

A directory scan skips a directory named `bin` or `obj` (any letter case), a directory whose name starts with a dot, a symbolic link to a directory, and any path the `.gitignore` files ignore (from the repository root down; `.git/info/exclude` and the global excludes file are not read). Without solution folders, a project's parent is its directory relative to the root that was read. For a `.csproj` that root is the deepest directory holding every project it reaches. Two projects with the same file name in different directories fail the read, and the message names both paths.

`SolutionReadResult.ProjectFailures` names each unreadable project with its relative path and diagnostics. The reader keeps the other projects, and DevTools draws them with a warning for each failure. A malformed `.slnx` still throws an XML exception that names the solution path.

Nodes and edges are ordered by name. Each edge records the file and line that declare it, relative to the root. `SolutionReadResult.MissingProjects` lists missing solution entries and missing paths followed during a `.csproj` read. A directory scan only finds files on disk. Named project edges to missing, unreadable, or outside targets stay on the graph and appear in `UnresolvedProjectEdges` with their file and line. They fail conformance. A property in the directory alone does not cause a finding when the project name matches a readable project in the set. `NamespaceReadResult.ProjectsOutsideSet` lists additional projects MSBuild loaded and the namespace reader walked. When the input is a solution, `UnlistedProjects` lists each `*.csproj` under the solution's directory that the solution does not name, with the same skip rule. `SolutionReader.ListProjects` returns the resolved `ProjectSet` and follows references only for a project input.

An include whose node name contains `$(` is left off the graph. The reader substitutes `$(MSBuildThisFileDirectory)` and `$(MSBuildProjectDirectory)` and does not evaluate other properties. `UnresolvedReferences` lists each such include with the file and line that declare it. A project path such as `$(SourceDirectory)x/x.csproj` stays on the graph, because the node name is the file name.

A source-only package, whose files compile into the consumer and which adds no assembly, is an edge of kind `SourcePackage`. The reader tells that apart from an ordinary package by `obj/project.assets.json`. When that file is absent, the edge stays `PackageReference` and `UnknownPackageKinds` says the kind is unknown.

`NamePairs` is the (from, to) projection of every edge, including `SourcePackage`. A caller that must leave source packages out filters `Edges` by `Kind` first.

## Namespaces

`TimeWarp.Muundo.Roslyn` reads namespace-to-namespace uses from compiled symbols. The core package does not reference it.

```csharp
using TimeWarp.Muundo.Roslyn;

NamespaceReadResult namespaces = NamespaceReader.Read("app.slnx");
```

`NamespaceReader.Read` and `SolutionReader.Read` start from the same `ProjectSet`. MSBuild can load additional projects. `NamespaceReader.Read` lists each extra project it walks in `ProjectsOutsideSet`.

`NamespaceReader.Read` and the default `SolutionConformance.Check` both use the Roslyn build host. The calling process must allow reflection-based JSON serialization and dynamic code. Ordinary .NET 11 console projects enable both by default. In a file-based app, put these directives above the `using` statements.

```csharp
#:property JsonSerializerIsReflectionEnabledByDefault=true
#:property DynamicCodeSupport=true
```

Nodes are kind `Namespace`, nested by dotted name, and each lists the projects that declare it. An edge is a type use: a base type, an interface, a signature, an attribute, a generic argument, or a name in a method body. A `using` alone is not an edge. `var` is not an edge either: the type a value has is not a name, including `foreach`, `out var`, and deconstruction. An extension call such as `item.Save()` or an unqualified member imported with `using static` adds no edge to its declaring type. Naming the type explicitly, as in `Extensions.Save(item)`, counts as a type use.

By default, the reader keeps uses of types with source locations, including generated and source-package types. Set `SolutionNamespacesOnly` to `false` to include types from referenced binaries. Filter edges by `SourcePackageId` to omit source-package targets. Evidence follows source mappings back to files such as Razor components.

A project that fails to load or compile is listed on `ProjectFailures`, and the rest are still read. `LoadMessages` lists workspace warnings and MSBuild messages for projects that compiled without errors.

## Package diagram

`TimeWarp.Muundo.Pele` draws an `ObservedGraph` with TimeWarp.Pele. The core package does not reference it. A node becomes a package, nested by its parent: a namespace sits in the parent named by its dotted name, and a project sits in its solution folder. A parent that is not already a node is drawn so the nesting has a package to sit in. An edge is a dependency arrow. A project reference is a dependency, a NuGet package reference is an import, a namespace use is an access, and a source-only package is a merge. The line is solid. Pass `(from, to)` pairs to mark violations. Use the observed project file stems, package IDs or namespace names from the graph. The model’s package names can differ. The adapter does not reference Ramani.

```csharp
using TimeWarp.Muundo.Pele;

RenderResult picture = ObservedPackageDiagram.Render(result.Graph);
```

`PackageDiagramOptions.OmitPackageNodes` leaves NuGet package nodes out. `NamespaceDepth` draws a namespace deeper than that many segments as its ancestor at that depth. To customize the title or direction, set `Title` or `Direction` on the result of `ObservedPackageDiagram.ToDiagram` and call `PeleRenderer.RenderPackage` with `ObservedPackageDiagram.FontFamily` in the render options.

## DevTools Diagrams provider

`TimeWarp.Muundo.DevTools` draws a repository's observed package diagram in TimeWarp DevTools Diagrams. The Diagrams plugin (`TimeWarp.DevTools.Diagrams`) is a generic viewer and references no domain package. This provider is the only Muundo package that references DevTools. A host adds the plugin and then this provider:

```csharp
using TimeWarp.DevTools.Diagrams;
using TimeWarp.Muundo.DevTools;

webApplicationBuilder.AddTimeWarpDevTools(devtools => devtools.AddDiagrams());
webApplicationBuilder.Services.AddMuundoDiagrams();
```

`AddMuundoDiagrams()` registers `ObservedPackageReader`, an `ISolutionDiagramReader`. Its kind is `observed-package` ("Observed Package Diagram"), and it leads the sidebar. The reader runs `SolutionReader.Read` on the root `.slnx` and draws the result with `OmitPackageNodes = true`. A click on a project copies `path/to/project.csproj:1 — name`. A missing project is a warning. Only unresolved project references appear as informational notes. A diagnostic declared in the `.slnx` is at its line there. One declared in another file, such as a project or `Directory.Build.props`, is on the `.slnx` at line 0, and its message names the declaring file and line. If the solution cannot be read or drawn, the reading is an error with no SVG, and the page keeps the last good drawing.

## Conformance

The check keeps both reader results in `SolutionReadResult` and `NamespaceReadResult`. Each violation carries its original `ObservedEdge`. To mark refused project and package edges without reading the solution again, use the observed pairs from that graph.

```csharp
ConformanceCheckResult result = SolutionConformance.Check(model, "app.slnx");
PackageDiagram diagram = ObservedPackageDiagram.ToDiagram(
    result.SolutionReadResult.Graph,
    result.Violations.Where(v => v.ObservedEdge.Kind != ObservedEdgeKind.NamespaceUse)
                     .Select(v => v.ObservedPair));
```

`UnknownPackageKinds` lists every package the reader could not classify. If the model allows a reference but would refuse a source package, the check reports the unknown kind in `UnknownKindErrors` and fails. `Errors` supplies both the verdict and the lines of `FailureMessage`.

`TimeWarp.Muundo.Conformance` judges those edges against a Ramani package model. The core packages do not reference Ramani. A test builds the model and calls the check. A refused edge names the two packages, the rule, and the file and line.

In this example, `source/app/app.csproj` builds the `App` assembly and references both `App.Domain` and `App.Infrastructure`.

```csharp
using TimeWarp.Muundo.Conformance;
using TimeWarp.Ramani.Packages;

PackageModelDefinition model = PackageModel.Named("App")
  .Package("App").BoundTo("App").Done()
  .Package("Domain").BoundTo("App.Domain").Done()
  .Package("Infrastructure").BoundTo("App.Infrastructure").Done()
  .Depends("App", "Domain")
  .Depends("App", "Infrastructure")
  .Depends("Infrastructure", "Domain")
  .Build();

SolutionConformance.Check(model, "app.slnx").ThrowIfFailed();
SolutionConformance.Check(model, "source/app/app.csproj").ThrowIfFailed();
```

`Check` accepts the same inputs as `SolutionReader.Read`: a `.slnx` or `.sln`, a `.csproj`, or a directory with or without a solution. By default, the project and namespace readers share one project set.

To check only project and package references, pass `new ConformanceCheckOptions { ProjectOnly = true }` as the third argument to `SolutionConformance.Check`. This skips namespace dependencies and does not compile the solution, so the check cannot report compile failures.

A bound name matches exactly. Use the assembly name for a project, the full namespace for a namespace, and the package id for a NuGet package. Each nested namespace needs its own binding. By default an unclaimed project fails the check. Unclaimed namespaces and packages produce warnings. Set `ConformanceCheckOptions.UnclaimedErrorKinds` to choose which kinds fail.

A project under the solution directory that the solution omits fails the check. List accepted files or folders in `ConformanceCheckOptions.AcceptedUnlistedPaths`, relative to the solution directory. Matching projects remain visible as warnings on `UnlistedProjects`. Each entry must match at least one unlisted project or the check fails.

## Releasing

A release publishes to nuget.org with NuGet Trusted Publishing. Bump `<Version>` in `source/Directory.Build.props` and `tools/dev-cli/source/Directory.Build.props`, merge, and wait for the master push to upload `Packages-N`. Then run `dev release` from a clean, synced master. It refuses a version that nuget.org already lists. The published GitHub Release runs `dev workflow` in release mode: the `nuget/login` step exchanges the job's OIDC token for a short-lived API key (user `TimeWarp.Enterprises`), and the release pushes the nupkgs from `Packages-N` to `https://api.nuget.org/v3/index.json` with that key and `--skip-duplicate`. It does not rebuild. No API key is stored in the repository. To check the nuget.org Trusted Publishing policy without publishing, run `gh workflow run workflow.yml -f mode=probe`.
