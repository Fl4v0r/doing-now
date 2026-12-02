using DoingNow.Models;
using DoingNow.Services;

namespace DoingNow.Utilities;

internal static class ActivityDisplayText
{
    public static string ForActivity(ActivityState state)
    {
        return state.ActivityName ?? (state.Mode switch
        {
            ActivityMode.Hidden => "표시 꺼짐",
            ActivityMode.Manual => "활동을 입력하세요",
            _ => state.IsAway ? "자리 비움" : "감지 대기 중"
        });
    }

    public static string ForMessage(ActivityState state)
    {
        return state.Message.Length == 0 ? "등록된 한마디 없음" : state.Message;
    }

    public static string ForDuration(TimeSpan elapsed)
    {
        return $"{(long)elapsed.TotalHours:00}:{elapsed.Minutes:00}:{elapsed.Seconds:00}";
    }
}
