using Telerik.SvgIcons;

namespace FinalLayout.Navigation;

public sealed class NavNode
{
    public required string Key { get; init; }
    public required NavNodeKind Kind { get; init; }
    public required string Text { get; init; }
    public string? Description { get; init; }
    public string? Route { get; init; }
    public ISvgIcon? Icon { get; init; }
    public IReadOnlyList<NavAction> Actions { get; init; } = [];
    public IReadOnlyList<NavNode> Children { get; init; } = [];
    public NavNode? Parent { get; internal set; }
}
