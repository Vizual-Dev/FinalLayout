using FinalLayout.State;
using Microsoft.AspNetCore.Components;

namespace FinalLayout.Pages.Onboarding;

public partial class WhoWizardStep
{
    [EditorRequired, Parameter]
    public OnboardPersonCommand Input { get; set; }

    [CascadingParameter]
    public ResponsiveState ResponsiveState { get; set; } = default!;

    private int Columns => ResponsiveState.IsLargeUp ? 2 : 1;
    private string FormSize => ResponsiveState.FormSize;
}
