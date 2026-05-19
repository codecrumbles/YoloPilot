using System.Text.Json;
using Dapper;
using YoloPilot.Models.Agents;
using YoloPilot.Services.Persistence;

namespace YoloPilot.Services.Agents;

public sealed class CustomAgentService : ICustomAgentService
{
    private readonly ISqliteConnectionFactory _connectionFactory;

    public CustomAgentService(ISqliteConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    public async Task<IReadOnlyList<CustomAgentDefinition>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        using var connection = _connectionFactory.CreateConnection();
        await connection.OpenAsync(cancellationToken);

        const string sql = "SELECT payload_json FROM custom_agents ORDER BY name;";
        var rows = await connection.QueryAsync<string>(new CommandDefinition(sql, cancellationToken: cancellationToken));

        return rows
            .Select(payload => JsonSerializer.Deserialize<CustomAgentDefinition>(payload))
            .Where(model => model is not null)
            .Cast<CustomAgentDefinition>()
            .ToList();
    }

    public async Task<CustomAgentDefinition?> GetByNameAsync(string name, CancellationToken cancellationToken = default)
    {
        using var connection = _connectionFactory.CreateConnection();
        await connection.OpenAsync(cancellationToken);

        const string sql = "SELECT payload_json FROM custom_agents WHERE name = @Name;";
        var payload = await connection.QuerySingleOrDefaultAsync<string>(new CommandDefinition(sql, new { Name = name }, cancellationToken: cancellationToken));

        return payload is null
            ? null
            : JsonSerializer.Deserialize<CustomAgentDefinition>(payload);
    }

    public async Task SaveAsync(CustomAgentDefinition definition, CancellationToken cancellationToken = default)
    {
        using var connection = _connectionFactory.CreateConnection();
        await connection.OpenAsync(cancellationToken);

        var payload = JsonSerializer.Serialize(definition);
        const string sql = """
            INSERT INTO custom_agents (name, payload_json, updated_utc)
            VALUES (@Name, @PayloadJson, @UpdatedUtc)
            ON CONFLICT(name) DO UPDATE SET
                payload_json = excluded.payload_json,
                updated_utc = excluded.updated_utc;
        """;

        await connection.ExecuteAsync(new CommandDefinition(
            sql,
            new
            {
                definition.Name,
                PayloadJson = payload,
                UpdatedUtc = DateTimeOffset.UtcNow.UtcDateTime
            },
            cancellationToken: cancellationToken));
    }

    public async Task DeleteAsync(string name, CancellationToken cancellationToken = default)
    {
        using var connection = _connectionFactory.CreateConnection();
        await connection.OpenAsync(cancellationToken);

        const string sql = "DELETE FROM custom_agents WHERE name = @Name;";
        await connection.ExecuteAsync(new CommandDefinition(sql, new { Name = name }, cancellationToken: cancellationToken));
    }
}
