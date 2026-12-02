namespace DoingNow.Models;

internal sealed record AppSettings(string Nickname = "", ActivityMode Mode = ActivityMode.Automatic)
{
    public AppSettings Normalize()
    {
        return this with
        {
            Nickname = Nickname?.Trim() ?? string.Empty,
            Mode = Enum.IsDefined(Mode) ? Mode : ActivityMode.Automatic
        };
    }
}
