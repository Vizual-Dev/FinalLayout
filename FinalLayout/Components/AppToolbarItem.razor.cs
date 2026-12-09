using Microsoft.AspNetCore.Components;
using Telerik.Blazor.Components;
using Telerik.SvgIcons;

namespace FinalLayout.Components;

public partial class AppToolbarItem
{
    private readonly string _anchorId = $"toolbar-{Guid.NewGuid():N}";
    private TelerikPopup _popup = null!;
    private bool _isOpen;

    [Parameter]
    public string Title { get; set; } = string.Empty;

    [Parameter]
    public ISvgIcon? Icon { get; set; }

    [Parameter]
    public string PopupWidth { get; set; } = "280px";

    [Parameter]
    public RenderFragment? ButtonContent { get; set; }

    [Parameter]
    public RenderFragment<AppToolbarItem>? PopupContent { get; set; }

    private void TogglePopup()
    {
        if (_isOpen)
        {
            Close();
        }
        else
        {
            _popup.Show();
            _isOpen = true;
        }
    }

    public void Close()
    {
        _popup.Hide();
        _isOpen = false;
    }

    private void OnPopupHide()
    {
        _isOpen = false;
    }
}
