namespace YoloPilot.Models.Fleets;

public sealed class CustomFleetDefinition
{
    public string Name { get; set; } = string.Empty;
    public string DisplayName { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string InstructionsTemplate { get; set; } = string.Empty;
    public string Model { get; set; } = string.Empty;
    public List<string> AgentNames { get; set; } = [];
    public bool IsEnabled { get; set; } = true;
}
