#region Purpose
// The one call a DevTools host makes to add Muundo's diagrams to the Diagrams plugin.
#endregion

#region Design
// The host adds the plugin with devtools.AddDiagrams() and then calls this. It registers the
// observed package reader through AddSolutionDiagramReader, which keeps one registration per reader
// type, so calling it twice draws the diagram once.
#endregion

namespace TimeWarp.Muundo.DevTools;

public static class MuundoDiagramsServiceCollectionExtensions
{
  public static IServiceCollection AddMuundoDiagrams(this IServiceCollection serviceCollection)
  {
    ArgumentNullException.ThrowIfNull(serviceCollection);
    return serviceCollection.AddSolutionDiagramReader<ObservedPackageReader>();
  }
}
