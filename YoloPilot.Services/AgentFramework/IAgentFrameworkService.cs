namespace YoloPilot.Services.AgentFramework;

public interface IAgentFrameworkService
{
    Task<string> ExecuteDirectAsync(string prompt, CancellationToken cancellationToken = default);
}
