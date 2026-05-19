namespace YoloPilot.Models.Chat;

public sealed class ConversationSummary
{
    public string ConversationId { get; set; } = string.Empty;
    public string Summary { get; set; } = string.Empty;
    public DateTimeOffset LastUpdatedUtc { get; set; } = DateTimeOffset.UtcNow;
}
