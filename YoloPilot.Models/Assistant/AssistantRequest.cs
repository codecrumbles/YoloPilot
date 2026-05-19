namespace YoloPilot.Models.Assistant;

public sealed class AssistantRequest
{
    public string Prompt { get; set; } = string.Empty;
    public string? RequestedAgentName { get; set; }
    public string? RequestedFleetName { get; set; }
    public bool RequireConfirmation { get; set; } = true;
    public string? ConversationId { get; set; }
}
