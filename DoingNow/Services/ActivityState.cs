using System.Diagnostics;
using System.Globalization;
using DoingNow.Models;

namespace DoingNow.Services;

internal sealed class ActivityState
{
    public const int MessageLimit = 60;

    private static readonly Dictionary<string, string> ProgramNames = new(StringComparer.OrdinalIgnoreCase)
    {
        ["chrome"] = "Google Chrome",
        ["msedge"] = "Microsoft Edge",
        ["firefox"] = "Mozilla Firefox",
        ["explorer"] = "파일 탐색기",
        ["devenv"] = "Visual Studio",
        ["Code"] = "Visual Studio Code",
        ["WINWORD"] = "Microsoft Word",
        ["EXCEL"] = "Microsoft Excel",
        ["POWERPNT"] = "Microsoft PowerPoint",
        ["notepad"] = "메모장",
        ["WindowsTerminal"] = "Windows Terminal"
    };

    private readonly Stopwatch activityClock = new();
    private string? processName;
    private string? manualActivity;

    public event EventHandler? Changed;

    public ActivityMode Mode { get; private set; } = ActivityMode.Automatic;
    public bool IsAway { get; private set; }
    public string? ActivityName { get; private set; }
    public string Message { get; private set; } = string.Empty;
    public TimeSpan Elapsed => activityClock.Elapsed;

    public void Reset()
    {
        manualActivity = null;
        processName = null;
        Mode = ActivityMode.Automatic;
        Message = string.Empty;
        SetActivity(null, false);
    }

    public void SetMode(ActivityMode mode)
    {
        if (Mode == mode)
        {
            return;
        }

        Mode = mode;
        processName = null;
        SetActivity(mode == ActivityMode.Manual ? manualActivity : null, false);
    }

    public void ApplyAutomatic(string? detectedProcess, bool isAway)
    {
        if (Mode != ActivityMode.Automatic)
        {
            return;
        }

        string? nextProcess = isAway ? null : detectedProcess;
        if (IsAway == isAway && StringComparer.OrdinalIgnoreCase.Equals(processName, nextProcess))
        {
            return;
        }

        processName = nextProcess;
        string? name = nextProcess;
        if (nextProcess is not null && ProgramNames.TryGetValue(nextProcess, out string? friendlyName))
        {
            name = friendlyName;
        }
        SetActivity(name, isAway);
    }

    public void SetManualActivity(string text)
    {
        string activity = text.Trim();
        if (Mode != ActivityMode.Manual || activity.Length == 0 || manualActivity == activity)
        {
            return;
        }

        manualActivity = activity;
        SetActivity(activity, false);
    }

    public static bool IsValidMessage(string message)
    {
        return new StringInfo(message).LengthInTextElements <= MessageLimit;
    }

    public void SetMessage(string message)
    {
        if (Message != message && IsValidMessage(message))
        {
            Message = message;
            Changed?.Invoke(this, EventArgs.Empty);
        }
    }

    private void SetActivity(string? name, bool isAway)
    {
        ActivityName = name;
        IsAway = isAway;
        activityClock.Reset();
        if (name is not null)
        {
            activityClock.Start();
        }
        Changed?.Invoke(this, EventArgs.Empty);
    }
}
