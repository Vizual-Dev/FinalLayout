using Microsoft.AspNetCore.Components;
using Telerik.Blazor;

namespace FinalLayout.Components;

public partial class AppUserProfile
{
    [Parameter]
    public string ThemeColor { get; set; } = ThemeConstants.Avatar.ThemeColor.Primary;
}
