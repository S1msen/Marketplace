using System.Text.Json.Serialization;
using System.Net;

namespace MarketplaceUI.Client.Models;

[JsonConverter(typeof(JsonStringEnumConverter<Condition>))]
public enum Condition { New, LikeNew, Good, Used, Defect }

[JsonConverter(typeof(JsonStringEnumConverter<ListingStatus>))]
public enum ListingStatus { Active, Sold, Removed }

[JsonConverter(typeof(JsonStringEnumConverter<OfferStatus>))]
public enum OfferStatus { Pending, Accepted, Rejected, Withdrawn }

[JsonConverter(typeof(JsonStringEnumConverter<PriceAssessment>))]
public enum PriceAssessment { Unknown, Low, Normal, High }

public sealed record CategoryDto(int Id, string Name);
public sealed record ListingDto(
    int Id, string Title, string? Description, int Price, Condition Condition, ListingStatus Status,
    string? ImageUrl, DateTimeOffset CreatedDate, DateTimeOffset? SoldDate, int? SoldPrice,
    CategoryDto Category, string SellerId, string SellerName, int OfferCount,
    PriceAssessment? PriceAssessment = null);
public sealed record OfferDto(int Id, int ListingId, string ListingTitle, string BuyerId, int Amount,
    OfferStatus Status, DateTime CreatedDate);
public sealed record FavoriteDto(int Id, ListingDto Listing);
public sealed record PriceSuggestionDto(int CategoryId, Condition Condition, int SampleCount,
    bool HasEnoughData, decimal? SuggestedPrice);
public sealed record CategoryStatisticsDto(int CategoryId, string CategoryName, int ActiveCount, int SoldCount,
    decimal? AverageSoldPrice, decimal? MedianSoldPrice, double? StandardDeviation,
    double? AverageSaleTimeDays, decimal? AverageDiscountPercent, decimal SaleSharePercent);
public sealed record PriceChangeDto(int Id, int OldPrice, int NewPrice, DateTime ChangedDate);
public sealed record CurrentUserDto(string Id, string? Email, string FullName, IList<string> Roles);
public sealed record LoginResponse(string TokenType, string AccessToken, int ExpiresIn, string RefreshToken);
public sealed record RegisterRequest(string Email, string Password, string FullName);
public sealed record LoginRequest(string Email, string Password);
public sealed record ListingWriteRequest(string Title, string? Description, int Price, Condition? Condition,
    string? ImageUrl, int CategoryId);
public sealed record OfferRequest(int Amount);
public sealed record CategoryWriteRequest(string Name);
public sealed record ListingQuery(string? Search = null, int? CategoryId = null, Condition? Condition = null,
    int? MinPrice = null, int? MaxPrice = null, string Sort = "newest");

public sealed class MarketplaceApiException(HttpStatusCode statusCode, string message) : Exception(message)
{
    public HttpStatusCode StatusCode { get; } = statusCode;
}

public interface IBrowserTokenStore
{
    ValueTask<string?> GetAsync();
    ValueTask SetAsync(string token);
    ValueTask ClearAsync();
}
