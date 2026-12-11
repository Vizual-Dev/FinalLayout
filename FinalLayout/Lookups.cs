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

    public IReadOnlyList<SegmentItem> Roles { get; } =
    [
        new()
        {
            Value = "1",
            Title = "Employee",
            Icon = MySvgIcons.User,
        },
        new()
        {
            Value = "2",
            Title = "Superuser",
            Icon = MySvgIcons.UserShield,
        },
        new()
        {
            Value = "3",
            Title = "System Administaror",
            Icon = MySvgIcons.UserGear,
        },
        new()
        {
            Value = "4",
            Title = "Line Manager",
            Icon = MySvgIcons.UserClock,
        },
        new()
        {
            Value = "5",
            Title = "Process Manager",
            Icon = MySvgIcons.UserTag,
        },
        new()
        {
            Value = "6",
            Title = "Reporter",
            Icon = MySvgIcons.ChartUser,
        },
    ];
}
