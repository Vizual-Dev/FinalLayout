using Telerik.SvgIcons;

namespace FinalLayout.Models;

public class DrawerItem
{
    public string? Id { get; set; }
    public string? Text { get; set; }
    public ISvgIcon? Icon { get; set; }
    public string? Url { get; set; }

    public bool Separator { get; set; }

    public IEnumerable<DrawerItem> Items { get; set; } = [];
}
