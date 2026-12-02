using DoingNow.Models;

namespace DoingNow.Services;

internal sealed class ActivityHistoryService(LocalStorageService storage, TimeZoneInfo timeZone)
{
    private static readonly TimeSpan MaximumSampleGap = TimeSpan.FromSeconds(10);
    private List<ActivityRecord> records = (storage.Load<List<ActivityRecord>>() ?? [])
        .Where(record => record is not null && !string.IsNullOrWhiteSpace(record.Program) &&
            record.EndedAt > record.StartedAt)
        .ToList();
    private string? activeProgram;
    private DateTimeOffset startedAt;
    private DateTimeOffset? lastObservedAt;
    private bool pendingSave;

    public bool SaveFailed { get; private set; }

    public void Observe(string? program, DateTimeOffset now, TimeSpan awayOverrun = default)
    {
        bool interrupted = lastObservedAt is DateTimeOffset last &&
            (now < last || now - last > MaximumSampleGap);
        DateTimeOffset end = interrupted ? lastObservedAt!.Value : now;
        if (awayOverrun > TimeSpan.Zero && now - awayOverrun < end)
        {
            end = now - awayOverrun;
        }

        if (activeProgram is not null &&
            (interrupted || !string.Equals(activeProgram, program, StringComparison.OrdinalIgnoreCase)))
        {
            CloseActive(end);
        }

        if (activeProgram is null && program is not null)
        {
            activeProgram = program;
            startedAt = now;
        }

        lastObservedAt = now;
        Flush();
    }

    public bool Finish(DateTimeOffset now)
    {
        Observe(null, now);
        return !SaveFailed;
    }

    public DateOnly GetLocalDate(DateTimeOffset time)
    {
        return DateOnly.FromDateTime(TimeZoneInfo.ConvertTime(time, timeZone).DateTime);
    }

    public ActivityDayReport GetDayReport(DateOnly day, DateTimeOffset now)
    {
        var (start, end) = GetDayRange(day);
        var daily = new List<ActivityRecord>();
        foreach (ActivityRecord record in GetRecords(now))
        {
            DateTimeOffset begin = record.StartedAt < start ? start : record.StartedAt;
            DateTimeOffset finish = record.EndedAt > end ? end : record.EndedAt;
            if (finish > begin)
            {
                daily.Add(record with { StartedAt = begin, EndedAt = finish, IsOngoing = record.IsOngoing && finish < end });
            }
        }

        return Summarize(daily);
    }

    public ActivityDayReport GetTotalReport(DateTimeOffset now)
    {
        return Summarize(GetRecords(now));
    }

    private IEnumerable<ActivityRecord> GetRecords(DateTimeOffset now)
    {
        return activeProgram is not null && now > startedAt
            ? records.Append(new ActivityRecord(activeProgram, startedAt, now) { IsOngoing = true })
            : records;
    }

    private static ActivityDayReport Summarize(IEnumerable<ActivityRecord> entries)
    {
        ActivityRecord[] sorted = entries.OrderByDescending(record => record.StartedAt).ToArray();
        ProgramUsage[] programs = sorted.GroupBy(record => record.Program, StringComparer.OrdinalIgnoreCase)
            .Select(group => new ProgramUsage(group.Key, TimeSpan.FromTicks(group.Sum(record => record.Duration.Ticks))))
            .OrderByDescending(program => program.Duration)
            .ThenBy(program => program.Program, StringComparer.OrdinalIgnoreCase)
            .ToArray();
        return new ActivityDayReport(
            sorted,
            programs,
            TimeSpan.FromTicks(programs.Sum(program => program.Duration.Ticks)));
    }

    public bool DeleteDay(DateOnly day, DateTimeOffset now)
    {
        var (start, end) = GetDayRange(day);
        var remaining = new List<ActivityRecord>();
        foreach (ActivityRecord record in records)
        {
            KeepOutsideDay(remaining, record, start, end);
        }

        DateTimeOffset nextStart = startedAt;
        if (activeProgram is not null && startedAt < end && now > start)
        {
            // 진행 중인 기록에서 삭제 날짜 이전의 부분만 확정하고 남은 시간은 새로 센다.
            if (startedAt < start)
            {
                remaining.Add(new ActivityRecord(activeProgram, startedAt, start));
            }
            nextStart = now < end ? now : end;
        }

        if (!storage.TrySave(remaining))
        {
            return false;
        }

        records = remaining;
        startedAt = nextStart;
        pendingSave = false;
        SaveFailed = false;
        return true;
    }

    private static void KeepOutsideDay(List<ActivityRecord> remaining, ActivityRecord record,
        DateTimeOffset start, DateTimeOffset end)
    {
        if (record.EndedAt <= start || record.StartedAt >= end)
        {
            remaining.Add(record);
            return;
        }

        if (record.StartedAt < start)
        {
            remaining.Add(record with { EndedAt = start });
        }
        if (record.EndedAt > end)
        {
            remaining.Add(record with { StartedAt = end });
        }
    }

    private (DateTimeOffset Start, DateTimeOffset End) GetDayRange(DateOnly day)
    {
        DateTime start = day.ToDateTime(TimeOnly.MinValue);
        DateTime end = start.AddDays(1);
        return (new DateTimeOffset(start, timeZone.GetUtcOffset(start)),
            new DateTimeOffset(end, timeZone.GetUtcOffset(end)));
    }

    private void CloseActive(DateTimeOffset end)
    {
        if (activeProgram is not null && end > startedAt)
        {
            records.Add(new ActivityRecord(activeProgram, startedAt, end));
            pendingSave = true;
        }

        activeProgram = null;
    }

    private void Flush()
    {
        if (pendingSave)
        {
            SaveFailed = !storage.TrySave(records);
            pendingSave = SaveFailed;
        }
    }
}
