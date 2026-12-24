namespace Lab5_OnlineStoreApi.Options;

public class StoreSettingsOptions
{
    public const string SectionName = "StoreSettings";
    public string StoreName { get; set; } = "Online Store";
    public int DefaultPageSize { get; set; } = 10;
    public int MaxPageSize { get; set; } = 50;
}
