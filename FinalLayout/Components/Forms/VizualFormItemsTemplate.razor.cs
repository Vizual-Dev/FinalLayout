using Microsoft.AspNetCore.Components;
using Telerik.Blazor.Components;

namespace FinalLayout.Components.Forms;

public partial class VizualFormItemsTemplate
{
    [EditorRequired, Parameter]
    public FormItemsTemplateContext FormContext { get; set; } = default!;

    [Parameter]
    public int FormColumns { get; set; } = 1;
}
