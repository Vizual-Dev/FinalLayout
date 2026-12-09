using FinalLayout.Navigation;

namespace FinalLayout.Pages;

public partial class MyPeople(NavigationTree navigationTree)
{
    private NavNode _node = default!;

    protected override void OnInitialized()
    {
        _node = navigationTree.Find(NavKeys.People.MyPeople);
    }
}
