using System.Globalization;
using MarketplaceUI.Components;
using MarketplaceUI.Client.Models;
using MarketplaceUI.Client.Services;
using BrowserTokenStore = MarketplaceUI.Services.BrowserTokenStore;

CultureInfo.DefaultThreadCurrentCulture = CultureInfo.DefaultThreadCurrentUICulture = new CultureInfo("nb-NO");

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents()
    .AddInteractiveWebAssemblyComponents();
builder.Services.AddScoped<IBrowserTokenStore, BrowserTokenStore>();
builder.Services.AddScoped(_ => new HttpClient
{
    BaseAddress = new Uri(builder.Configuration["MarketplaceApi:BaseUrl"]
        ?? throw new InvalidOperationException("MarketplaceApi:BaseUrl must be configured."))
});
builder.Services.AddScoped<MarketplaceApiClient>();

var app = builder.Build();

app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);
app.UseHttpsRedirection();

app.UseAntiforgery();

app.MapStaticAssets();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode()
    .AddInteractiveWebAssemblyRenderMode()
    .AddAdditionalAssemblies(typeof(MarketplaceUI.Client.Pages.ListingEditor).Assembly);

app.Run();