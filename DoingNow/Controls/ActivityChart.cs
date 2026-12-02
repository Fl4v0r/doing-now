using DoingNow.Models;
using DoingNow.Utilities;

namespace DoingNow.Controls;

public sealed class ActivityChart : Control
{
    private const int RowHeight = 52;
    private IReadOnlyList<ProgramUsage> programs = [];

    public ActivityChart()
    {
        DoubleBuffered = true;
        ResizeRedraw = true;
    }

    internal void ShowPrograms(IReadOnlyList<ProgramUsage> usage)
    {
        if (programs.SequenceEqual(usage))
        {
            return;
        }

        programs = usage;
        UpdateHeight();
        Invalidate();
    }

    protected override void OnDpiChangedAfterParent(EventArgs e)
    {
        base.OnDpiChangedAfterParent(e);
        UpdateHeight();
    }

    private void UpdateHeight()
    {
        Height = LogicalToDeviceUnits(24 + RowHeight * Math.Max(1, programs.Count));
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        int margin = LogicalToDeviceUnits(16);
        int barWidth = Math.Max(0, Width - margin * 2);
        if (programs.Count == 0)
        {
            TextRenderer.DrawText(e.Graphics, "선택한 날짜의 활동 기록이 없습니다.", Font, new Point(margin, margin), ForeColor);
            return;
        }

        double maximum = programs[0].Duration.TotalMilliseconds;
        int rowHeight = LogicalToDeviceUnits(RowHeight);
        int valueWidth = LogicalToDeviceUnits(96);
        using var track = new SolidBrush(Color.FromArgb(42, 53, 76));
        using var fill = new SolidBrush(Color.FromArgb(126, 162, 252));
        for (int index = 0; index < programs.Count; index++)
        {
            ProgramUsage program = programs[index];
            int y = margin + rowHeight * index;
            if (y + rowHeight < e.ClipRectangle.Top || y > e.ClipRectangle.Bottom)
            {
                continue;
            }

            int labelWidth = Math.Max(0, barWidth - valueWidth);
            TextRenderer.DrawText(e.Graphics, program.Program, Font,
                new Rectangle(margin, y, labelWidth, LogicalToDeviceUnits(24)), ForeColor,
                TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix);
            TextRenderer.DrawText(e.Graphics, ActivityDisplayText.ForDuration(program.Duration), Font,
                new Rectangle(margin + labelWidth, y, Math.Min(valueWidth, barWidth), LogicalToDeviceUnits(24)),
                ForeColor, TextFormatFlags.Right | TextFormatFlags.NoPrefix);
            int barY = y + LogicalToDeviceUnits(27);
            int barHeight = LogicalToDeviceUnits(9);
            int filledWidth = Math.Min(barWidth, Math.Max(1, (int)(barWidth * program.Duration.TotalMilliseconds / maximum)));
            e.Graphics.FillRectangle(track, margin, barY, barWidth, barHeight);
            e.Graphics.FillRectangle(fill, margin, barY, filledWidth, barHeight);
        }
    }
}
