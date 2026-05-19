namespace YoloPilot.Models.Agents;

public sealed class CustomAgentDefinition
{
    public string Name { get; set; } = string.Empty;
    public string DisplayName { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Prompt { get; set; } = string.Empty;
    public string Model { get; set; } = string.Empty;
    public List<string> Tools { get; set; } = [];
    public bool IsEnabled { get; set; } = true;
}
