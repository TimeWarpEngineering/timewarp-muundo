#region Purpose
// Groups load and compile diagnostics by project path.
#endregion

namespace TimeWarp.Muundo.Roslyn;

internal sealed class ProjectFailureLog
{
  private readonly Dictionary<string, (string Project, List<string> Diagnostics)> Items = new(StringComparer.OrdinalIgnoreCase);

  private readonly Dictionary<string, List<string>> Pending = new(StringComparer.OrdinalIgnoreCase);

  internal void Defer(string path, string message)
  {
    if (!Pending.TryGetValue(path, out List<string>? messages))
    {
      messages = [];
      Pending.Add(path, messages);
    }

    messages.Add(message);
  }

  internal void Add(string project, string path, string diagnostic)
  {
    if (project.Length == 0 || path.Length == 0 || diagnostic.Length == 0) return;
    if (!Items.TryGetValue(path, out (string Project, List<string> Diagnostics) item))
    {
      item = (project, []);
      Items.Add(path, item);
    }

    if (!item.Diagnostics.Contains(diagnostic)) item.Diagnostics.Add(diagnostic);
  }

  internal ProjectReadFailure[] ToArray(SortedSet<string> loadMessages)
  {
    foreach ((string path, List<string> messages) in Pending)
    {
      if (!Items.ContainsKey(path)) loadMessages.UnionWith(messages);
    }

    List<ProjectReadFailure> failures = [];
    foreach (KeyValuePair<string, (string Project, List<string> Diagnostics)> item in Items)
    {
      failures.Add(new ProjectReadFailure(item.Value.Project, item.Key, item.Value.Diagnostics, Pending.GetValueOrDefault(item.Key) ?? []));
    }

    return failures.ToArray();
  }
}
