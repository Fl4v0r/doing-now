using DoingNow.Forms;

namespace DoingNow;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();
        using var instance = new Mutex(true, @"Local\DoingNow.WinForms", out bool created);
        if (!created)
        {
            PromptDialog.Alert(null, "DoingNow", "이미 실행 중입니다. 알림 영역에서 위젯을 다시 열 수 있습니다.");
            return;
        }

        try
        {
            using var main = new MainForm();
            Application.Run(main);
        }
        finally
        {
            instance.ReleaseMutex();
        }
    }
}
