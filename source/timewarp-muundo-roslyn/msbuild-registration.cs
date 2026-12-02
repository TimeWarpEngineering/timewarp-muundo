#region Purpose
// Registers the SDK MSBuild before any Microsoft.Build type is used.
#endregion
#region Design
// RegisterDefaults must run before the workspace assembly loads Microsoft.Build. This type references
// only the locator. NamespaceReader calls it, then a separate method touches the workspace.
#endregion

namespace TimeWarp.Muundo.Roslyn;

internal static class MsBuildRegistration
{
  internal static void Ensure()
  {
    if (MSBuildLocator.IsRegistered) return;
    MSBuildLocator.RegisterDefaults();
  }
}
