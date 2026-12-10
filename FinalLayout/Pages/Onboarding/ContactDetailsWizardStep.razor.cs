using FinalLayout.State;
using Microsoft.AspNetCore.Components;

namespace FinalLayout.Pages.Onboarding;

public partial class ContactDetailsWizardStep
{
    private const string AddressGroupClass = "contact-address-group";
    private const string PersonalGroupClass = "contact-personal-group";
    private const string WorkGroupClass = "contact-work-group";

    private static readonly IReadOnlyDictionary<string, int> GroupColumns = new Dictionary<string, int>(StringComparer.Ordinal)
    {
        [AddressGroupClass] = 1,
        [PersonalGroupClass] = 2,
        [WorkGroupClass] = 2,
    };

    [EditorRequired, Parameter]
    public OnboardPersonCommand Input { get; set; }

    [CascadingParameter]
    public ResponsiveState ResponsiveState { get; set; } = default!;

    private int Columns => ResponsiveState.IsLargeUp ? 2 : 1;
    private string FormSize => ResponsiveState.FormSize;
}
