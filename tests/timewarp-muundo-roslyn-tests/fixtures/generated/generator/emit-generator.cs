using Microsoft.CodeAnalysis;

namespace FixtureGenerator;

[Generator]
public sealed class EmitGenerator : IIncrementalGenerator
{
  public void Initialize(IncrementalGeneratorInitializationContext context)
  {
    context.RegisterSourceOutput
    (
      context.CompilationProvider,
      static (production, compilation) =>
      {
        string assemblyName = compilation.AssemblyName ?? "app";
        production.AddSource
        (
          "emitted.g.cs",
          $$"""
          namespace System { public class LocalMarker { } }
          namespace Emitted
          {
            public class FromGenerator
            {
              public System.DateTime Timestamp;
              public System.LocalMarker Local;
          #line 42 "app/Widget.razor"
              public AppNs.Marker Touch() => new();
          #line default
            }
          }
          // {{assemblyName}}
          """
        );
      }
    );
  }
}
