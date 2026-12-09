using Microsoft.AspNetCore.Components;

namespace FinalLayout.Components;

public partial class AppToolbar
{
    [Parameter]
    public RenderFragment? ChildContent { get; set; }
}
