using System.Text.Json;
using Dapper;
using YoloPilot.Models.Profile;
using YoloPilot.Services.Persistence;

namespace YoloPilot.Services.Profile;

public sealed class UserProfileService : IUserProfileService
{
    private readonly ISqliteConnectionFactory _connectionFactory;

    public UserProfileService(ISqliteConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    public async Task<UserPersonalityProfile> GetAsync(string userId = "default", CancellationToken cancellationToken = default)
    {
        using var connection = _connectionFactory.CreateConnection();
        await connection.OpenAsync(cancellationToken);

        const string sql = "SELECT payload_json FROM user_profiles WHERE user_id = @UserId;";
        var payload = await connection.QuerySingleOrDefaultAsync<string>(new CommandDefinition(sql, new { UserId = userId }, cancellationToken: cancellationToken));

        return payload is null
            ? new UserPersonalityProfile { UserId = userId }
            : JsonSerializer.Deserialize<UserPersonalityProfile>(payload) ?? new UserPersonalityProfile { UserId = userId };
    }

    public async Task SaveAsync(UserPersonalityProfile profile, CancellationToken cancellationToken = default)
    {
        using var connection = _connectionFactory.CreateConnection();
        await connection.OpenAsync(cancellationToken);

        var payload = JsonSerializer.Serialize(profile);
        const string sql = """
            INSERT INTO user_profiles (user_id, payload_json, updated_utc)
            VALUES (@UserId, @PayloadJson, @UpdatedUtc)
            ON CONFLICT(user_id) DO UPDATE SET
                payload_json = excluded.payload_json,
                updated_utc = excluded.updated_utc;
        """;

        await connection.ExecuteAsync(new CommandDefinition(
            sql,
            new
            {
                profile.UserId,
                PayloadJson = payload,
                UpdatedUtc = DateTimeOffset.UtcNow.UtcDateTime
            },
            cancellationToken: cancellationToken));
    }
}
