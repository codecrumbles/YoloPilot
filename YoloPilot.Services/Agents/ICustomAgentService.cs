using YoloPilot.Models.Agents;

namespace YoloPilot.Services.Agents;

public interface ICustomAgentService
{
    Task<IReadOnlyList<CustomAgentDefinition>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<CustomAgentDefinition?> GetByNameAsync(string name, CancellationToken cancellationToken = default);
    Task SaveAsync(CustomAgentDefinition definition, CancellationToken cancellationToken = default);
    Task DeleteAsync(string name, CancellationToken cancellationToken = default);
}
