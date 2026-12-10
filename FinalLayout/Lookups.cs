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
}
