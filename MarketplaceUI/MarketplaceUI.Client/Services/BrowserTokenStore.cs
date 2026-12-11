using MarketplaceUI.Client.Models;
using Microsoft.JSInterop;

namespace MarketplaceUI.Client.Services;

public sealed class BrowserTokenStore(IJSRuntime js) : IBrowserTokenStore
{
    private const string Key = "marketplace.access-token";

    public ValueTask<string?> GetAsync() => js.InvokeAsync<string?>("localStorage.getItem", Key);
    public ValueTask SetAsync(string token) => js.InvokeVoidAsync("localStorage.setItem", Key, token);
    public ValueTask ClearAsync() => js.InvokeVoidAsync("localStorage.removeItem", Key);
}
