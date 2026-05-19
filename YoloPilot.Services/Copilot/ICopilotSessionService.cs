using YoloPilot.Models.Agents;

namespace YoloPilot.Services.Copilot;

public interface ICopilotSessionService
{
    Task<string> ExecuteWithAgentAsync(string prompt, CustomAgentDefinition agent, CancellationToken cancellationToken = default);
    Task<string> ExecuteWithFleetAsync(string prompt, string? fleetName = null, CancellationToken cancellationToken = default);
}
