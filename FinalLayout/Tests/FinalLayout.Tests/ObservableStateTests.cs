using FinalLayout.State;
using Xunit;

namespace FinalLayout.Tests;

public class ObservableStateTests
{
    [Fact]
    public async Task EqualValuesDoNotNotifyAndChangesNeedNoSubscribers()
    {
        var state = new ShellState();
        await state.SetDrawerExpandedAsync(true);

        var calls = 0;
        state.Changed += () =>
        {
            calls++;
            return Task.CompletedTask;
        };

        await state.SetDrawerExpandedAsync(true);
        Assert.Equal(0, calls);

        await state.SetDrawerExpandedAsync(false);
        Assert.Equal(1, calls);
        Assert.False(state.DrawerExpanded);
    }

    [Fact]
    public async Task ValueChangesBeforeSubscribersCompleteAndSubscribersAreAwaitedInOrder()
    {
        var state = new ShellState();
        var first = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var second = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var secondStarted = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var calls = new List<int>();
        state.Changed += () =>
        {
            calls.Add(1);
            return first.Task;
        };
        state.Changed += () =>
        {
            calls.Add(2);
            secondStarted.SetResult();
            return second.Task;
        };

        var update = state.SetDrawerExpandedAsync(true);

        Assert.True(state.DrawerExpanded);
        Assert.False(update.IsCompleted);
        Assert.Equal(new[] { 1 }, calls);

        first.SetResult();
        await secondStarted.Task.WaitAsync(TimeSpan.FromSeconds(5));
        Assert.False(update.IsCompleted);
        Assert.Equal(new[] { 1, 2 }, calls);

        second.SetResult();
        await update.WaitAsync(TimeSpan.FromSeconds(5));
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task NotificationFailureKeepsValueStopsLaterSubscribersAndSameValueDoesNotRetry(bool throwSynchronously)
    {
        var state = new ShellState();
        var failure = new InvalidOperationException("Notification failed.");
        var completion = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var calls = new List<int>();
        state.Changed += () =>
        {
            calls.Add(1);
            return Task.CompletedTask;
        };
        state.Changed += () =>
        {
            calls.Add(2);
            if (throwSynchronously)
            {
                throw failure;
            }

            return completion.Task;
        };
        state.Changed += () =>
        {
            calls.Add(3);
            return Task.CompletedTask;
        };

        var update = state.SetDrawerExpandedAsync(true);
        Assert.True(state.DrawerExpanded);
        if (!throwSynchronously)
        {
            Assert.False(update.IsCompleted);
            completion.SetException(failure);
        }

        var actual = await Assert.ThrowsAsync<InvalidOperationException>(() => update);
        Assert.Same(failure, actual);
        Assert.True(state.DrawerExpanded);
        Assert.Equal(new[] { 1, 2 }, calls);

        await state.SetDrawerExpandedAsync(true);
        Assert.Equal(new[] { 1, 2 }, calls);
    }
}
