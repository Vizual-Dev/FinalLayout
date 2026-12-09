using System.Reflection;
using Bunit;
using FinalLayout.Extensions;
using FinalLayout.State;
using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace FinalLayout.Tests;

public class CascadingStateTests
{
    [Fact]
    public async Task AwaitedUpdatesAndAsyncBindingNotifyOtherCascadingConsumers()
    {
        await using var context = new BunitContext();
        context.Services.AddObservableState<ShellState>();
        var state = context.Services.GetRequiredService<ShellState>();
        var writer = context.Render<DrawerBinding>();
        var reader = context.Render<DrawerBinding>();

        await state.SetDrawerExpandedAsync(true);
        reader.WaitForAssertion(() => Assert.Equal("True", reader.Find("span").TextContent));
        writer.WaitForAssertion(() => Assert.True(writer.Find("input").HasAttribute("checked")));

        await writer.Find("input").ChangeAsync(new ChangeEventArgs { Value = false });

        Assert.False(state.DrawerExpanded);
        reader.WaitForAssertion(() => Assert.Equal("False", reader.Find("span").TextContent));
    }

    [Fact]
    public async Task AsyncBindingAwaitsNotificationCallbacks()
    {
        await using var context = new BunitContext();
        context.Services.AddObservableState<ShellState>();
        var state = context.Services.GetRequiredService<ShellState>();
        var writer = context.Render<DrawerBinding>();
        var completion = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var started = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        Func<Task> handler = () =>
        {
            started.SetResult();
            return completion.Task;
        };
        state.Changed += handler;
        try
        {
            var change = writer.Find("input").ChangeAsync(new ChangeEventArgs { Value = true });
            await started.Task.WaitAsync(TimeSpan.FromSeconds(5));

            Assert.True(state.DrawerExpanded);
            Assert.False(change.IsCompleted);

            completion.SetResult();
            await change.WaitAsync(TimeSpan.FromSeconds(5));
        }
        finally
        {
            state.Changed -= handler;
            completion.TrySetResult();
        }
    }

    [Fact]
    public async Task DisposingOwningServicesDetachesCascadingSourceHandler()
    {
        await using var context = new BunitContext();
        context.Services.AddObservableState<ShellState>();
        var state = context.Services.GetRequiredService<ShellState>();
        context.Render<DrawerBinding>();
        var changed = typeof(ObservableState).GetField("Changed", BindingFlags.Instance | BindingFlags.NonPublic)!;

        Assert.Single(((Delegate)changed.GetValue(state)!).GetInvocationList());

        await context.DisposeAsync();

        Assert.Null(changed.GetValue(state));
        await state.SetDrawerExpandedAsync(true);
    }
}
