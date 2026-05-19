using YoloPilot.Models.Tunnel;

namespace YoloPilot.Services.Tunnel;

public interface IDevTunnelService
{
    Task<DevTunnelStatus> GetStatusAsync(CancellationToken cancellationToken = default);
    Task<DevTunnelCommandResult> StartAsync(int localPort, CancellationToken cancellationToken = default);
    Task<DevTunnelCommandResult> StopAsync(CancellationToken cancellationToken = default);
}
