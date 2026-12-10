using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;

namespace FinalLayout.Layout;

internal sealed class DrawerScrollInterop(IJSRuntime js) : IAsyncDisposable
{
    internal const string ModulePath = "./Layout/MainLayout.razor.js";
    internal const string InitializeMethod = "initialize";
    internal const string ScrollDownMethod = "scrollDown";
    internal const string DisposeMethod = "dispose";

    private IJSObjectReference? _module;

    private async ValueTask<IJSObjectReference> GetModuleAsync() =>
        _module ??= await js.InvokeAsync<IJSObjectReference>("import", ModulePath);

    public async ValueTask InitializeAsync(ElementReference wrapper, ElementReference scrollable)
    {
        var module = await GetModuleAsync();
        await module.InvokeVoidAsync(InitializeMethod, wrapper, scrollable);
    }

    public async ValueTask ScrollDownAsync()
    {
        if (_module is not null)
        {
            await _module.InvokeVoidAsync(ScrollDownMethod);
        }
    }

    public async ValueTask DisposeAsync()
    {
        try
        {
            if (_module is not null)
            {
                await _module.InvokeVoidAsync(DisposeMethod);
                await _module.DisposeAsync();
            }
        }
        catch (JSDisconnectedException) { }
    }
}
