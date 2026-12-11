using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using MarketplaceUI.Client.Models;

namespace MarketplaceUI.Client.Services;

public sealed class MarketplaceApiClient(HttpClient http, IBrowserTokenStore tokens)
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

    public Task<List<CategoryDto>> GetCategoriesAsync(CancellationToken ct = default) =>
        GetAsync<List<CategoryDto>>("api/categories", false, ct);

    public Task<List<ListingDto>> SearchListingsAsync(ListingQuery query, CancellationToken ct = default)
    {
        var values = new List<string>();
        if (!string.IsNullOrWhiteSpace(query.Search)) values.Add($"Search={Uri.EscapeDataString(query.Search)}");
        if (query.CategoryId is not null) values.Add($"CategoryId={query.CategoryId}");
        if (query.Condition is not null) values.Add($"Condition={query.Condition}");
        if (query.MinPrice is not null) values.Add($"MinPrice={query.MinPrice}");
        if (query.MaxPrice is not null) values.Add($"MaxPrice={query.MaxPrice}");
        if (!string.IsNullOrWhiteSpace(query.Sort)) values.Add($"Sort={Uri.EscapeDataString(query.Sort)}");
        return GetAsync<List<ListingDto>>($"api/listings?{string.Join("&", values)}", false, ct);
    }

    public Task<ListingDto> GetListingAsync(int id, CancellationToken ct = default) =>
        GetAsync<ListingDto>($"api/listings/{id}", false, ct);

    public Task<List<PriceChangeDto>> GetPriceHistoryAsync(int id, CancellationToken ct = default) =>
        GetAsync<List<PriceChangeDto>>($"api/analytics/listings/{id}/price-history", false, ct);

    public Task<List<CategoryStatisticsDto>> GetOverviewAsync(CancellationToken ct = default) =>
        GetAsync<List<CategoryStatisticsDto>>("api/analytics/overview", false, ct);

    public Task<CategoryStatisticsDto> GetStatisticsAsync(int id, CancellationToken ct = default) =>
        GetAsync<CategoryStatisticsDto>($"api/analytics/categories/{id}/stats", false, ct);

    public Task<PriceSuggestionDto> GetPriceSuggestionAsync(int categoryId, Condition condition, CancellationToken ct = default) =>
        GetAsync<PriceSuggestionDto>($"api/analytics/price-suggestion?CategoryId={categoryId}&Condition={condition}", true, ct);

    public async Task<CurrentUserDto> RegisterAsync(RegisterRequest request, CancellationToken ct = default)
    {
        await SendAsync(HttpMethod.Post, "api/auth/register", request, false, ct);
        return await LoginAsync(request.Email, request.Password, ct);
    }

    public async Task<CurrentUserDto> LoginAsync(string email, string password, CancellationToken ct = default)
    {
        var response = await SendAsync<LoginResponse>(HttpMethod.Post, "api/auth/login?useCookies=false",
            new LoginRequest(email, password), false, ct);
        await tokens.SetAsync(response.AccessToken);
        return await GetAsync<CurrentUserDto>("api/auth/me", true, ct);
    }

    public async Task LogoutAsync()
    {
        await tokens.ClearAsync();
    }

    public Task<CurrentUserDto> GetCurrentUserAsync(CancellationToken ct = default) =>
        GetAsync<CurrentUserDto>("api/auth/me", true, ct);

    public Task<List<ListingDto>> GetMyListingsAsync(CancellationToken ct = default) =>
        GetAsync<List<ListingDto>>("api/listings/my", true, ct);

    public Task<List<OfferDto>> GetMyOffersAsync(CancellationToken ct = default) =>
        GetAsync<List<OfferDto>>("api/offers/my", true, ct);

    public Task<List<OfferDto>> GetOffersForListingAsync(int listingId, CancellationToken ct = default) =>
        GetAsync<List<OfferDto>>($"api/listings/{listingId}/offers", true, ct);

    public Task<List<FavoriteDto>> GetFavoritesAsync(CancellationToken ct = default) =>
        GetAsync<List<FavoriteDto>>("api/favorites", true, ct);

    public Task AddFavoriteAsync(int listingId, CancellationToken ct = default) =>
        SendAsync(HttpMethod.Post, $"api/favorites/{listingId}", null, true, ct);

    public Task RemoveFavoriteAsync(int listingId, CancellationToken ct = default) =>
        SendAsync(HttpMethod.Delete, $"api/favorites/{listingId}", null, true, ct);

    public Task<ListingDto> CreateListingAsync(ListingWriteRequest request, CancellationToken ct = default) =>
        SendAsync<ListingDto>(HttpMethod.Post, "api/listings", request, true, ct);

    public Task UpdateListingAsync(int id, ListingWriteRequest request, CancellationToken ct = default) =>
        SendAsync(HttpMethod.Put, $"api/listings/{id}", request, true, ct);

    public Task RemoveListingAsync(int id, CancellationToken ct = default) =>
        SendAsync(HttpMethod.Delete, $"api/listings/{id}", null, true, ct);

    public Task<OfferDto> CreateOfferAsync(int id, int amount, CancellationToken ct = default) =>
        SendAsync<OfferDto>(HttpMethod.Post, $"api/listings/{id}/offers", new OfferRequest(amount), true, ct);

    public Task AcceptOfferAsync(int id, CancellationToken ct = default) =>
        SendAsync(HttpMethod.Post, $"api/offers/{id}/accept", null, true, ct);

    public Task RejectOfferAsync(int id, CancellationToken ct = default) =>
        SendAsync(HttpMethod.Post, $"api/offers/{id}/reject", null, true, ct);

    public Task WithdrawOfferAsync(int id, CancellationToken ct = default) =>
        SendAsync(HttpMethod.Post, $"api/offers/{id}/withdraw", null, true, ct);

    public Task<CategoryDto> CreateCategoryAsync(string name, CancellationToken ct = default) =>
        SendAsync<CategoryDto>(HttpMethod.Post, "api/categories", new CategoryWriteRequest(name), true, ct);

    public Task UpdateCategoryAsync(int id, string name, CancellationToken ct = default) =>
        SendAsync(HttpMethod.Put, $"api/categories/{id}", new CategoryWriteRequest(name), true, ct);

    public Task DeleteCategoryAsync(int id, CancellationToken ct = default) =>
        SendAsync(HttpMethod.Delete, $"api/categories/{id}", null, true, ct);

    private async Task<T> GetAsync<T>(string path, bool authenticated, CancellationToken ct)
    {
        using var request = new HttpRequestMessage(HttpMethod.Get, path);
        await AddAuthorizationAsync(request, authenticated);
        using var response = await http.SendAsync(request, ct);
        return await ReadResponseAsync<T>(response, ct);
    }

    private async Task SendAsync(HttpMethod method, string path, object? body, bool authenticated, CancellationToken ct)
    {
        using var request = new HttpRequestMessage(method, path);
        if (body is not null) request.Content = JsonContent.Create(body, options: JsonOptions);
        await AddAuthorizationAsync(request, authenticated);
        using var response = await http.SendAsync(request, ct);
        if (!response.IsSuccessStatusCode)
            throw await CreateExceptionAsync(response, ct);
    }

    private async Task<T> SendAsync<T>(HttpMethod method, string path, object body, bool authenticated, CancellationToken ct)
    {
        using var request = new HttpRequestMessage(method, path) { Content = JsonContent.Create(body, options: JsonOptions) };
        await AddAuthorizationAsync(request, authenticated);
        using var response = await http.SendAsync(request, ct);
        return await ReadResponseAsync<T>(response, ct);
    }

    private async Task AddAuthorizationAsync(HttpRequestMessage request, bool required)
    {
        if (!required) return;
        var token = await tokens.GetAsync();
        if (token is not null)
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
        else if (required)
            throw new MarketplaceApiException(HttpStatusCode.Unauthorized, "Logg inn for å fortsette.");
    }

    private static async Task<T> ReadResponseAsync<T>(HttpResponseMessage response, CancellationToken ct)
    {
        if (!response.IsSuccessStatusCode) throw await CreateExceptionAsync(response, ct);
        var result = await response.Content.ReadFromJsonAsync<T>(JsonOptions, ct);
        return result ?? throw new InvalidOperationException("API-et returnerte et tomt svar.");
    }

    private static async Task<MarketplaceApiException> CreateExceptionAsync(HttpResponseMessage response, CancellationToken ct)
    {
        var message = response.StatusCode switch
        {
            HttpStatusCode.Unauthorized => "Logg inn for å fortsette.",
            HttpStatusCode.Forbidden => "Du har ikke tilgang til å gjøre dette.",
            HttpStatusCode.NotFound => "Fant ikke det du lette etter.",
            HttpStatusCode.Conflict => "Handlingen er i konflikt med gjeldende status. Oppdater siden og prøv igjen.",
            _ => "Forespørselen kunne ikke fullføres. Sjekk opplysningene og prøv igjen."
        };
        try
        {
            using var document = await JsonDocument.ParseAsync(await response.Content.ReadAsStreamAsync(ct), cancellationToken: ct);
            if (document.RootElement.TryGetProperty("detail", out var detail) && detail.ValueKind == JsonValueKind.String)
                message = detail.GetString() ?? message;
            else if (document.RootElement.TryGetProperty("title", out var title) && title.ValueKind == JsonValueKind.String)
                message = title.GetString() ?? message;
        }
        catch (JsonException)
        {
        }
        return new MarketplaceApiException(response.StatusCode, message);
    }
}
