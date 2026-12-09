using FinalLayout;
using FinalLayout.Extensions;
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
builder.Services.AddObservableState<ResponsiveState>();
builder.Services.AddSingleton<ThemeService>();

builder.Services.AddLocalization();

await builder.Build().RunAsync();
