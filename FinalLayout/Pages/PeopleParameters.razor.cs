using FinalLayout.Navigation;

namespace FinalLayout.Pages;

public partial class PeopleParameters(NavigationTree navigationTree)
{
    private NavNode _node = default!;

    protected override void OnInitialized()
    {
        _node = navigationTree.Find(NavKeys.People.Parameters);
    }
}
