using FinalLayout.Navigation;
using FinalLayout.State;
using Microsoft.AspNetCore.Components;

namespace FinalLayout.Pages.Onboarding;

public partial class Onboard(NavigationTree navigationTree)
{
    [CascadingParameter]
    public ResponsiveState ResponsiveState { get; set; } = default!;

    private NavNode _node = default!;

    private readonly OnboardPersonCommand _input = new()
    {
        FirstName = "",
        Surname = "",
        Email = "",
        OrganisationStructureId = 0,
        PositionId = Guid.Empty,
        PositionTypeId = 4,
        PositionStartDate = DateTime.Today,
        EmploymentStartDate = DateTime.Today,
        PayrollId = 1,
    };

    protected override void OnInitialized()
    {
        _node = navigationTree.Find(NavKeys.People.Onboard);
    }
}
