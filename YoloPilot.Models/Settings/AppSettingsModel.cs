namespace YoloPilot.Models.Settings;

public sealed class AppSettingsModel
{
    public string Theme { get; set; } = "light";
    public string DefaultExecutionMode { get; set; } = "fleet";
    public bool ConfirmBeforeFleetRun { get; set; } = true;
}
