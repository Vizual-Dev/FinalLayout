using FinalLayout.Models;
using FinalLayout.State;
using Microsoft.AspNetCore.Components;

namespace FinalLayout.Components;

public partial class RoleSelector(Lookups lookups)
{
    [Parameter]
    public bool ShowDivider { get; set; }

    [Parameter]
    public string? Class { get; set; }

    [CascadingParameter]
    public AppState AppState { get; set; } = default!;

    private IReadOnlyList<UserPosition> Positions => lookups.UserPositions;

    private UserPosition? SelectedPosition { get; set; }

    private string? PositionsClass => ShowDivider ? "positions" : null;

    protected override void OnInitialized()
    {
        SelectedPosition = Positions.FirstOrDefault(position => position.Id == AppState.PositionId)
            ?? throw new Exception("Invalid position id");

        if (!SelectedPosition.Roles.Any(role => role.Id == AppState.RoleId))
        {
            throw new Exception("Invalid role id");
        }
    }

    private void OnPositionChanged(string positionId)
    {
        SelectedPosition = Positions.FirstOrDefault(position => position.Id == positionId)
            ?? throw new Exception("Invalid position id");

        AppState.PositionId = positionId;
        AppState.RoleId = SelectedPosition.Roles[0].Id;
    }
}
