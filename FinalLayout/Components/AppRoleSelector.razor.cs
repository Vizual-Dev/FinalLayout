using FinalLayout.State;
using Microsoft.AspNetCore.Components;

namespace FinalLayout.Components;

public partial class AppRoleSelector(Lookups lookups)
{
    [CascadingParameter]
    public AppState AppState { get; set; } = default!;

    private object Icon { get; set; } = null!;

    private bool Visible =>
        lookups.UserPositions.Count > 1
        || lookups
            .UserPositions.FirstOrDefault(position => position.Id == AppState.PositionId)
            ?.Roles.Count > 1;

    protected override void OnParametersSet()
    {
        var selectedPosition = lookups.UserPositions.FirstOrDefault(position =>
            position.Id == AppState.PositionId
        );
        var selectedRole = selectedPosition?.Roles.FirstOrDefault(role =>
            role.Id == AppState.RoleId
        );

        Icon = selectedRole?.Icon ?? MySvgIcons.User;
    }
}
