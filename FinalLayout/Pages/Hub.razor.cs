using FinalLayout.Navigation;
using Microsoft.AspNetCore.Components;

namespace FinalLayout.Pages;

public partial class Hub(NavigationTree navigationTree)
{
    private NavNode? _hub;

    [Parameter]
    public string Key { get; set; } = string.Empty;

    protected override void OnParametersSet()
    {
        _hub =
            navigationTree.TryFind(Key, out var node) && node.Kind == NavNodeKind.Hub
                ? node
                : null;
    }
}
