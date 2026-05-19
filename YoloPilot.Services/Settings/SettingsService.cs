using System.Text.Json;
using Dapper;
using YoloPilot.Models.Settings;
using YoloPilot.Services.Persistence;

namespace YoloPilot.Services.Settings;

public sealed class SettingsService : ISettingsService
{
    private readonly ISqliteConnectionFactory _connectionFactory;

    public SettingsService(ISqliteConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    public async Task<AppSettingsModel> GetAsync(CancellationToken cancellationToken = default)
    {
        using var connection = _connectionFactory.CreateConnection();
        await connection.OpenAsync(cancellationToken);

        const string sql = "SELECT payload_json FROM app_settings WHERE id = 1;";
        var payload = await connection.QuerySingleOrDefaultAsync<string>(new CommandDefinition(sql, cancellationToken: cancellationToken));

        return payload is null
            ? new AppSettingsModel()
            : JsonSerializer.Deserialize<AppSettingsModel>(payload) ?? new AppSettingsModel();
    }

    public async Task SaveAsync(AppSettingsModel settings, CancellationToken cancellationToken = default)
    {
        using var connection = _connectionFactory.CreateConnection();
        await connection.OpenAsync(cancellationToken);

        var payload = JsonSerializer.Serialize(settings);
        const string sql = """
            INSERT INTO app_settings (id, payload_json, updated_utc)
            VALUES (1, @PayloadJson, @UpdatedUtc)
            ON CONFLICT(id) DO UPDATE SET
                payload_json = excluded.payload_json,
                updated_utc = excluded.updated_utc;
        """;

        await connection.ExecuteAsync(new CommandDefinition(
            sql,
            new
            {
                PayloadJson = payload,
                UpdatedUtc = DateTimeOffset.UtcNow.UtcDateTime
            },
            cancellationToken: cancellationToken));
    }
}
