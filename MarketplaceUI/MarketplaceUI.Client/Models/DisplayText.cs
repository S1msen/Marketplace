namespace MarketplaceUI.Client.Models;

public static class DisplayText
{
    public static string For(Condition condition) => condition switch
    {
        Condition.New => "Ny",
        Condition.LikeNew => "Som ny",
        Condition.Good => "God",
        Condition.Used => "Brukt",
        Condition.Defect => "Har feil",
        _ => condition.ToString()
    };

    public static string For(ListingStatus status) => status switch
    {
        ListingStatus.Active => "Aktiv",
        ListingStatus.Sold => "Solgt",
        ListingStatus.Removed => "Fjernet",
        _ => status.ToString()
    };

    public static string For(OfferStatus status) => status switch
    {
        OfferStatus.Pending => "Venter",
        OfferStatus.Accepted => "Akseptert",
        OfferStatus.Rejected => "Avslått",
        OfferStatus.Withdrawn => "Trukket",
        _ => status.ToString()
    };
}
