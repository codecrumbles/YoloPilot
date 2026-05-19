namespace YoloPilot.Services.AgentFramework;

public sealed class AgentFrameworkService : IAgentFrameworkService
{
    public Task<string> ExecuteDirectAsync(string prompt, CancellationToken cancellationToken = default)
    {
        // SDK-gap: Agent-specific domain tools and prompts are app-defined and not yet configured; return a direct response placeholder.
        return Task.FromResult($"Handled directly by Personal Assistant: {prompt}");
    }
}
