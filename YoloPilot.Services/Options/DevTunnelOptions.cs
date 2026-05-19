namespace YoloPilot.Services.Options;

public sealed class DevTunnelOptions
{
    public const string SectionName = "DevTunnel";

    public string Command { get; set; } = "devtunnel";
    public string TunnelName { get; set; } = "yolopilot";
    public int DefaultLocalPort { get; set; } = 7162;
}
