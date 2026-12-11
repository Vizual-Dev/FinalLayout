namespace FinalLayout.Models;

public class UserPosition
{
    public required string Id { get; set; }
    public required string Name { get; set; }
    public required object Icon { get; set; }
    public IReadOnlyList<UserRole> Roles { get; set; } = [];
}
