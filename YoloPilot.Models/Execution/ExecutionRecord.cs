namespace YoloPilot.Models.Execution;

using YoloPilot.Models.Assistant;

public sealed class ExecutionRecord
{
    public string Id { get; set; } = Guid.NewGuid().ToString("N");
    public string ConversationId { get; set; } = string.Empty;
    public AssistantExecutionMode Mode { get; set; } = AssistantExecutionMode.Fleet;
    public string? AgentName { get; set; }
    public string? FleetName { get; set; }
    public string Prompt { get; set; } = string.Empty;
    public string Result { get; set; } = string.Empty;
    public DateTimeOffset StartedUtc { get; set; } = DateTimeOffset.UtcNow;
    public DateTimeOffset CompletedUtc { get; set; } = DateTimeOffset.UtcNow;
}
