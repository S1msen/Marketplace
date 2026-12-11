using System.Globalization;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using MarketplaceUI.Client.Services;
using MarketplaceUI.Client.Models;

CultureInfo.DefaultThreadCurrentCulture = CultureInfo.DefaultThreadCurrentUICulture = new CultureInfo("nb-NO");

var builder = WebAssemblyHostBuilder.CreateDefault(args);

builder.Services.AddScoped<IBrowserTokenStore, BrowserTokenStore>();
builder.Services.AddScoped(_ => new HttpClient
{
    BaseAddress = new Uri(builder.Configuration["MarketplaceApi:BaseUrl"]
        ?? throw new InvalidOperationException("MarketplaceApi:BaseUrl must be configured."))
});
builder.Services.AddScoped<MarketplaceApiClient>();

await builder.Build().RunAsync();
