namespace YoloPilot.Services.Options;

public sealed class CopilotOptions
{
    public const string SectionName = "Copilot";

    public string CliCommand { get; set; } = "gh";
    public string DefaultModel { get; set; } = "gpt-5";
    public string? WorkingDirectory { get; set; }
}
