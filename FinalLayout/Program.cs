using FinalLayout;
using FinalLayout.Extensions;
using FinalLayout.Navigation;
using FinalLayout.State;
using FinalLayout.Theme;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

builder.Services.AddScoped(sp => new HttpClient
{
    BaseAddress = new Uri(builder.HostEnvironment.BaseAddress),
});

builder.Services.AddTelerikBlazor();

builder.Services.AddObservableState<ShellState>();
builder.Services.AddObservableState<AppState>();
builder.Services.AddObservableState<ResponsiveState>();

builder.Services.AddSingleton<ThemeService>();
builder.Services.AddSingleton(AppNavigation.Build());
builder.Services.AddScoped<NavigationContext>();
builder.Services.AddSingleton<Lookups>();

builder.Services.AddLocalization();

await builder.Build().RunAsync();
