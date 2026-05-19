using GitHub.Copilot.SDK;
using Microsoft.Extensions.Options;
using YoloPilot.Models.Agents;
using YoloPilot.Services.Options;

namespace YoloPilot.Services.Copilot;

public sealed class CopilotSessionService : ICopilotSessionService
{
    private readonly CopilotOptions _options;

    public CopilotSessionService(IOptions<CopilotOptions> options)
    {
        _options = options.Value;
    }

    public async Task<string> ExecuteWithAgentAsync(string prompt, CustomAgentDefinition agent, CancellationToken cancellationToken = default)
    {
        await using var client = CreateClient();

        var sessionConfig = new SessionConfig
        {
            WorkingDirectory = _options.WorkingDirectory,
            ClientName = "YoloPilot",
            Model = string.IsNullOrWhiteSpace(agent.Model) ? _options.DefaultModel : agent.Model,
            CustomAgents =
            [
                new CustomAgentConfig
                {
                    Name = agent.Name,
                    DisplayName = agent.DisplayName,
                    Description = agent.Description,
                    Prompt = agent.Prompt,
                    Tools = agent.Tools
                }
            ],
            Agent = agent.Name,
            OnPermissionRequest = PermissionHandler.ApproveAll
        };

        await using var session = await client.CreateSessionAsync(sessionConfig, cancellationToken);
        await session.Rpc.Agent.SelectAsync(agent.Name, cancellationToken);
        await session.SendAndWaitAsync(new MessageOptions { Prompt = prompt }, TimeSpan.FromMinutes(5), cancellationToken);

        // SDK-gap: SDK does not provide a single convenience API to directly return final assistant text from SendAndWaitAsync in all flows.
        return $"Agent '{agent.DisplayName}' completed execution.";
    }

    public async Task<string> ExecuteWithFleetAsync(string prompt, string? fleetName = null, CancellationToken cancellationToken = default)
    {
        await using var client = CreateClient();

        var sessionConfig = new SessionConfig
        {
            WorkingDirectory = _options.WorkingDirectory,
            ClientName = "YoloPilot",
            Model = _options.DefaultModel,
            OnPermissionRequest = PermissionHandler.ApproveAll
        };

        await using var session = await client.CreateSessionAsync(sessionConfig, cancellationToken);

        var finalPrompt = string.IsNullOrWhiteSpace(fleetName)
            ? prompt
            : $"Use fleet '{fleetName}'. {prompt}";

        await session.Rpc.Fleet.StartAsync(finalPrompt, cancellationToken);

        // SDK-gap: Fleet start API starts fleet mode but does not provide a direct final-response abstraction for this app service.
        return string.IsNullOrWhiteSpace(fleetName)
            ? "Fleet execution started."
            : $"Fleet '{fleetName}' execution started.";
    }

    private CopilotClient CreateClient()
    {
        var options = new CopilotClientOptions
        {
            CliPath = _options.CliCommand,
            Cwd = _options.WorkingDirectory,
            AutoStart = true,
            AutoRestart = true
        };

        return new CopilotClient(options);
    }
}
