using FinalLayout.Navigation;
using Microsoft.AspNetCore.Components;
using Xunit;

namespace FinalLayout.Tests;

public class NavigationContextTests
{
    [Theory]
    [InlineData("https://example.com/", "https://example.com/")]
    [InlineData("https://example.com/FinalLayout/", "https://example.com/FinalLayout/")]
    [InlineData("https://example.com/FinalLayout/", "https://example.com/FinalLayout/?view=all#top")]
    public void InitialLocationResolvesHome(string baseUri, string uri)
    {
        var tree = AppNavigation.Build();
        using var context = new NavigationContext(tree, new TestNavigationManager(baseUri, uri));

        Assert.Same(tree.Find(NavKeys.Home), context.CurrentNode);
    }

    [Theory]
    [InlineData("https://example.com/")]
    [InlineData("https://example.com/FinalLayout/")]
    public void HubAndChildLocationsResolveAndNotify(string baseUri)
    {
        var tree = AppNavigation.Build();
        var navigation = new TestNavigationManager(baseUri, baseUri + "hub/people.hub");
        using var context = new NavigationContext(tree, navigation);
        var hub = tree.Find(NavKeys.People.Hub);
        var child = tree.Find(NavKeys.People.MyPeople);
        var notifications = 0;
        context.Changed += () => notifications++;

        Assert.Same(hub, context.CurrentNode);
        Assert.Equal([hub], context.CurrentPath);

        navigation.NavigateTo("people/my-people/42?tab=details#section");

        Assert.Same(child, context.CurrentNode);
        Assert.Equal([hub, child], context.CurrentPath);
        Assert.Equal(1, notifications);

        navigation.NavigateTo("unknown");

        Assert.Null(context.CurrentNode);
        Assert.Empty(context.CurrentPath);
        Assert.Equal(2, notifications);
    }

    private sealed class TestNavigationManager : NavigationManager
    {
        public TestNavigationManager(string baseUri, string uri) => Initialize(baseUri, uri);

        protected override void NavigateToCore(string uri, bool forceLoad)
        {
            Uri = ToAbsoluteUri(uri).AbsoluteUri;
            NotifyLocationChanged(isInterceptedLink: false);
        }
    }
}
