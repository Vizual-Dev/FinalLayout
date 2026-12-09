namespace FinalLayout.State;

internal class ShellState : ObservableState
{
    private bool _drawerExpanded;

    public bool DrawerExpanded => _drawerExpanded;

    public Task SetDrawerExpandedAsync(bool value) => SetValueAsync(ref _drawerExpanded, value);

    public Task ToggleExpandedAsync() => SetValueAsync(ref _drawerExpanded, !_drawerExpanded);
}
