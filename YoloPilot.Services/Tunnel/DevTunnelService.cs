using System.Diagnostics;
using YoloPilot.Models.Tunnel;
using YoloPilot.Services.Options;
using YoloPilot.Services.Settings;
using Microsoft.Extensions.Options;

namespace YoloPilot.Services.Tunnel;

public sealed class DevTunnelService : IDevTunnelService
{
    private readonly DevTunnelOptions _options;
    private readonly ISettingsService _settingsService;
    private DevTunnelStatus _status = new();

    public DevTunnelService(IOptions<DevTunnelOptions> options, ISettingsService settingsService)
    {
        _options = options.Value;
        _settingsService = settingsService;
    }

    public Task<DevTunnelStatus> GetStatusAsync(CancellationToken cancellationToken = default)
    {
        _status.LastCheckedUtc = DateTimeOffset.UtcNow;
        return Task.FromResult(_status);
    }

    public async Task<DevTunnelCommandResult> StartAsync(int localPort, CancellationToken cancellationToken = default)
    {
        if (localPort is < 1 or > 65535)
        {
            return new DevTunnelCommandResult
            {
                Success = false,
                Message = "Invalid local port. Use a value between 1 and 65535.",
                Status = _status
            };
        }

        var createResult = await RunProcessAsync($"create {_options.TunnelName}", cancellationToken);
        if (!createResult.Success)
        {
            _status = new DevTunnelStatus
            {
                IsRunning = false,
                LastError = "Failed to create dev tunnel. Verify Azure Dev Tunnel CLI is installed and you are signed in.",
                LastCheckedUtc = DateTimeOffset.UtcNow
            };
            return new DevTunnelCommandResult { Success = false, Message = _status.LastError, Status = _status };
        }

        var hostResult = await RunProcessAsync($"host {_options.TunnelName} --port {localPort}", cancellationToken);
        if (!hostResult.Success)
        {
            _status = new DevTunnelStatus
            {
                IsRunning = false,
                LastError = "Failed to host dev tunnel. Confirm tunnel permissions and selected port availability.",
                LastCheckedUtc = DateTimeOffset.UtcNow
            };
            return new DevTunnelCommandResult { Success = false, Message = _status.LastError, Status = _status };
        }

        _status = new DevTunnelStatus
        {
            IsRunning = true,
            PublicUrl = ExtractFirstUrl(hostResult.Message),
            LastCheckedUtc = DateTimeOffset.UtcNow
        };

        await PersistAsync(cancellationToken);

        return new DevTunnelCommandResult
        {
            Success = true,
            Message = "Dev Tunnel started.",
            Status = _status
        };
    }

    public async Task<DevTunnelCommandResult> StopAsync(CancellationToken cancellationToken = default)
    {
        var stopResult = await RunProcessAsync($"delete {_options.TunnelName} -y", cancellationToken);

        _status = new DevTunnelStatus
        {
            IsRunning = false,
            PublicUrl = null,
            LastError = stopResult.Success ? null : "Failed to stop dev tunnel. You may need to close it from the CLI.",
            LastCheckedUtc = DateTimeOffset.UtcNow
        };

        await PersistAsync(cancellationToken);

        return new DevTunnelCommandResult
        {
            Success = stopResult.Success,
            Message = stopResult.Success ? "Dev Tunnel stopped." : _status.LastError ?? "Failed to stop dev tunnel.",
            Status = _status
        };
    }

    private async Task PersistAsync(CancellationToken cancellationToken)
    {
        _ = await _settingsService.GetAsync(cancellationToken);
    }

    private async Task<(bool Success, string Message)> RunProcessAsync(string arguments, CancellationToken cancellationToken)
    {
        var startInfo = new ProcessStartInfo
        {
            FileName = _options.Command,
            Arguments = arguments,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            UseShellExecute = false,
            CreateNoWindow = true
        };

        using var process = new Process { StartInfo = startInfo };

        try
        {
            process.Start();
            var output = await process.StandardOutput.ReadToEndAsync(cancellationToken);
            var error = await process.StandardError.ReadToEndAsync(cancellationToken);
            await process.WaitForExitAsync(cancellationToken);

            if (process.ExitCode == 0)
            {
                return (true, string.IsNullOrWhiteSpace(output) ? "OK" : output);
            }

            return (false, string.IsNullOrWhiteSpace(error) ? output : error);
        }
        catch (Exception ex)
        {
            return (false, ex.Message);
        }
    }

    private static string? ExtractFirstUrl(string text)
    {
        var parts = text.Split([' ', '\r', '\n', '\t'], StringSplitOptions.RemoveEmptyEntries);
        return parts.FirstOrDefault(token => token.StartsWith("https://", StringComparison.OrdinalIgnoreCase));
    }
}
