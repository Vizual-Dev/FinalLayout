namespace FinalLayout.State;

internal class ShellState : ObservableState
{
    public bool DrawerExpanded
    {
        get;
        set => SetValue(ref field, value);
    }

    public void ToggleDrawer()
    {
        DrawerExpanded = !DrawerExpanded;
    }
}
