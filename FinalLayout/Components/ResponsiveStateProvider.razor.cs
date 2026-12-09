using FinalLayout.State;
using Microsoft.AspNetCore.Components;

namespace FinalLayout.Components;

public partial class ResponsiveStateProvider
{
    [CascadingParameter]
    private ResponsiveState ResponsiveState { get; set; } = default!;
}
