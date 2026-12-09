using System.ComponentModel;
using Microsoft.AspNetCore.Components;

namespace FinalLayout.Extensions;

internal static class ServiceCollectionExtensions
{
    public static IServiceCollection AddObservableState<TState>(this IServiceCollection services)
        where TState : class, INotifyPropertyChanged
    {
        services.AddSingleton<TState>();

        services.AddCascadingValue<TState>(sp => new ObservableStateValueSource<TState>(
            sp.GetRequiredService<TState>()
        ));

        return services;
    }

    private sealed class ObservableStateValueSource<TState>
        : CascadingValueSource<TState>,
            IDisposable
        where TState : class, INotifyPropertyChanged
    {
        private readonly TState _state;

        public ObservableStateValueSource(TState state)
            : base(state, isFixed: false)
        {
            _state = state;
            _state.PropertyChanged += HandlePropertyChanged;
        }

        private void HandlePropertyChanged(object? sender, PropertyChangedEventArgs args) =>
            _ = NotifyChangedAsync();

        public void Dispose() => _state.PropertyChanged -= HandlePropertyChanged;
    }
}
