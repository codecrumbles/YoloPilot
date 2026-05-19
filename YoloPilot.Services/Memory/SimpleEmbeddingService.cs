namespace YoloPilot.Services.Memory;

public sealed class SimpleEmbeddingService : IEmbeddingService
{
    private const int VectorSize = 64;

    public Task<float[]> CreateEmbeddingAsync(string text, CancellationToken cancellationToken = default)
    {
        var vector = new float[VectorSize];

        if (string.IsNullOrWhiteSpace(text))
        {
            return Task.FromResult(vector);
        }

        foreach (var token in text.Split(' ', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
        {
            var hash = StringComparer.OrdinalIgnoreCase.GetHashCode(token);
            var index = Math.Abs(hash % VectorSize);
            vector[index] += 1f;
        }

        var norm = MathF.Sqrt(vector.Sum(v => v * v));
        if (norm > 0)
        {
            for (var i = 0; i < vector.Length; i++)
            {
                vector[i] /= norm;
            }
        }

        return Task.FromResult(vector);
    }
}
