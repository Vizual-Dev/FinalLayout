using Microsoft.AspNetCore.Components;
using Telerik.SvgIcons;

namespace FinalLayout.Components.Dashboard;

public partial class StatisticWidget
{
    [Parameter, EditorRequired]
    public string Title { get; set; } = string.Empty;

    [Parameter, EditorRequired]
    public string Value { get; set; } = string.Empty;

    [Parameter]
    public string? Description { get; set; }

    [Parameter]
    public ISvgIcon? Icon { get; set; }

    [Parameter]
    public StatisticStatus Status { get; set; }

    [Parameter]
    public string? ActionText { get; set; }

    [Parameter]
    public string? ActionUrl { get; set; }

    [Parameter]
    public string? Class { get; set; }

    private bool HasAction =>
        !string.IsNullOrWhiteSpace(ActionText) && !string.IsNullOrWhiteSpace(ActionUrl);

    private string ValueColorClass =>
        Status switch
        {
            StatisticStatus.Success => "k-text-success",
            StatisticStatus.Warning => "k-text-warning",
            StatisticStatus.Error => "k-text-error",
            StatisticStatus.Info => "k-text-info",
            _ => "k-text-on-app-surface",
        };
}
