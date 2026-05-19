using Microsoft.Data.Sqlite;

namespace YoloPilot.Services.Persistence;

public interface ISqliteConnectionFactory
{
    SqliteConnection CreateConnection();
}
