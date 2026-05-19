namespace YoloPilot.Models.Memory;

public sealed class MemorySearchResult
{
    public MemoryEntry Entry { get; set; } = new();
    public double Score { get; set; }
}
