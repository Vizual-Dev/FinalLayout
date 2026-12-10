using System.Runtime.InteropServices.JavaScript;
using FinalLayout.Theme;
using Microsoft.AspNetCore.Components;
using Telerik.Blazor;

namespace FinalLayout.Components;

public partial class ThemeSelector(ThemeService themeService) : IAsyncDisposable
{
    [Parameter]
    public bool Enabled { get; set; } = true;

    [Parameter]
    public string FillMode { get; set; } = ThemeConstants.DropDownList.FillMode.Solid;

    private bool _isLoading;
    private string? _error;

    protected override void OnInitialized()
    {
        themeService.Changed += StateHasChanged;
    }

    private async Task OnThemeChangedAsync(string themeId)
    {
        //if (!Enabled || _isLoading)
        //    return;

        //_isLoading = true;
        //_error = null;

        try
        {
            //await LoadingChanged.InvokeAsync(true);
            await themeService.SetThemeAsync(themeId);
        }
        catch (JSException)
        {
            _error = "Unable to load the selected theme.";
        }
        catch (Exception ex)
        {
            _error = $"An unexpected error occurred: {ex.Message}";
        }
        finally
        {
            _isLoading = false;
            //await LoadingChanged.InvokeAsync(false);
        }
    }

    public ValueTask DisposeAsync()
    {
        themeService.Changed -= StateHasChanged;
        return ValueTask.CompletedTask;
    }
}
