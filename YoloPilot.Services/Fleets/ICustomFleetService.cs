using YoloPilot.Models.Fleets;

namespace YoloPilot.Services.Fleets;

public interface ICustomFleetService
{
    Task<IReadOnlyList<CustomFleetDefinition>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<CustomFleetDefinition?> GetByNameAsync(string name, CancellationToken cancellationToken = default);
    Task SaveAsync(CustomFleetDefinition definition, CancellationToken cancellationToken = default);
    Task DeleteAsync(string name, CancellationToken cancellationToken = default);
}
