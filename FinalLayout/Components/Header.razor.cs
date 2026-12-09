using FinalLayout.Models;
using Microsoft.AspNetCore.Components;

namespace FinalLayout.Components;

public partial class Header
{
    [EditorRequired, Parameter]
    public required IEnumerable<BreadcrumbItem> Breadcrumbs { get; set; }

    [EditorRequired, Parameter]
    public string Text { get; set; }

    [Parameter]
    public string? Description { get; set; }
}
