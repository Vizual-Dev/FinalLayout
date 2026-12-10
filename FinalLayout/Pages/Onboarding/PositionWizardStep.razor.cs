using FinalLayout.State;
using Microsoft.AspNetCore.Components;

namespace FinalLayout.Pages.Onboarding;

public partial class PositionWizardStep
{
    private const string EntryPointGroupClass = "entry-point-group";
    private const string PositionGroupClass = "position-group";
    private const string DatesGroupClass = "dates-group";

    private static readonly IReadOnlyDictionary<string, int> GroupColumns = new Dictionary<
        string,
        int
    >(StringComparer.Ordinal)
    {
        [EntryPointGroupClass] = 1,
        [PositionGroupClass] = 1,
        [DatesGroupClass] = 2,
    };

    [EditorRequired, Parameter]
    public OnboardPersonCommand Input { get; set; }

    [CascadingParameter]
    public ResponsiveState ResponsiveState { get; set; } = default!;

    private int Columns => ResponsiveState.IsLargeUp ? 2 : 1;
    private string FormSize => ResponsiveState.FormSize;
}
