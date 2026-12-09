using FinalLayout.Navigation;
using Microsoft.AspNetCore.Components;

namespace FinalLayout.Components.Navigation;

public partial class NavTileGrid
{
    [Parameter, EditorRequired]
    public IReadOnlyList<NavNode> Nodes { get; set; } = [];
}
