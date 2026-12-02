using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.InteropServices;

namespace DoingNow.Services;

internal sealed class ActivityDetectionService
{
    private const uint IdleMilliseconds = 5 * 60 * 1000;

    public (string? ProcessName, bool IsAway, TimeSpan AwayOverrun) Detect()
    {
        var input = new LastInputInfo { Size = (uint)Marshal.SizeOf<LastInputInfo>() };
        if (GetLastInputInfo(ref input))
        {
            // 부호 없는 뺄셈으로 32비트 시스템 틱의 순환을 처리한다.
            uint elapsed = unchecked((uint)Environment.TickCount - input.Tick);
            if (elapsed >= IdleMilliseconds && elapsed <= int.MaxValue)
            {
                return (null, true, TimeSpan.FromMilliseconds(elapsed - IdleMilliseconds));
            }
        }

        IntPtr window = GetForegroundWindow();
        if (window == IntPtr.Zero || GetWindowThreadProcessId(window, out uint processId) == 0 ||
            processId == 0 || processId == Environment.ProcessId)
        {
            return (null, false, TimeSpan.Zero);
        }

        try
        {
            using Process process = Process.GetProcessById((int)processId);
            return (process.ProcessName, false, TimeSpan.Zero);
        }
        catch (Exception ex) when (ex is ArgumentException or InvalidOperationException or Win32Exception)
        {
            return (null, false, TimeSpan.Zero);
        }
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct LastInputInfo
    {
        public uint Size;
        public uint Tick;
    }

    [DllImport("user32.dll", ExactSpelling = true)]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool GetLastInputInfo(ref LastInputInfo info);

    [DllImport("user32.dll", ExactSpelling = true)]
    private static extern IntPtr GetForegroundWindow();

    [DllImport("user32.dll", ExactSpelling = true)]
    private static extern uint GetWindowThreadProcessId(IntPtr window, out uint processId);
}
