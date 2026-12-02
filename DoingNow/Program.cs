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
            MessageBox.Show("DoingNow가 이미 실행 중입니다. 알림 영역에서 메인 창을 열 수 있습니다.",
                "DoingNow", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
