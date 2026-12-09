using Microsoft.JSInterop;

namespace FinalLayout.Theme;

public sealed class ThemeService(IJSRuntime jsRuntime)
{
    private readonly SemaphoreSlim _lock = new(1, 1);

    public ThemeSwatch CurrentTheme { get; private set; } = ThemeCatalog.Default;

    public event Action? Changed;

    public async Task SetThemeAsync(string themeId)
    {
        await _lock.WaitAsync();

        try
        {
            if (CurrentTheme.Id == themeId)
            {
                return;
            }

            var theme = ThemeCatalog.GetById(themeId);

            await jsRuntime.InvokeVoidAsync("themeManager.setTheme", theme.Url);

            CurrentTheme = theme;
        }
        finally
        {
            _lock.Release();
        }

        Changed?.Invoke();
    }

    public Task ResetAsync()
    {
        return SetThemeAsync(ThemeCatalog.Default.Id);
    }
}
