namespace YoloPilot.Models.Tunnel;

public sealed class DevTunnelCommandResult
{
    public bool Success { get; set; }
    public string Message { get; set; } = string.Empty;
    public DevTunnelStatus Status { get; set; } = new();
}
