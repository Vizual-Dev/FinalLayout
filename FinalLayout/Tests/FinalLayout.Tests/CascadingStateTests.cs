using System.Reflection;
using Bunit;
using Bunit.TestDoubles;
using FinalLayout.Components;
using FinalLayout.Extensions;
using FinalLayout.Layout;
using FinalLayout.State;
using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.DependencyInjection;
using Telerik.Blazor.Components;
using Xunit;

namespace FinalLayout.Tests;

public class CascadingStateTests
{
    [Fact]
    public async Task PropertyUpdatesAndBindingNotifyOtherCascadingConsumers()
    {
        await using var context = new BunitContext();
        context.Services.AddObservableState<ShellState>();
        var state = context.Services.GetRequiredService<ShellState>();
        var writer = context.Render<DrawerBinding>();
        var reader = context.Render<DrawerBinding>();

        state.DrawerExpanded = true;
        reader.WaitForAssertion(() => Assert.Equal("True", reader.Find("span").TextContent));
        writer.WaitForAssertion(() => Assert.True(writer.Find("input").HasAttribute("checked")));

        await writer.Find("input").ChangeAsync(new ChangeEventArgs { Value = false });

        Assert.False(state.DrawerExpanded);
        reader.WaitForAssertion(() => Assert.Equal("False", reader.Find("span").TextContent));
    }

    [Theory]
    [InlineData(Breakpoints.Small, nameof(ResponsiveState.IsSmallUp))]
    [InlineData(Breakpoints.Medium, nameof(ResponsiveState.IsMediumUp))]
    [InlineData(Breakpoints.Large, nameof(ResponsiveState.IsLargeUp))]
    [InlineData(Breakpoints.ExtraLarge, nameof(ResponsiveState.IsExtraLargeUp))]
    [InlineData(Breakpoints.ExtraExtraLarge, nameof(ResponsiveState.IsExtraExtraLargeUp))]
    public async Task MediaQueryCallbackUpdatesMatchingProperty(string media, string propertyName)
    {
        await using var context = new BunitContext();
        context.Services.AddObservableState<ResponsiveState>();
        context.ComponentFactories.AddStub<TelerikMediaQuery>();
        var state = context.Services.GetRequiredService<ResponsiveState>();
        var notifications = new List<string?>();
        state.PropertyChanged += (_, args) => notifications.Add(args.PropertyName);
        var provider = context.Render<ResponsiveStateProvider>();
        var query = provider.FindComponents<Stub<TelerikMediaQuery>>()
            .Single(component => component.Instance.Parameters.Get(p => p.Media) == media);
        var callback = query.Instance.Parameters.Get(p => p.OnChange);

        await provider.InvokeAsync(() => callback.InvokeAsync(true));
        Assert.True((bool)typeof(ResponsiveState).GetProperty(propertyName)!.GetValue(state)!);
        Assert.Equal([propertyName], notifications);

        await provider.InvokeAsync(() => callback.InvokeAsync(false));
        Assert.False((bool)typeof(ResponsiveState).GetProperty(propertyName)!.GetValue(state)!);
        Assert.Equal([propertyName, propertyName], notifications);
    }

    [Fact]
    public async Task DisposingOwningServicesDetachesCascadingSourceHandler()
    {
        await using var context = new BunitContext();
        context.Services.AddObservableState<ShellState>();
        var state = context.Services.GetRequiredService<ShellState>();
        context.Render<DrawerBinding>();
        var changed = typeof(ObservableState).GetField("PropertyChanged", BindingFlags.Instance | BindingFlags.NonPublic)!;

        Assert.Single(((Delegate)changed.GetValue(state)!).GetInvocationList());

        await context.DisposeAsync();

        Assert.Null(changed.GetValue(state));
        state.DrawerExpanded = true;
    }
}
