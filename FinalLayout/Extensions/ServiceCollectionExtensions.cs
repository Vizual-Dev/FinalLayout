using FinalLayout.State;
using Microsoft.AspNetCore.Components;

namespace FinalLayout.Extensions;

internal static class ServiceCollectionExtensions
{
    public static IServiceCollection AddObservableState<TState>(this IServiceCollection services)
        where TState : ObservableState
    {
        services.AddSingleton<TState>();

        services.AddCascadingValue<TState>(sp =>
            new ObservableStateValueSource<TState>(sp.GetRequiredService<TState>()));

        return services;
    }

    private sealed class ObservableStateValueSource<TState> : CascadingValueSource<TState>, IDisposable
        where TState : ObservableState
    {
        private readonly TState _state;

        public ObservableStateValueSource(TState state) : base(state, isFixed: false)
        {
            _state = state;
            _state.Changed += HandleChangedAsync;
        }

        private Task HandleChangedAsync() => NotifyChangedAsync();

        public void Dispose() => _state.Changed -= HandleChangedAsync;
    }
}
