using FinalLayout.Navigation;
using FinalLayout.State;
using Microsoft.AspNetCore.Components;
using Telerik.Blazor.Components;

namespace FinalLayout.Layout;

public partial class MainLayout(
    NavigationTree navigationTree,
    NavigationContext navigationContext,
    NavigationManager navigationManager
) : IAsyncDisposable
{
    [CascadingParameter]
    private ShellState ShellState { get; set; } = default!;

    [CascadingParameter]
    private ResponsiveState ResponsiveState { get; set; } = default!;

    private TelerikDrawer<NavNode> _drawer = default!;
    private IReadOnlyList<IReadOnlyList<NavNode>> _sections = [];
    private IReadOnlyList<NavNode> _drawerItems = [];

    private bool DrawerMiniMode => ResponsiveState.IsSmallUp;
    private DrawerMode DrawerMode =>
        ResponsiveState.IsSmallUp ? DrawerMode.Push : DrawerMode.Overlay;

    private NavNode? ActiveTopLevelNode =>
        navigationContext.CurrentNode is { Parent.Kind: NavNodeKind.Hub } node
            ? node.Parent
            : navigationContext.CurrentNode;

    protected override void OnInitialized()
    {
        var sections = new List<IReadOnlyList<NavNode>>();
        var topLevelPages = navigationTree
            .Roots.Where(node => node.Kind != NavNodeKind.Group)
            .ToList();

        if (topLevelPages.Count > 0)
        {
            sections.Add(topLevelPages);
        }

        foreach (var group in navigationTree.Roots.Where(node => node.Kind == NavNodeKind.Group))
        {
            sections.Add(group.Children);
        }

        _sections = sections;
        _drawerItems = [.. sections.SelectMany(section => section)];

        navigationContext.Changed += OnNavigationChanged;
    }

    private async void OnNavigationChanged()
    {
        try
        {
            await InvokeAsync(StateHasChanged);
        }
        catch (Exception ex)
        {
            await DispatchExceptionAsync(ex);
        }
    }

    private async Task ToggleDrawerAsync()
    {
        await _drawer.ToggleAsync();
    }

    private void OnItemSelected(NavNode item)
    {
        if (item.Route is not null)
        {
            navigationManager.NavigateTo(item.Route);
        }
    }

    private bool IsActiveOrAncestor(NavNode node)
    {
        var current = navigationContext.CurrentNode;
        return current is not null && (current == node || current.Parent == node);
    }

    private string GetSelectedItemClass(NavNode item)
    {
        var current = navigationContext.CurrentNode;
        if (current is null)
        {
            return string.Empty;
        }

        if (ShellState.DrawerExpanded)
        {
            return current == item ? "k-selected" : string.Empty;
        }

        return current == item || current.Parent == item ? "k-selected" : string.Empty;
    }

    private string GetTooltipClass() =>
        ShellState.DrawerExpanded ? string.Empty : "tooltip-target-right";

    public ValueTask DisposeAsync()
    {
        navigationContext.Changed -= OnNavigationChanged;
        return ValueTask.CompletedTask;
    }
}
