using System.Diagnostics.CodeAnalysis;

namespace FinalLayout.Navigation;

public sealed class NavigationTree
{
    private readonly Dictionary<string, NavNode> _byKey;
    private readonly Dictionary<string, NavNode> _byRoute;
    private readonly (string Prefix, NavNode Node)[] _prefixRoutes;

    public IReadOnlyList<NavNode> Roots { get; }

    internal NavigationTree(IReadOnlyList<NavNode> roots)
    {
        Roots = roots;
        _byKey = new Dictionary<string, NavNode>(StringComparer.Ordinal);
        _byRoute = new Dictionary<string, NavNode>(StringComparer.OrdinalIgnoreCase);

        foreach (var root in roots)
        {
            Index(root);
        }

        _prefixRoutes = _byRoute
            .Where(kvp => kvp.Key != "/")
            .OrderByDescending(kvp => kvp.Key.Length)
            .Select(kvp => (kvp.Key, kvp.Value))
            .ToArray();
    }

    public NavNode Find(string key) =>
        _byKey.TryGetValue(key, out var node)
            ? node
            : throw new KeyNotFoundException($"Navigation node '{key}' was not found.");

    public bool TryFind(string key, [NotNullWhen(true)] out NavNode? node) =>
        _byKey.TryGetValue(key, out node);

    public NavNode? FindByUrl(string uri)
    {
        if (string.IsNullOrWhiteSpace(uri))
        {
            return null;
        }

        var path = NormalizePath(uri);

        if (_byRoute.TryGetValue(path, out var exact))
        {
            return exact;
        }

        foreach (var (prefix, node) in _prefixRoutes)
        {
            if (
                path.StartsWith(prefix, StringComparison.OrdinalIgnoreCase)
                && (path.Length == prefix.Length || path[prefix.Length] == '/')
            )
            {
                return node;
            }
        }

        return null;
    }

    public IReadOnlyList<NavNode> PathTo(NavNode node)
    {
        var path = new List<NavNode>();
        for (var current = node; current is not null; current = current.Parent)
        {
            if (current.Kind != NavNodeKind.Group)
            {
                path.Add(current);
            }
        }

        path.Reverse();
        return path;
    }

    private void Index(NavNode node)
    {
        _byKey.Add(node.Key, node);

        if (node.Route is not null)
        {
            _byRoute.Add(NormalizePath(node.Route), node);
        }

        foreach (var child in node.Children)
        {
            Index(child);
        }
    }

    internal static string NormalizePath(string uri)
    {
        var path = uri;

        if (Uri.TryCreate(uri, UriKind.Absolute, out var absolute))
        {
            path = absolute.AbsolutePath;
        }
        else
        {
            var queryOrFragment = path.IndexOfAny(['?', '#']);
            if (queryOrFragment >= 0)
            {
                path = path[..queryOrFragment];
            }
        }

        if (!path.StartsWith('/'))
        {
            path = "/" + path;
        }

        if (path.Length > 1)
        {
            path = path.TrimEnd('/');
        }

        return path;
    }
}
