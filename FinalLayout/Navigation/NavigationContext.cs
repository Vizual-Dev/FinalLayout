using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Routing;

namespace FinalLayout.Navigation;

public sealed class NavigationContext : IDisposable
{
    private readonly NavigationTree _tree;
    private readonly NavigationManager _navigationManager;

    public NavNode? CurrentNode { get; private set; }
    public IReadOnlyList<NavNode> CurrentPath { get; private set; } = [];

    public event Action? Changed;

    public NavigationContext(NavigationTree tree, NavigationManager navigationManager)
    {
        _tree = tree;
        _navigationManager = navigationManager;
        _navigationManager.LocationChanged += OnLocationChanged;
        Update(_navigationManager.Uri);
    }

    private void OnLocationChanged(object? sender, LocationChangedEventArgs e)
    {
        Update(e.Location);
        Changed?.Invoke();
    }

    private void Update(string uri)
    {
        var relativeUri = _navigationManager.ToBaseRelativePath(uri);
        CurrentNode = _tree.FindByUrl(relativeUri.Length == 0 ? Routes.Home : relativeUri);
        CurrentPath = CurrentNode is not null ? _tree.PathTo(CurrentNode) : [];
    }

    public void Dispose()
    {
        _navigationManager.LocationChanged -= OnLocationChanged;
    }
}
