using System.Text.Json.Serialization;

namespace DoingNow.Models;

internal sealed record ActivityRecord(string Program, DateTimeOffset StartedAt, DateTimeOffset EndedAt)
{
    [JsonIgnore]
    public TimeSpan Duration => EndedAt - StartedAt;

    [JsonIgnore]
    public bool IsOngoing { get; init; }
}

internal sealed record ProgramUsage(string Program, TimeSpan Duration);

internal sealed record ActivityDayReport(
    IReadOnlyList<ActivityRecord> Records, IReadOnlyList<ProgramUsage> Programs, TimeSpan Total);
