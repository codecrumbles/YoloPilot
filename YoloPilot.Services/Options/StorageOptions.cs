namespace YoloPilot.Services.Options;

public sealed class StorageOptions
{
    public const string SectionName = "Storage";

    public string ConnectionString { get; set; } = "Data Source=yolopilot.db";
}
