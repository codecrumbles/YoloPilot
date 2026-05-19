using Microsoft.Data.Sqlite;
using Microsoft.Extensions.Options;
using YoloPilot.Services.Options;

namespace YoloPilot.Services.Persistence;

public sealed class SqliteConnectionFactory : ISqliteConnectionFactory
{
    private readonly StorageOptions _options;

    public SqliteConnectionFactory(IOptions<StorageOptions> options)
    {
        _options = options.Value;
    }

    public SqliteConnection CreateConnection()
    {
        return new SqliteConnection(_options.ConnectionString);
    }
}
