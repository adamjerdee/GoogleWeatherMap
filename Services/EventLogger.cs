using System.Text.Json;
using Microsoft.EntityFrameworkCore; // <-- IMPORTANT for IDbContextFactory<>

public interface IEventLogger
{
    Task LogAsync(string level, string message, object? data = null, string? source = null, Exception? ex = null, CancellationToken ct = default);
    Task InfoAsync(string message, object? data = null, string? source = null, CancellationToken ct = default)
        => LogAsync("Information", message, data, source, null, ct);
    Task ErrorAsync(string message, Exception? ex = null, object? data = null, string? source = null, CancellationToken ct = default)
        => LogAsync("Error", message, data, source, ex, ct);
}

public class EventLogger : IEventLogger
{
    private readonly AppDbContext _db;
    public EventLogger(AppDbContext db) => _db = db;

    public async Task LogAsync(string level, string message, object? data = null, string? source = null, Exception? ex = null, CancellationToken ct = default)
    {
        var row = new LogEvent
        {
            Level = level,
            Source = source ?? "App",
            Message = message,
            Exception = ex?.ToString(),
            UtcTimestamp = DateTime.UtcNow,
            DataJson = data is null ? null : JsonSerializer.Serialize(data)
        };
        _db.LogEvents.Add(row);
        await _db.SaveChangesAsync();
    }
}
