// File: Infrastructure/Repositories/SqliteCourseRepository.cs
// Purpose: SQLite-backed course repository implementation.
// Date: 2026-07-03

using System.Globalization;
using Microsoft.Data.Sqlite;
using Sasd.TrainingControl.Application.Courses;
using Sasd.TrainingControl.Domain.Entities;
using Sasd.TrainingControl.Domain.Enums;
using Sasd.TrainingControl.Infrastructure.Persistence;

namespace Sasd.TrainingControl.Infrastructure.Repositories;

public sealed class SqliteCourseRepository : ICourseRepository
{
    private readonly SqliteConnectionFactory _connectionFactory;

    public SqliteCourseRepository(SqliteConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    public async Task AddAsync(Course course, CancellationToken cancellationToken = default)
    {
        await using var connection = _connectionFactory.CreateConnection();
        await connection.OpenAsync(cancellationToken).ConfigureAwait(false);
        await using var command = connection.CreateCommand();
        command.CommandText = """
INSERT INTO courses (
    title, provider_id, provider_name_snapshot, main_url, description, category,
    status, priority, progress_percent, estimated_hours, logged_hours,
    start_date, completed_date, internal_comment, created_at_utc, updated_at_utc)
VALUES (
    $title, $provider_id, $provider_name_snapshot, $main_url, $description, $category,
    $status, $priority, $progress_percent, $estimated_hours, $logged_hours,
    $start_date, $completed_date, $internal_comment, $created_at_utc, $updated_at_utc);
SELECT last_insert_rowid();
""";
        AddCourseParameters(command, course);
        var id = (long)(await command.ExecuteScalarAsync(cancellationToken).ConfigureAwait(false) ?? 0L);
        course.AssignIdentity(id);
    }

    public async Task UpdateAsync(Course course, CancellationToken cancellationToken = default)
    {
        await using var connection = _connectionFactory.CreateConnection();
        await connection.OpenAsync(cancellationToken).ConfigureAwait(false);
        await using var command = connection.CreateCommand();
        command.CommandText = """
UPDATE courses SET
    title = $title,
    provider_id = $provider_id,
    provider_name_snapshot = $provider_name_snapshot,
    main_url = $main_url,
    description = $description,
    category = $category,
    status = $status,
    priority = $priority,
    progress_percent = $progress_percent,
    estimated_hours = $estimated_hours,
    logged_hours = $logged_hours,
    start_date = $start_date,
    completed_date = $completed_date,
    internal_comment = $internal_comment,
    updated_at_utc = $updated_at_utc
WHERE id = $id;
""";
        AddCourseParameters(command, course);
        command.Parameters.AddWithValue("$id", course.Id);
        await command.ExecuteNonQueryAsync(cancellationToken).ConfigureAwait(false);
    }

    public async Task<Course?> GetByIdAsync(long id, CancellationToken cancellationToken = default)
    {
        await using var connection = _connectionFactory.CreateConnection();
        await connection.OpenAsync(cancellationToken).ConfigureAwait(false);
        await using var command = connection.CreateCommand();
        command.CommandText = "SELECT * FROM courses WHERE id = $id;";
        command.Parameters.AddWithValue("$id", id);
        await using var reader = await command.ExecuteReaderAsync(cancellationToken).ConfigureAwait(false);
        return await reader.ReadAsync(cancellationToken).ConfigureAwait(false) ? MapCourse(reader) : null;
    }

    public async Task<IReadOnlyList<Course>> SearchAsync(CourseSearchCriteria criteria, CancellationToken cancellationToken = default)
    {
        await using var connection = _connectionFactory.CreateConnection();
        await connection.OpenAsync(cancellationToken).ConfigureAwait(false);
        await using var command = connection.CreateCommand();

        var where = new List<string>();
        if (!string.IsNullOrWhiteSpace(criteria.SearchText))
        {
            where.Add("(title LIKE $search OR description LIKE $search OR provider_name_snapshot LIKE $search OR category LIKE $search)");
            command.Parameters.AddWithValue("$search", $"%{criteria.SearchText.Trim()}%");
        }

        if (criteria.Status is not null)
        {
            where.Add("status = $status");
            command.Parameters.AddWithValue("$status", (int)criteria.Status.Value);
        }

        if (criteria.Priority is not null)
        {
            where.Add("priority = $priority");
            command.Parameters.AddWithValue("$priority", (int)criteria.Priority.Value);
        }

        if (!string.IsNullOrWhiteSpace(criteria.Category))
        {
            where.Add("category = $category");
            command.Parameters.AddWithValue("$category", criteria.Category.Trim());
        }

        var whereSql = where.Count == 0 ? string.Empty : "WHERE " + string.Join(" AND ", where);
        command.CommandText = $"SELECT * FROM courses {whereSql} ORDER BY priority DESC, updated_at_utc DESC LIMIT $limit;";
        command.Parameters.AddWithValue("$limit", Math.Clamp(criteria.MaxResults, 1, 1000));

        var result = new List<Course>();
        await using var reader = await command.ExecuteReaderAsync(cancellationToken).ConfigureAwait(false);
        while (await reader.ReadAsync(cancellationToken).ConfigureAwait(false))
        {
            result.Add(MapCourse(reader));
        }

        return result;
    }

    public async Task<DashboardSummaryDto> GetDashboardSummaryAsync(CancellationToken cancellationToken = default)
    {
        await using var connection = _connectionFactory.CreateConnection();
        await connection.OpenAsync(cancellationToken).ConfigureAwait(false);
        await using var command = connection.CreateCommand();
        command.CommandText = """
SELECT
    COUNT(*) AS course_count,
    SUM(CASE WHEN status = 0 THEN 1 ELSE 0 END) AS planned_count,
    SUM(CASE WHEN status = 1 THEN 1 ELSE 0 END) AS in_progress_count,
    SUM(CASE WHEN status = 3 THEN 1 ELSE 0 END) AS completed_count,
    COALESCE(SUM(logged_hours), 0) AS logged_hours,
    SUM(CASE WHEN priority >= 2 THEN 1 ELSE 0 END) AS high_priority_count
FROM courses;
""";
        await using var reader = await command.ExecuteReaderAsync(cancellationToken).ConfigureAwait(false);
        if (!await reader.ReadAsync(cancellationToken).ConfigureAwait(false))
        {
            return new DashboardSummaryDto(0, 0, 0, 0, 0, 0);
        }

        return new DashboardSummaryDto(
            reader.GetInt32(reader.GetOrdinal("course_count")),
            reader.GetInt32(reader.GetOrdinal("planned_count")),
            reader.GetInt32(reader.GetOrdinal("in_progress_count")),
            reader.GetInt32(reader.GetOrdinal("completed_count")),
            reader.GetDouble(reader.GetOrdinal("logged_hours")),
            reader.GetInt32(reader.GetOrdinal("high_priority_count")));
    }

    private static void AddCourseParameters(SqliteCommand command, Course course)
    {
        command.Parameters.AddWithValue("$title", course.Title);
        command.Parameters.AddWithValue("$provider_id", ToDb(course.ProviderId));
        command.Parameters.AddWithValue("$provider_name_snapshot", ToDb(course.ProviderNameSnapshot));
        command.Parameters.AddWithValue("$main_url", ToDb(course.MainUrl));
        command.Parameters.AddWithValue("$description", ToDb(course.Description));
        command.Parameters.AddWithValue("$category", ToDb(course.Category));
        command.Parameters.AddWithValue("$status", (int)course.Status);
        command.Parameters.AddWithValue("$priority", (int)course.Priority);
        command.Parameters.AddWithValue("$progress_percent", course.ProgressPercent);
        command.Parameters.AddWithValue("$estimated_hours", ToDb(course.EstimatedHours));
        command.Parameters.AddWithValue("$logged_hours", course.LoggedHours);
        command.Parameters.AddWithValue("$start_date", ToDb(course.StartDate));
        command.Parameters.AddWithValue("$completed_date", ToDb(course.CompletedDate));
        command.Parameters.AddWithValue("$internal_comment", ToDb(course.InternalComment));
        command.Parameters.AddWithValue("$created_at_utc", course.CreatedAtUtc.ToString("O", CultureInfo.InvariantCulture));
        command.Parameters.AddWithValue("$updated_at_utc", course.UpdatedAtUtc.ToString("O", CultureInfo.InvariantCulture));
    }

    private static Course MapCourse(SqliteDataReader reader)
    {
        return Course.Rehydrate(
            reader.GetInt64(reader.GetOrdinal("id")),
            GetString(reader, "title")!,
            GetNullableLong(reader, "provider_id"),
            GetString(reader, "provider_name_snapshot"),
            GetString(reader, "main_url"),
            GetString(reader, "description"),
            GetString(reader, "category"),
            (CourseStatus)GetInt32(reader, "status"),
            (Priority)GetInt32(reader, "priority"),
            GetInt32(reader, "progress_percent"),
            GetNullableDouble(reader, "estimated_hours"),
            GetDouble(reader, "logged_hours"),
            GetDateOnly(reader, "start_date"),
            GetDateOnly(reader, "completed_date"),
            GetString(reader, "internal_comment"),
            DateTime.Parse(GetString(reader, "created_at_utc")!, CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind),
            DateTime.Parse(GetString(reader, "updated_at_utc")!, CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind));
    }

    private static object ToDb(object? value) => value ?? DBNull.Value;
    private static object ToDb(DateOnly? value) => value?.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture) ?? (object)DBNull.Value;
    private static string? GetString(SqliteDataReader reader, string name) => reader.IsDBNull(reader.GetOrdinal(name)) ? null : reader.GetString(reader.GetOrdinal(name));
    private static int GetInt32(SqliteDataReader reader, string name) => reader.GetInt32(reader.GetOrdinal(name));
    private static double GetDouble(SqliteDataReader reader, string name) => reader.GetDouble(reader.GetOrdinal(name));
    private static long? GetNullableLong(SqliteDataReader reader, string name) => reader.IsDBNull(reader.GetOrdinal(name)) ? null : reader.GetInt64(reader.GetOrdinal(name));
    private static double? GetNullableDouble(SqliteDataReader reader, string name) => reader.IsDBNull(reader.GetOrdinal(name)) ? null : reader.GetDouble(reader.GetOrdinal(name));
    private static DateOnly? GetDateOnly(SqliteDataReader reader, string name)
    {
        var value = GetString(reader, name);
        return value is null ? null : DateOnly.ParseExact(value, "yyyy-MM-dd", CultureInfo.InvariantCulture);
    }
}
