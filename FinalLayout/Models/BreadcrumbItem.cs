using Telerik.SvgIcons;

namespace FinalLayout.Models;

public class BreadcrumbItem
{
    public string Text { get; set; } = string.Empty;
    public ISvgIcon? Icon { get; set; }
    public string Url { get; set; } = string.Empty;
}
