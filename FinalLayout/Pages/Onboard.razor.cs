using FinalLayout.Navigation;

namespace FinalLayout.Pages;

public partial class Onboard(NavigationTree navigationTree)
{
    private NavNode _node = default!;

    protected override void OnInitialized()
    {
        _node = navigationTree.Find(NavKeys.People.Onboard);
    }
}
