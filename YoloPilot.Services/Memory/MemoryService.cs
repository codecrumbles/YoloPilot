using System.Text.Json;
using Dapper;
using YoloPilot.Models.Memory;
using YoloPilot.Services.Persistence;

namespace YoloPilot.Services.Memory;

public sealed class MemoryService : IMemoryService
{
    private readonly ISqliteConnectionFactory _connectionFactory;
    private readonly IEmbeddingService _embeddingService;

    public MemoryService(ISqliteConnectionFactory connectionFactory, IEmbeddingService embeddingService)
    {
        _connectionFactory = connectionFactory;
        _embeddingService = embeddingService;
    }

    public async Task SaveAsync(MemoryEntry entry, CancellationToken cancellationToken = default)
    {
        var embedding = await _embeddingService.CreateEmbeddingAsync(entry.Content, cancellationToken);
        var embeddingJson = JsonSerializer.Serialize(embedding);

        using var connection = _connectionFactory.CreateConnection();
        await connection.OpenAsync(cancellationToken);

        const string sql = """
            INSERT INTO memory_entries (id, user_id, category, content, embedding_json, created_utc)
            VALUES (@Id, @UserId, @Category, @Content, @EmbeddingJson, @CreatedUtc)
            ON CONFLICT(id) DO UPDATE SET
                user_id = excluded.user_id,
                category = excluded.category,
                content = excluded.content,
                embedding_json = excluded.embedding_json,
                created_utc = excluded.created_utc;
        """;

        await connection.ExecuteAsync(new CommandDefinition(
            sql,
            new
            {
                entry.Id,
                entry.UserId,
                entry.Category,
                entry.Content,
                EmbeddingJson = embeddingJson,
                CreatedUtc = entry.CreatedUtc.UtcDateTime
            },
            cancellationToken: cancellationToken));
    }

    public async Task<IReadOnlyList<MemorySearchResult>> SearchAsync(string query, int maxResults = 5, CancellationToken cancellationToken = default)
    {
        var queryEmbedding = await _embeddingService.CreateEmbeddingAsync(query, cancellationToken);

        using var connection = _connectionFactory.CreateConnection();
        await connection.OpenAsync(cancellationToken);

        const string sql = """
            SELECT id, user_id AS UserId, category AS Category, content AS Content, embedding_json AS EmbeddingJson, created_utc AS CreatedUtc
            FROM memory_entries;
        """;

        var rows = await connection.QueryAsync<MemoryRow>(new CommandDefinition(sql, cancellationToken: cancellationToken));

        return rows
            .Select(row =>
            {
                var embedding = JsonSerializer.Deserialize<float[]>(row.EmbeddingJson) ?? [];
                var score = CosineSimilarity(queryEmbedding, embedding);

                return new MemorySearchResult
                {
                    Entry = new MemoryEntry
                    {
                        Id = row.Id,
                        UserId = row.UserId,
                        Category = row.Category,
                        Content = row.Content,
                        CreatedUtc = DateTimeOffset.Parse(row.CreatedUtc)
                    },
                    Score = score
                };
            })
            .OrderByDescending(result => result.Score)
            .Take(Math.Max(1, maxResults))
            .ToList();
    }

    private static double CosineSimilarity(float[] a, float[] b)
    {
        if (a.Length == 0 || b.Length == 0 || a.Length != b.Length)
        {
            return 0d;
        }

        double dot = 0;
        double normA = 0;
        double normB = 0;

        for (var i = 0; i < a.Length; i++)
        {
            dot += a[i] * b[i];
            normA += a[i] * a[i];
            normB += b[i] * b[i];
        }

        if (normA == 0 || normB == 0)
        {
            return 0d;
        }

        return dot / (Math.Sqrt(normA) * Math.Sqrt(normB));
    }

    private sealed class MemoryRow
    {
        public string Id { get; set; } = string.Empty;
        public string UserId { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty;
        public string Content { get; set; } = string.Empty;
        public string EmbeddingJson { get; set; } = string.Empty;
        public string CreatedUtc { get; set; } = string.Empty;
    }
}
