// File: Infrastructure/ImportExport/CourseJsonExportService.cs
// Purpose: JSON export helper for course lists.
// Date: 2026-07-03

using System.Text.Json;
using Sasd.TrainingControl.Application.Abstractions;
using Sasd.TrainingControl.Application.Courses;

namespace Sasd.TrainingControl.Infrastructure.ImportExport;

public sealed class CourseJsonExportService
{
    private readonly IAppPathService _paths;
    private readonly IAppLogger _logger;

    public CourseJsonExportService(IAppPathService paths, IAppLogger logger)
    {
        _paths = paths;
        _logger = logger;
    }

    public async Task<string> ExportAsync(IReadOnlyList<CourseDto> courses, CancellationToken cancellationToken = default)
    {
        Directory.CreateDirectory(Path.Combine(_paths.ExportDirectory, "json"));
        var file = Path.Combine(_paths.ExportDirectory, "json", $"courses-{DateTime.UtcNow:yyyyMMdd-HHmmss}.json");
        var payload = new
        {
            schemaVersion = 1,
            product = "SASD-Training-Control",
            exportedAtUtc = DateTime.UtcNow,
            data = new { courses }
        };

        await using var stream = File.Create(file);
        await JsonSerializer.SerializeAsync(stream, payload, new JsonSerializerOptions { WriteIndented = true }, cancellationToken).ConfigureAwait(false);
        _logger.Information($"Exported {courses.Count} courses to JSON.");
        return file;
    }
}
