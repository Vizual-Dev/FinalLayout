namespace FinalLayout.State;

public class AppState : ObservableState
{
    public string PositionId
    {
        get;
        set => SetValue(ref field, value);
    } = "1";

    public string RoleId
    {
        get;
        set => SetValue(ref field, value);
    } = "1";
}
