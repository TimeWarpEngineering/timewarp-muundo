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
          "namespace Emitted { public class FromGenerator { public AppNs.Marker Touch() => new(); } } // " + assemblyName
        );
      }
    );
  }
}
