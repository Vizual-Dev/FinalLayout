namespace FinalLayout.Theme;

public static class ThemeCatalog
{
    public const string Version = "14.9.0";

    public static IReadOnlyList<ThemeSwatch> Swatches { get; } =
    [
        new("main", "Main"),
        new("main-dark", "Main Dark"),
        new("2", "Material 2"),
        new("2-dark", "Material 2 Dark"),
        new("arctic", "Arctic"),
        new("nova", "Nova"),
        new("lime", "Lime"),
        new("lime-dark", "Lime Dark"),
        new("pacific", "Pacific"),
        new("pacific-dark", "Pacific Dark"),
        new("sky", "Sky"),
        new("sky-dark", "Sky Dark"),
        new("smoke", "Smoke"),
        new("eggplant", "Eggplant"),
        new("dataviz-v4", "Dataviz V4"),
        new("burnt-teal", "Burnt Teal"),
        new("aqua-dark", "Aqua Dark"),
    ];

    public static ThemeSwatch Default { get; } = Swatches.Single(x => x.Id == "dataviz-v4");

    public static ThemeSwatch GetById(string id)
    {
        return Swatches.Single(x => x.Id == id);
    }
}
