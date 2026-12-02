using System.Drawing.Drawing2D;
using DoingNow.Utilities;

namespace DoingNow.Controls;

public sealed class SurfaceCard : Panel
{
    public SurfaceCard()
    {
        DoubleBuffered = true;
        ResizeRedraw = true;
        BackColor = Theme.Surface;
    }

    protected override void OnPaintBackground(PaintEventArgs e)
    {
        e.Graphics.Clear(Parent?.BackColor ?? Theme.Background);
        if (Width == 0 || Height == 0) return;

        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
        using var path = Theme.Rounded(ClientRectangle, LogicalToDeviceUnits(Theme.CardRadius));
        using var fill = new SolidBrush(BackColor);
        e.Graphics.FillPath(fill, path);
    }
}
