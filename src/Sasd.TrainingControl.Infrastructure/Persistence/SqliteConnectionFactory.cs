// File: Infrastructure/Persistence/SqliteConnectionFactory.cs
// Purpose: Creates SQLite connections for the local-first database.
// Date: 2026-07-03

using Microsoft.Data.Sqlite;
using Sasd.TrainingControl.Application.Abstractions;

namespace Sasd.TrainingControl.Infrastructure.Persistence;

public sealed class SqliteConnectionFactory
{
    private readonly IAppPathService _paths;

    public SqliteConnectionFactory(IAppPathService paths)
    {
        _paths = paths;
    }

    public SqliteConnection CreateConnection()
    {
        Directory.CreateDirectory(_paths.DataDirectory);
        var builder = new SqliteConnectionStringBuilder
        {
            DataSource = _paths.DatabasePath,
            Mode = SqliteOpenMode.ReadWriteCreate,
            Cache = SqliteCacheMode.Shared
        };

        return new SqliteConnection(builder.ToString());
    }
}
