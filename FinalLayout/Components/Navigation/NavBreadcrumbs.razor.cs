using FinalLayout.Models;
using FinalLayout.Navigation;
using Microsoft.Extensions.Localization;

namespace FinalLayout.Components.Navigation;

public partial class NavBreadcrumbs(
    NavigationContext navigationContext,
    NavigationTree navigationTree,
    IStringLocalizer<NavBreadcrumbs> localizer
) : IAsyncDisposable
{
    private IReadOnlyList<BreadcrumbItem> _items = [];

    protected override void OnInitialized()
    {
        navigationContext.Changed += OnNavigationChanged;
        RebuildItems();
    }

    private async void OnNavigationChanged()
    {
        try
        {
            await InvokeAsync(() =>
            {
                RebuildItems();
                StateHasChanged();
            });
        }
        catch (Exception ex)
        {
            await DispatchExceptionAsync(ex);
        }
    }

    private void RebuildItems()
    {
        var home = navigationTree.Find(NavKeys.Home);
        var items = new List<BreadcrumbItem>
        {
            new()
            {
                Text = localizer[home.Text].Value,
                Url = Routes.AppRelative(home.Route ?? Routes.Home),
            },
        };

        foreach (var node in navigationContext.CurrentPath)
        {
            if (node.Key == NavKeys.Home)
            {
                continue;
            }

            items.Add(
                new BreadcrumbItem
                {
                    Text = localizer[node.Text].Value,
                    Url = Routes.AppRelative(node.Route ?? string.Empty),
                }
            );
        }

        _items = items;
    }

    public ValueTask DisposeAsync()
    {
        navigationContext.Changed -= OnNavigationChanged;
        return ValueTask.CompletedTask;
    }
}
