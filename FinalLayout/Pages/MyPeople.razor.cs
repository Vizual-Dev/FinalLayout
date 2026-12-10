using FinalLayout.Navigation;
using FinalLayout.State;
using Microsoft.AspNetCore.Components;

namespace FinalLayout.Pages;

public partial class MyPeople(NavigationTree navigationTree, NavigationManager navigationManager)
{
    [CascadingParameter]
    public ResponsiveState ResponsiveState { get; set; } = default!;

    private NavNode _node = default!;

    private IEnumerable<PersonListItem> GridData { get; set; } = [];

    private bool IsLargeScreen => ResponsiveState.IsLargeUp;

    protected override void OnInitialized()
    {
        _node = navigationTree.Find(NavKeys.People.MyPeople);

        GridData =
        [
            new()
            {
                Id = 1,
                FirstName = "Paul",
                Surname = "Newman",
                Email = "pnewman@vizualms.co.uk",
            },
            new()
            {
                Id = 1,
                FirstName = "Patrick",
                Surname = "Williamson",
                Email = "pwilliamson@vizualms.co.uk",
            },
            new()
            {
                Id = 1,
                FirstName = "Zillen",
                Surname = "Wong",
                Email = "zwong@vizualms.co.uk",
            },
            new()
            {
                Id = 1,
                FirstName = "Karen",
                Surname = "Parker",
                Email = "kparker@vizualms.co.uk",
            },
            new()
            {
                Id = 1,
                FirstName = "Travis",
                Surname = "Townley",
                Email = "ttownley@vizualms.co.uk",
            },
            new()
            {
                Id = 1,
                FirstName = "Alan",
                Surname = "Evans",
                Email = "aevans@vizualms.co.uk",
            },
        ];
    }

    private void OnClickOnboard()
    {
        navigationManager.NavigateTo(Routes.AppRelative(Routes.Onboard));
    }

    private sealed class PersonListItem
    {
        public required int Id { get; set; }
        public required string FirstName { get; set; }
        public required string Surname { get; set; }
        public required string Email { get; set; }
    }
}
