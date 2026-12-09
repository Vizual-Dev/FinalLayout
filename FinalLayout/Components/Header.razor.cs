using Microsoft.AspNetCore.Components;

namespace FinalLayout.Components;

public partial class Header
{
    [EditorRequired, Parameter]
    public string Text { get; set; } = string.Empty;

    [Parameter]
    public string? Description { get; set; }
}
