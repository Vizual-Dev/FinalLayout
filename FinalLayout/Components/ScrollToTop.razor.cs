using Microsoft.JSInterop;

namespace FinalLayout.Components;

public partial class ScrollToTop(IJSRuntime js) : IAsyncDisposable
{
    private IJSObjectReference? _module;

    protected override async Task OnAfterRenderAsync(bool firstRender)
    {
        if (firstRender)
        {
            _module = await js.InvokeAsync<IJSObjectReference>(
                "import",
                "./Components/ScrollToTop.razor.js"
            );

            if (_module is null)
                return;

            await _module.InvokeVoidAsync("init");
        }
    }

    ValueTask IAsyncDisposable.DisposeAsync()
    {
        return _module?.DisposeAsync() ?? ValueTask.CompletedTask;
    }
}
