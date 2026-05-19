using YoloPilot.Models.Memory;

namespace YoloPilot.Services.Memory;

public interface IMemoryService
{
    Task SaveAsync(MemoryEntry entry, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<MemorySearchResult>> SearchAsync(string query, int maxResults = 5, CancellationToken cancellationToken = default);
}
