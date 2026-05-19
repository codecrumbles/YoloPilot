namespace YoloPilot.Models.Assistant;

public sealed class AssistantResponse
{
    public string ConversationId { get; set; } = Guid.NewGuid().ToString("N");
    public string Message { get; set; } = string.Empty;
    public AssistantRoutingDecision Decision { get; set; } = new();
    public DateTimeOffset TimestampUtc { get; set; } = DateTimeOffset.UtcNow;
}
