using FinalLayout.Models;

namespace FinalLayout;

public class Lookups
{
    public IReadOnlyList<TextAndValue<int>> Titles { get; } =
    [
        new() { Value = 1, Text = "Miss" },
        new() { Value = 2, Text = "Mr" },
        new() { Value = 3, Text = "Mrs" },
    ];
    public IReadOnlyList<TextAndValue<int>> Sexes { get; } =
    [new() { Value = 1, Text = "Male" }, new() { Value = 2, Text = "Female" }];

    public IReadOnlyList<TextAndValue<int>> Genders { get; } =
    [
        new() { Value = 1, Text = "Male" },
        new() { Value = 2, Text = "Female" },
        new() { Value = 3, Text = "X" },
    ];

    public IReadOnlyList<TextAndValue<int>> Pronouns { get; } =
    [new() { Value = 1, Text = "He / Him" }, new() { Value = 2, Text = "She / Her" }];

    public IReadOnlyList<TextAndValue<int>> EntryPoints { get; } =
    [
        new() { Value = 1, Text = "Group" },
        new() { Value = 2, Text = "Group / Vizual" },
        new() { Value = 3, Text = "Group / Vizual / Stoke" },
    ];

    public IReadOnlyList<TextAndValue<int>> PositionTypes { get; } =
    [
        new() { Value = 1, Text = "Agency" },
        new() { Value = 2, Text = "Agency Manager" },
        new() { Value = 3, Text = "Contractor" },
        new() { Value = 4, Text = "Permanent" },
        new() { Value = 5, Text = "Temporary" },
    ];

    public IReadOnlyList<TextAndValue<int>> Agencies { get; } =
    [new() { Value = 1, Text = "WeRecruit" }, new() { Value = 2, Text = "Best Hire" }];

    public IReadOnlyList<TextAndValue<Guid>> Positions { get; } =
    [
        new() { Value = Guid.NewGuid(), Text = "Group Superuser" },
        new() { Value = Guid.NewGuid(), Text = "Red Team Shift Manager" },
        new() { Value = Guid.NewGuid(), Text = "Green Team Shift Manager" },
    ];

    public IReadOnlyList<TextAndValue<int>> PayrollTypes { get; } =
    [
        new() { Value = 1, Text = "Hourly" },
        new() { Value = 2, Text = "Salary" },
        new() { Value = 3, Text = "Weekly" },
    ];

    public IReadOnlyList<TextAndValue<int>> Relationships { get; } =
    [
        new() { Value = 1, Text = "Parent" },
        new() { Value = 2, Text = "Sibling" },
        new() { Value = 3, Text = "Spouse" },
    ];

    public IReadOnlyList<UserPosition> UserPositions { get; } =
    [
        new()
        {
            Id = "1",
            Name = "Cleaner",
            Icon = MySvgIcons.ForkKnife,
            Roles =
            [
                new UserRole()
                {
                    Id = "1",
                    Name = "Employee",
                    Icon = MySvgIcons.User,
                },
                new UserRole()
                {
                    Id = "2",
                    Name = "Line Manager",
                    Icon = MySvgIcons.UserClock,
                },
            ],
        },
        new()
        {
            Id = "2",
            Name = "Receptionist",
            Icon = MySvgIcons.MugSaucer,
            Roles =
            [
                new UserRole()
                {
                    Id = "3",
                    Name = "Employee",
                    Icon = MySvgIcons.User,
                },
                new UserRole()
                {
                    Id = "4",
                    Name = "Superuser",
                    Icon = MySvgIcons.UserShield,
                },
                new UserRole()
                {
                    Id = "5",
                    Name = "System Administaror",
                    Icon = MySvgIcons.UserGear,
                },
                new UserRole()
                {
                    Id = "6",
                    Name = "Line Manager",
                    Icon = MySvgIcons.UserClock,
                },
                new UserRole()
                {
                    Id = "7",
                    Name = "Process Manager",
                    Icon = MySvgIcons.UserTag,
                },
                new UserRole()
                {
                    Id = "8",
                    Name = "Reporter",
                    Icon = MySvgIcons.ChartUser,
                },
            ],
        },
    ];
}
