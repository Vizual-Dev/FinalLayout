using FinalLayout.State;
using Xunit;

namespace FinalLayout.Tests;

public class ObservableStateTests
{
    [Fact]
    public void ChangesNotifyAfterAssignmentAndEqualValuesDoNotNotify()
    {
        var state = new ShellState { DrawerExpanded = true };
        var notifications = new List<(object? Sender, string? Property, bool Value)>();
        state.PropertyChanged += (sender, args) =>
            notifications.Add((sender, args.PropertyName, state.DrawerExpanded));

        state.DrawerExpanded = true;
        Assert.Empty(notifications);

        state.DrawerExpanded = false;
        var notification = Assert.Single(notifications);
        Assert.Same(state, notification.Sender);
        Assert.Equal(nameof(ShellState.DrawerExpanded), notification.Property);
        Assert.False(notification.Value);
    }

    [Fact]
    public void ResponsivePropertiesNotifyTheirNamesAndUpdateDerivedBreakpoints()
    {
        var state = new ResponsiveState();
        var notifications = new List<string?>();
        state.PropertyChanged += (_, args) => notifications.Add(args.PropertyName);

        Assert.True(state.IsExtraSmall);
        state.IsSmallUp = true;
        Assert.True(state.IsSmall);
        state.IsMediumUp = true;
        Assert.True(state.IsMedium);
        state.IsLargeUp = true;
        Assert.True(state.IsLarge);
        state.IsExtraLargeUp = true;
        Assert.True(state.IsExtraLarge);
        state.IsExtraExtraLargeUp = true;
        Assert.True(state.IsExtraExtraLarge);
        state.IsExtraExtraLargeUp = true;

        Assert.Equal(
            [
                nameof(ResponsiveState.IsSmallUp),
                nameof(ResponsiveState.IsMediumUp),
                nameof(ResponsiveState.IsLargeUp),
                nameof(ResponsiveState.IsExtraLargeUp),
                nameof(ResponsiveState.IsExtraExtraLargeUp),
            ],
            notifications);
    }
}
