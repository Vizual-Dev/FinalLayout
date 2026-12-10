using Microsoft.AspNetCore.Components;
using Telerik.Blazor.Components;

namespace FinalLayout.Components.Forms;

public partial class VizualFormGroupItemsTemplate
{
    [EditorRequired, Parameter]
    public IReadOnlyList<IFormItemBase> Items { get; set; } = Array.Empty<IFormItemBase>();
}
