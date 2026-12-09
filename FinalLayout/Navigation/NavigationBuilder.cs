using System.Text.RegularExpressions;
using Telerik.SvgIcons;

namespace FinalLayout.Navigation;

public sealed partial class NavigationBuilder
{
    private readonly List<NavNode> _roots = [];

    [GeneratedRegex(@"^[a-z0-9]+(-[a-z0-9]+)*(\.[a-z0-9]+(-[a-z0-9]+)*)*$")]
    private static partial Regex KeyPattern();

    public NavigationBuilder Page(
        string key,
        string text,
        string route,
        ISvgIcon icon,
        string? description = null,
        IReadOnlyList<NavAction>? actions = null
    )
    {
        _roots.Add(CreatePage(key, text, route, icon, description, actions));
        return this;
    }

    public NavigationBuilder Hub(
        string key,
        string text,
        ISvgIcon icon,
        Action<HubBuilder> configure,
        string? description = null,
        IReadOnlyList<NavAction>? actions = null
    )
    {
        _roots.Add(CreateHub(key, text, icon, configure, description, actions));
        return this;
    }

    public NavigationBuilder Group(
        string key,
        string text,
        Action<GroupBuilder> configure,
        string? description = null
    )
    {
        ArgumentNullException.ThrowIfNull(configure);
        var builder = new GroupBuilder();
        configure(builder);

        _roots.Add(
            new NavNode
            {
                Key = key,
                Kind = NavNodeKind.Group,
                Text = text,
                Description = description,
                Children = builder.Nodes,
            }
        );

        return this;
    }

    public NavigationTree Build()
    {
        var keys = new HashSet<string>(StringComparer.Ordinal);
        var routes = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        foreach (var root in _roots)
        {
            Validate(root, parent: null, keys, routes);
        }

        return new NavigationTree([.. _roots]);
    }

    private static void Validate(
        NavNode node,
        NavNode? parent,
        HashSet<string> keys,
        HashSet<string> routes
    )
    {
        if (string.IsNullOrWhiteSpace(node.Key) || !KeyPattern().IsMatch(node.Key))
        {
            throw new InvalidOperationException(
                $"Navigation key '{node.Key}' does not match the required lowercase dotted format."
            );
        }

        if (!keys.Add(node.Key))
        {
            throw new InvalidOperationException($"Navigation key '{node.Key}' is duplicated.");
        }

        if (string.IsNullOrWhiteSpace(node.Text))
        {
            throw new InvalidOperationException($"Navigation node '{node.Key}' must have text.");
        }

        node.Parent = parent;

        switch (node.Kind)
        {
            case NavNodeKind.Group:
                if (parent is not null)
                {
                    throw new InvalidOperationException(
                        $"Group '{node.Key}' can only be placed at the root."
                    );
                }

                if (node.Route is not null)
                {
                    throw new InvalidOperationException(
                        $"Group '{node.Key}' must not define a route."
                    );
                }

                if (node.Children.Count == 0)
                {
                    throw new InvalidOperationException(
                        $"Group '{node.Key}' must contain at least one child."
                    );
                }

                break;

            case NavNodeKind.Hub:
                ValidateRoutable(node, routes);

                if (node.Children.Count == 0)
                {
                    throw new InvalidOperationException(
                        $"Hub '{node.Key}' must contain at least one child."
                    );
                }

                if (node.Children.Any(child => child.Kind != NavNodeKind.Page))
                {
                    throw new InvalidOperationException(
                        $"Hub '{node.Key}' may only contain Page nodes."
                    );
                }

                break;

            case NavNodeKind.Page:
                ValidateRoutable(node, routes);

                if (node.Children.Count > 0)
                {
                    throw new InvalidOperationException(
                        $"Page '{node.Key}' must not have children."
                    );
                }

                break;

            default:
                throw new InvalidOperationException(
                    $"Unknown navigation node kind '{node.Kind}' for '{node.Key}'."
                );
        }

        foreach (var child in node.Children)
        {
            Validate(child, node, keys, routes);
        }
    }

    private static void ValidateRoutable(NavNode node, HashSet<string> routes)
    {
        if (node.Icon is null)
        {
            throw new InvalidOperationException(
                $"Navigation node '{node.Key}' must specify an icon."
            );
        }

        if (string.IsNullOrWhiteSpace(node.Route) || !node.Route.StartsWith('/'))
        {
            throw new InvalidOperationException(
                $"Navigation node '{node.Key}' must specify a root-relative route."
            );
        }

        var normalized = NavigationTree.NormalizePath(node.Route);
        if (!routes.Add(normalized))
        {
            throw new InvalidOperationException(
                $"Navigation route '{node.Route}' on '{node.Key}' is duplicated."
            );
        }
    }

    internal static NavNode CreatePage(
        string key,
        string text,
        string route,
        ISvgIcon icon,
        string? description,
        IReadOnlyList<NavAction>? actions
    ) =>
        new()
        {
            Key = key,
            Kind = NavNodeKind.Page,
            Text = text,
            Description = description,
            Route = route,
            Icon = icon,
            Actions = actions is null ? [] : [.. actions],
        };

    internal static NavNode CreateHub(
        string key,
        string text,
        ISvgIcon icon,
        Action<HubBuilder> configure,
        string? description = null,
        IReadOnlyList<NavAction>? actions = null
    )
    {
        ArgumentNullException.ThrowIfNull(configure);
        var builder = new HubBuilder();
        configure(builder);

        return new NavNode
        {
            Key = key,
            Kind = NavNodeKind.Hub,
            Text = text,
            Description = description,
            Route = Routes.Hub(key),
            Icon = icon,
            Children = builder.Nodes,
            Actions = actions is null ? [] : [.. actions],
        };
    }

    public sealed class GroupBuilder
    {
        private readonly List<NavNode> _nodes = [];
        internal IReadOnlyList<NavNode> Nodes => [.. _nodes];

        public GroupBuilder Page(
            string key,
            string text,
            string route,
            ISvgIcon icon,
            string? description = null,
            IReadOnlyList<NavAction>? actions = null
        )
        {
            _nodes.Add(CreatePage(key, text, route, icon, description, actions));
            return this;
        }

        public GroupBuilder Hub(
            string key,
            string text,
            ISvgIcon icon,
            Action<HubBuilder> configure,
            string? description = null,
            IReadOnlyList<NavAction>? actions = null
        )
        {
            _nodes.Add(CreateHub(key, text, icon, configure, description, actions));
            return this;
        }
    }

    public sealed class HubBuilder
    {
        private readonly List<NavNode> _nodes = [];
        internal IReadOnlyList<NavNode> Nodes => [.. _nodes];

        public HubBuilder Page(
            string key,
            string text,
            string route,
            ISvgIcon icon,
            string? description = null,
            IReadOnlyList<NavAction>? actions = null
        )
        {
            _nodes.Add(CreatePage(key, text, route, icon, description, actions));
            return this;
        }
    }
}
