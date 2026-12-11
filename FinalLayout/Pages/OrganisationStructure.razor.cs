using FinalLayout.Navigation;
using Microsoft.AspNetCore.Components;

namespace FinalLayout.Pages;

public partial class OrganisationStructure(
    NavigationTree navigationTree,
    NavigationManager navigationManager
)
{
    private NavNode _node = default!;

    private string Url => navigationManager.BaseUri;

    protected override void OnInitialized()
    {
        _node = navigationTree.Find(NavKeys.People.OrganisationStructure);
    }
}
