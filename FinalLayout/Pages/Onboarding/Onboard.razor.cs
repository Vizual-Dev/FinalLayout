using FinalLayout.Navigation;
using FinalLayout.State;
using Microsoft.AspNetCore.Components;
using Telerik.Blazor.Components;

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

    private int WizardStep { get; set; }

    protected override void OnInitialized()
    {
        _node = navigationTree.Find(NavKeys.People.Onboard);
    }

    private void NextClick(int currentStepIndex)
    {
        var args = new WizardStepChangeEventArgs()
        {
            IsCancelled = false,
            TargetIndex = currentStepIndex + 1,
        };

        OnStepChange(args);

        if (!args.IsCancelled)
        {
            WizardStep = currentStepIndex + 1;
        }
    }

    private async Task PreviousClick(int newStepIndex)
    {
        WizardStep = newStepIndex - 1;
    }

    private async Task DoneClick()
    {
        OnWizardFinish();
    }

    public void OnStepChange(WizardStepChangeEventArgs args)
    {
        //args.IsCancelled = !(AppState.FormRef?.IsValid() ?? true);
    }

    private void OnWizardFinish() { }
}
