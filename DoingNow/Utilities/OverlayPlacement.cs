using System.Drawing;

namespace DoingNow.Utilities;

internal static class OverlayPlacement
{
    public static Rectangle Fit(Rectangle workingArea, Size size, Point? requestedLocation = null, int margin = 0)
    {
        int width = Math.Min(size.Width, workingArea.Width);
        int height = Math.Min(size.Height, workingArea.Height);
        int rightmost = workingArea.Right - width;
        int bottommost = workingArea.Bottom - height;
        Point requested = requestedLocation ?? new Point(rightmost - margin, bottommost - margin);

        return new Rectangle(
            Math.Clamp(requested.X, workingArea.Left, rightmost),
            Math.Clamp(requested.Y, workingArea.Top, bottommost),
            width,
            height);
    }
}
