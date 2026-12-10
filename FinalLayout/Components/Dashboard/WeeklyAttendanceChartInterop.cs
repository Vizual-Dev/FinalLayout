using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;

namespace FinalLayout.Components.Dashboard;

internal sealed class WeeklyAttendanceChartInterop(IJSRuntime js) : IAsyncDisposable
{
    private const string ModulePath = "./js/weeklyAttendanceChart.js";
    private const string ObserveMethod = "observe";
    private const string DisposeMethod = "dispose";

    private IJSObjectReference? _module;
    private IJSObjectReference? _observer;

    public async Task InitializeAsync(
        ElementReference container,
        DotNetObjectReference<WeeklyAttendanceWidget> dotNetRef
    )
    {
        _module = await js.InvokeAsync<IJSObjectReference>("import", ModulePath);
        _observer = await _module.InvokeAsync<IJSObjectReference>(
            ObserveMethod,
            container,
            dotNetRef
        );
    }

    public async ValueTask DisposeAsync()
    {
        try
        {
            if (_observer is not null)
            {
                try
                {
                    await _observer.InvokeVoidAsync(DisposeMethod);
                }
                finally
                {
                    await _observer.DisposeAsync();
                }
            }
        }
        catch (JSDisconnectedException) { }
        finally
        {
            if (_module is not null)
            {
                try
                {
                    await _module.DisposeAsync();
                }
                catch (JSDisconnectedException) { }
            }
        }
    }
}
