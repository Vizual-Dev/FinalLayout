namespace FinalLayout.State;

public class AppState : ObservableState
{
    public string SelectedRole
    {
        get;
        set => SetValue(ref field, value);
    } = "1";

    public int NumberOfRoles
    {
        get;
        set => SetValue(ref field, value);
    } = 3;
}
