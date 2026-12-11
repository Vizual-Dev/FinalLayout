using FinalLayout.State;
using Microsoft.AspNetCore.Components;

namespace FinalLayout.Components;

public partial class RoleSelector
{
    [CascadingParameter]
    private AppState AppState { get; set; } = default!;

    [Parameter]
    public string? Class { get; set; }
}
