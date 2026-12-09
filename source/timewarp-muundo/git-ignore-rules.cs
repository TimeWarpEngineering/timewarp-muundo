#region Purpose
// Answers whether a path under a directory scan is ignored by the .gitignore files that apply to it.
#endregion
#region Design
// Only .gitignore files are read. .git/info/exclude and core.excludesFile are not, so the answer
// does not depend on one machine's git setup. The rules start with every .gitignore from the
// enclosing repository root (the nearest ancestor holding .git) down to the scan root; outside a
// repository only the scan root's own .gitignore files apply. A scan then adds each directory's
// .gitignore as it descends. Within that ordered list the last matching pattern wins, and a
// pattern that starts with ! re-includes. A pattern with a slash before its end is anchored to the
// .gitignore's directory; one without matches a name at any depth below it. A trailing slash
// matches directories only. *, ?, [...], and ** follow git's rules. Matching is case-sensitive
// except on Windows. git's rule that a file under an ignored directory cannot be re-included holds
// because the scan never enters an ignored directory.
#endregion

namespace TimeWarp.Muundo;

internal sealed class GitIgnoreRules
{
  private static readonly RegexOptions MatchOptions = OperatingSystem.IsWindows()
    ? RegexOptions.CultureInvariant | RegexOptions.IgnoreCase
    : RegexOptions.CultureInvariant;

  private readonly List<Rule> Rules;

  private GitIgnoreRules(List<Rule> rules)
  {
    Rules = rules;
  }

  /// <summary>Rules from the repository root (or the scan root outside a repository) down to <paramref name="root"/>.</summary>
  internal static GitIgnoreRules ForRoot(string root)
  {
    string full = Path.GetFullPath(root);
    List<string> chain = [];
    string? repository = null;
    for (DirectoryInfo? directory = new(full); directory is not null; directory = directory.Parent)
    {
      chain.Add(directory.FullName);
      string marker = Path.Combine(directory.FullName, ".git");
      if (Directory.Exists(marker) || File.Exists(marker))
      {
        repository = directory.FullName;
        break;
      }
    }

    GitIgnoreRules rules = new([]);
    if (repository is null)
    {
      rules.AddDirectory(full);
      return rules;
    }

    chain.Reverse();
    foreach (string directory in chain)
    {
      rules.AddDirectory(directory);
    }

    return rules;
  }

  /// <summary>A copy that also holds <paramref name="directory"/>'s own .gitignore, if it has one.</summary>
  internal GitIgnoreRules With(string directory)
  {
    string file = Path.Combine(directory, ".gitignore");
    if (!File.Exists(file)) return this;
    GitIgnoreRules copy = new([.. Rules]);
    copy.AddDirectory(directory);
    return copy;
  }

  internal bool IsIgnored(string fullPath, bool isDirectory)
  {
    bool ignored = false;
    foreach (Rule rule in Rules)
    {
      if (rule.DirectoryOnly && !isDirectory) continue;
      string? relative = RelativeUnder(rule.BaseDirectory, fullPath);
      if (relative is null) continue;
      if (rule.Pattern.IsMatch(relative)) ignored = !rule.Negated;
    }

    return ignored;
  }

  private void AddDirectory(string directory)
  {
    string file = Path.Combine(directory, ".gitignore");
    if (!File.Exists(file)) return;
    foreach (string line in File.ReadLines(file))
    {
      Rule? rule = Parse(directory, line);
      if (rule is not null) Rules.Add(rule);
    }
  }

  private static string? RelativeUnder(string baseDirectory, string fullPath)
  {
    string relative = Path.GetRelativePath(baseDirectory, fullPath).Replace('\\', '/');
    if (relative == "." || relative.StartsWith("../", StringComparison.Ordinal) || relative == "..") return null;
    if (Path.IsPathRooted(relative)) return null;
    return relative;
  }

  private static Rule? Parse(string baseDirectory, string line)
  {
    string text = line.TrimEnd('\r', '\n');
    if (text.Length == 0 || text[0] == '#') return null;
    text = TrimTrailingSpaces(text);
    if (text.Length == 0) return null;

    bool negated = false;
    if (text[0] == '!')
    {
      negated = true;
      text = text[1..];
    }
    else if (text.StartsWith("\\!", StringComparison.Ordinal) || text.StartsWith("\\#", StringComparison.Ordinal))
    {
      text = text[1..];
    }

    bool directoryOnly = text.EndsWith('/');
    if (directoryOnly) text = text.TrimEnd('/');
    if (text.Length == 0) return null;

    bool anchored = text.Contains('/', StringComparison.Ordinal);
    if (text.StartsWith('/')) text = text[1..];
    if (text.Length == 0) return null;

    string body = GlobToRegex(text);
    string pattern = anchored ? "^" + body + "$" : "^(?:.*/)?" + body + "$";
    return new Rule(baseDirectory, new Regex(pattern, MatchOptions), negated, directoryOnly);
  }

  private static string TrimTrailingSpaces(string text)
  {
    int end = text.Length;
    while (end > 0 && text[end - 1] == ' ')
    {
      if (end > 1 && text[end - 2] == '\\') break;
      end--;
    }

    return text[..end];
  }

  private static string GlobToRegex(string glob)
  {
    StringBuilder builder = new();
    int index = 0;
    while (index < glob.Length)
    {
      char current = glob[index];
      if (current == '*' && index + 1 < glob.Length && glob[index + 1] == '*')
      {
        bool atStart = index == 0;
        bool afterSlash = index > 0 && glob[index - 1] == '/';
        int after = index + 2;
        bool beforeSlash = after < glob.Length && glob[after] == '/';
        bool atEnd = after == glob.Length;
        if ((atStart || afterSlash) && beforeSlash)
        {
          builder.Append("(?:.*/)?");
          index = after + 1;
          continue;
        }

        if (afterSlash && atEnd)
        {
          builder.Append(".*");
          index = after;
          continue;
        }

        builder.Append("[^/]*");
        index = after;
        continue;
      }

      switch (current)
      {
        case '*':
          builder.Append("[^/]*");
          index++;
          break;
        case '?':
          builder.Append("[^/]");
          index++;
          break;
        case '\\' when index + 1 < glob.Length:
          builder.Append(Regex.Escape(glob[index + 1].ToString()));
          index += 2;
          break;
        case '[':
          index = AppendClass(glob, index, builder);
          break;
        default:
          builder.Append(Regex.Escape(current.ToString()));
          index++;
          break;
      }
    }

    return builder.ToString();
  }

  private static int AppendClass(string glob, int start, StringBuilder builder)
  {
    int cursor = start + 1;
    bool negated = cursor < glob.Length && (glob[cursor] == '!' || glob[cursor] == '^');
    if (negated) cursor++;
    int first = cursor;
    while (cursor < glob.Length && (glob[cursor] != ']' || cursor == first)) cursor++;
    if (cursor >= glob.Length)
    {
      builder.Append(Regex.Escape("["));
      return start + 1;
    }

    StringBuilder set = new();
    for (int index = first; index < cursor; index++)
    {
      char character = glob[index];
      if (character == '\\' || character == ']' || character == '[' || character == '^')
      {
        set.Append('\\');
      }

      set.Append(character);
    }

    builder.Append('[');
    if (negated) builder.Append('^');
    builder.Append(set);
    builder.Append(']');
    return cursor + 1;
  }

  private sealed record Rule(string BaseDirectory, Regex Pattern, bool Negated, bool DirectoryOnly);
}
