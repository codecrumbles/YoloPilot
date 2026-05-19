namespace YoloPilot.Models.Assistant;

public sealed class AssistantRoutingDecision
{
    public AssistantExecutionMode Mode { get; set; } = AssistantExecutionMode.Fleet;
    public string? SelectedAgentName { get; set; }
    public string? SelectedFleetName { get; set; }
    public string Reason { get; set; } = string.Empty;
}
