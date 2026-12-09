using FinalLayout.Models;
using FinalLayout.State;
using Microsoft.AspNetCore.Components;
using Telerik.Blazor.Components;
using Telerik.SvgIcons;

namespace FinalLayout.Layout;

public partial class MainLayout(NavigationManager navigationManager)
{
    [CascadingParameter]
    private ShellState ShellState { get; set; } = default!;

    [CascadingParameter]
    private ResponsiveState ResponsiveState { get; set; } = default!;

    private TelerikDrawer<DrawerItem> _drawer = default!;

    public IEnumerable<DrawerItem> Data { get; set; } = [];
    public DrawerItem SelectedItem { get; set; } = null!;
    public DrawerItem? SelectedSubItem { get; set; }

    private bool DrawerMiniMode => ResponsiveState.IsSmallUp;
    private DrawerMode DrawerMode =>
        ResponsiveState.IsSmallUp ? DrawerMode.Push : DrawerMode.Overlay;
    private string DrawerButtonContainerClass =>
        ShellState.DrawerExpanded ? "k-text-right" : "k-text-center";

    protected override void OnInitialized()
    {
        Data =
        [
            new DrawerItem
            {
                Id = "home",
                Text = "Home",
                Icon = SvgIcon.Home,
                Url = "/",
            },
            new DrawerItem { Separator = true },
            new DrawerItem
            {
                Id = "qr-code",
                Text = "QR Code",
                Icon = SvgIcon.QrCode,
                Url = "/",
            },
            new DrawerItem
            {
                Id = "settings",
                Text = "Settings",
                Icon = SvgIcon.Gear,
            },
        ];

        SelectedItem = Data.First();
    }

    private async Task ToggleDrawerAsync()
    {
        await _drawer.ToggleAsync();
    }

    private void OnItemSelected(DrawerItem item, bool isSubItem)
    {
        //if (DemoSettings.UseDashboard && AppState.DrawerExpanded && (isSubItem || (!isSubItem && !item.Items.Any())))
        //{
        //    AppState.DrawerExpanded = false;
        //}
        //else if (DemoSettings.UseDashboard && !AppState.DrawerExpanded && !isSubItem && item.Items.Any())
        //{
        //    AppState.DrawerExpanded = true;
        //}

        if (isSubItem)
        {
            SelectedSubItem = item;
        }
        else
        {
            SelectedItem = item;
            SelectedSubItem = null;
        }

        if (item.Url is not null)
        {
            //NavigationManager.NavigateTo(Routes.AppRelative(item.Url));
            navigationManager.NavigateTo(item.Url);
        }
    }

    private string GetSelectedItemClass(DrawerItem item)
    {
        if (SelectedItem == null)
        {
            return string.Empty;
        }

        if (ShellState.DrawerExpanded && SelectedSubItem == item)
        {
            return "k-selected";
        }

        if (SelectedItem == item && (!ShellState.DrawerExpanded || SelectedSubItem is null))
        {
            return "k-selected";
        }

        return string.Empty;
    }
}
