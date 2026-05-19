using System.Text.Json;
using Dapper;
using YoloPilot.Models.Fleets;
using YoloPilot.Services.Persistence;

namespace YoloPilot.Services.Fleets;

public sealed class CustomFleetService : ICustomFleetService
{
    private readonly ISqliteConnectionFactory _connectionFactory;

    public CustomFleetService(ISqliteConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    public async Task<IReadOnlyList<CustomFleetDefinition>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        using var connection = _connectionFactory.CreateConnection();
        await connection.OpenAsync(cancellationToken);

        const string sql = "SELECT payload_json FROM custom_fleets ORDER BY name;";
        var rows = await connection.QueryAsync<string>(new CommandDefinition(sql, cancellationToken: cancellationToken));

        return rows
            .Select(payload => JsonSerializer.Deserialize<CustomFleetDefinition>(payload))
            .Where(model => model is not null)
            .Cast<CustomFleetDefinition>()
            .ToList();
    }

    public async Task<CustomFleetDefinition?> GetByNameAsync(string name, CancellationToken cancellationToken = default)
    {
        using var connection = _connectionFactory.CreateConnection();
        await connection.OpenAsync(cancellationToken);

        const string sql = "SELECT payload_json FROM custom_fleets WHERE name = @Name;";
        var payload = await connection.QuerySingleOrDefaultAsync<string>(new CommandDefinition(sql, new { Name = name }, cancellationToken: cancellationToken));

        return payload is null
            ? null
            : JsonSerializer.Deserialize<CustomFleetDefinition>(payload);
    }

    public async Task SaveAsync(CustomFleetDefinition definition, CancellationToken cancellationToken = default)
    {
        using var connection = _connectionFactory.CreateConnection();
        await connection.OpenAsync(cancellationToken);

        var payload = JsonSerializer.Serialize(definition);
        const string sql = """
            INSERT INTO custom_fleets (name, payload_json, updated_utc)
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

        const string sql = "DELETE FROM custom_fleets WHERE name = @Name;";
        await connection.ExecuteAsync(new CommandDefinition(sql, new { Name = name }, cancellationToken: cancellationToken));
    }
}
