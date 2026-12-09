namespace FinalLayout.Theme;

public sealed record ThemeSwatch(string Id, string Name)
{
    public string Url =>
        $"https://unpkg.com/@progress/kendo-theme-material"
        + $"@{ThemeCatalog.Version}/dist/material-{Id}.css";
}
