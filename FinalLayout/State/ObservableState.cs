namespace FinalLayout.State;

internal abstract class ObservableState
{
    public event Func<Task>? Changed;

    protected async Task NotifyChangedAsync()
    {
        var handlers = Changed;
        if (handlers is null)
        {
            return;
        }

        foreach (Func<Task> handler in handlers.GetInvocationList())
        {
            await handler();
        }
    }

    /// <summary>
    /// Changes the value before notifying subscribers in registration order.
    /// </summary>
    /// <remarks>
    /// The first notification failure propagates without rolling back the value;
    /// later subscribers are skipped. Equal values do not notify, even after failure.
    /// Completion means notification callbacks finished, not that rendering finished.
    /// Blazor handles component lifecycle and rendering errors separately.
    /// Overlapping updates can interleave; callers should await each update.
    /// </remarks>
    protected Task SetValueAsync<T>(ref T field, T value)
    {
        if (EqualityComparer<T>.Default.Equals(field, value))
        {
            return Task.CompletedTask;
        }

        field = value;
        return NotifyChangedAsync();
    }
}
