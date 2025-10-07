public class LogEvent
{
    public long Id { get; set; }
    public DateTime UtcTimestamp { get; set; } = DateTime.UtcNow;
    public string Level { get; set; } = "Information";
    public string Source { get; set; } = "App";
    public string Message { get; set; } = default!;
    public string? Exception { get; set; }
    public string? DataJson { get; set; }
}
