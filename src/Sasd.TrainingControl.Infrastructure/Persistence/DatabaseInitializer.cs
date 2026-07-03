// File: Infrastructure/Persistence/DatabaseInitializer.cs
// Purpose: Creates the initial SQLite schema. Later versions should migrate incrementally.
// Date: 2026-07-03

using Microsoft.Data.Sqlite;
using Sasd.TrainingControl.Application.Abstractions;

namespace Sasd.TrainingControl.Infrastructure.Persistence;

public sealed class DatabaseInitializer : IApplicationDatabaseInitializer
{
    private readonly IAppPathService _paths;
    private readonly SqliteConnectionFactory _connectionFactory;
    private readonly IAppLogger _logger;

    public DatabaseInitializer(IAppPathService paths, SqliteConnectionFactory connectionFactory, IAppLogger logger)
    {
        _paths = paths;
        _connectionFactory = connectionFactory;
        _logger = logger;
    }

    public async Task InitializeAsync(CancellationToken cancellationToken = default)
    {
        _paths.EnsureDirectories();
        await using var connection = _connectionFactory.CreateConnection();
        await connection.OpenAsync(cancellationToken).ConfigureAwait(false);

        await ExecuteNonQueryAsync(connection, "PRAGMA foreign_keys = ON;", cancellationToken).ConfigureAwait(false);
        await ExecuteNonQueryAsync(connection, SchemaSql, cancellationToken).ConfigureAwait(false);
        _logger.Information("SQLite database initialized.");
    }

    private static async Task ExecuteNonQueryAsync(SqliteConnection connection, string sql, CancellationToken cancellationToken)
    {
        await using var command = connection.CreateCommand();
        command.CommandText = sql;
        await command.ExecuteNonQueryAsync(cancellationToken).ConfigureAwait(false);
    }

    private const string SchemaSql = """
CREATE TABLE IF NOT EXISTS app_metadata (
    key TEXT PRIMARY KEY,
    value TEXT NOT NULL
);

INSERT OR IGNORE INTO app_metadata(key, value) VALUES ('schema_version', '1');

CREATE TABLE IF NOT EXISTS courses (
    id INTEGER PRIMARY KEY AUTOINCREMENT,
    title TEXT NOT NULL,
    provider_id INTEGER NULL,
    provider_name_snapshot TEXT NULL,
    main_url TEXT NULL,
    description TEXT NULL,
    category TEXT NULL,
    status INTEGER NOT NULL,
    priority INTEGER NOT NULL,
    progress_percent INTEGER NOT NULL,
    estimated_hours REAL NULL,
    logged_hours REAL NOT NULL,
    start_date TEXT NULL,
    completed_date TEXT NULL,
    internal_comment TEXT NULL,
    created_at_utc TEXT NOT NULL,
    updated_at_utc TEXT NOT NULL
);

CREATE INDEX IF NOT EXISTS ix_courses_status ON courses(status);
CREATE INDEX IF NOT EXISTS ix_courses_priority ON courses(priority);
CREATE INDEX IF NOT EXISTS ix_courses_category ON courses(category);

CREATE TABLE IF NOT EXISTS providers (
    id INTEGER PRIMARY KEY AUTOINCREMENT,
    name TEXT NOT NULL UNIQUE,
    website_url TEXT NULL,
    notes TEXT NULL,
    created_at_utc TEXT NOT NULL,
    updated_at_utc TEXT NOT NULL
);

CREATE TABLE IF NOT EXISTS learning_links (
    id INTEGER PRIMARY KEY AUTOINCREMENT,
    course_id INTEGER NULL REFERENCES courses(id) ON DELETE SET NULL,
    title TEXT NOT NULL,
    url TEXT NOT NULL,
    kind INTEGER NOT NULL,
    comment TEXT NULL,
    tags TEXT NULL,
    is_archived INTEGER NOT NULL DEFAULT 0,
    created_at_utc TEXT NOT NULL,
    updated_at_utc TEXT NOT NULL
);
""";
}
