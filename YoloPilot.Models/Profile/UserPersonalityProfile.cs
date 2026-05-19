namespace YoloPilot.Models.Profile;

public sealed class UserPersonalityProfile
{
    public string UserId { get; set; } = "default";
    public string DisplayName { get; set; } = "User";
    public string PersonalitySummary { get; set; } = "Helpful and curious.";
    public List<string> Preferences { get; set; } = [];
    public DateTimeOffset LastUpdatedUtc { get; set; } = DateTimeOffset.UtcNow;
}
