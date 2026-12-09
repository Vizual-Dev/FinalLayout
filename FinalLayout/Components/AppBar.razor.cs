using FinalLayout.State;
using Microsoft.AspNetCore.Components;

namespace FinalLayout.Components;

public partial class AppBar
{
    [Parameter]
    public RenderFragment? DrawerButton { get; set; }

    [CascadingParameter]
    private ResponsiveState ResponsiveState { get; set; } = default!;
}
