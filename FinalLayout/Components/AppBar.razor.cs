using FinalLayout.State;
using Microsoft.AspNetCore.Components;

namespace FinalLayout.Components;

public partial class AppBar
{
    [CascadingParameter]
    private ShellState ShellState { get; set; } = default!;

    [CascadingParameter]
    private ResponsiveState ResponsiveState { get; set; } = default!;
}
