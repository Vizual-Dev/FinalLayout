using FinalLayout.Navigation;
using FinalLayout.State;
using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;
using Telerik.Blazor.Components;
using Telerik.SvgIcons;

namespace FinalLayout.Layout;

public partial class MainLayout(
    NavigationTree navigationTree,
    NavigationContext navigationContext,
    NavigationManager navigationManager,
    IJSRuntime jsRuntime
) : IAsyncDisposable
{
    [CascadingParameter]
    private ShellState ShellState { get; set; } = default!;

    [CascadingParameter]
    private ResponsiveState ResponsiveState { get; set; } = default!;

    private TelerikDrawer<NavNode> _drawer = default!;
    private ElementReference _scrollWrapperRef;
    private ElementReference _scrollableNavRef;
    private string? _initializedScrollElementId;
    private DrawerScrollInterop? _drawerScrollInterop;
    private IReadOnlyList<NavNode> _topLevelPages = [];
    private IReadOnlyList<IReadOnlyList<NavNode>> _groupSections = [];
    private IReadOnlyList<NavNode> _drawerItems = [];

    private bool DrawerMiniMode => ResponsiveState.IsSmallUp;
    private DrawerMode DrawerMode =>
        ResponsiveState.IsSmallUp ? DrawerMode.Push : DrawerMode.Overlay;

    private NavNode? ActiveTopLevelNode =>
        navigationContext.CurrentNode is { Parent.Kind: NavNodeKind.Hub } node
            ? node.Parent
            : navigationContext.CurrentNode;

    private ISvgIcon MenuIcon => ShellState.DrawerExpanded ? SvgIcon.X : SvgIcon.Menu;

    protected override void OnInitialized()
    {
        _topLevelPages = navigationTree
            .Roots.Where(node => node.Kind != NavNodeKind.Group)
            .ToList();

        _groupSections = navigationTree
            .Roots.Where(node => node.Kind == NavNodeKind.Group && node.Children.Count > 0)
            .Select(group => group.Children)
            .ToList();

        _drawerItems = [.. _topLevelPages, .. _groupSections.SelectMany(section => section)];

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

    private async Task OnItemSelectedAsync(NavNode item)
    {
        if (item.Route is not null)
        {
            navigationManager.NavigateTo(Routes.AppRelative(item.Route));

            if (!DrawerMiniMode && ShellState.DrawerExpanded && item.Children.Count == 0)
            {
                await _drawer.CollapseAsync();
            }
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

    protected override async Task OnAfterRenderAsync(bool firstRender)
    {
        if (_groupSections.Count == 0 || string.IsNullOrEmpty(_scrollableNavRef.Id))
        {
            return;
        }

        if (_initializedScrollElementId != _scrollableNavRef.Id)
        {
            _initializedScrollElementId = _scrollableNavRef.Id;
            _drawerScrollInterop ??= new DrawerScrollInterop(jsRuntime);
            await _drawerScrollInterop.InitializeAsync(_scrollWrapperRef, _scrollableNavRef);
        }
    }

    private async Task ScrollDrawerDownAsync()
    {
        if (_drawerScrollInterop is not null)
        {
            await _drawerScrollInterop.ScrollDownAsync();
        }
    }

    private string GetTooltipClass() =>
        ShellState.DrawerExpanded ? string.Empty : "tooltip-target-right";

    public async ValueTask DisposeAsync()
    {
        navigationContext.Changed -= OnNavigationChanged;

        if (_drawerScrollInterop is not null)
        {
            await _drawerScrollInterop.DisposeAsync();
        }
    }
}
