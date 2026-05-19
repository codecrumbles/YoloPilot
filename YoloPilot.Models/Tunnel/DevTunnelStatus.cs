namespace YoloPilot.Models.Tunnel;

public sealed class DevTunnelStatus
{
    public bool IsRunning { get; set; }
    public string? PublicUrl { get; set; }
    public string? LastError { get; set; }
    public DateTimeOffset LastCheckedUtc { get; set; } = DateTimeOffset.UtcNow;
}
