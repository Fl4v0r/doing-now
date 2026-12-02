using System.Drawing.Drawing2D;

namespace DoingNow.Utilities;

internal static class Theme
{
    public const string FontFamily = "Segoe UI";
    public const int WindowRadius = 16;
    public const int DialogRadius = 12;
    public const int CardRadius = 10;
    public const int InputRadius = 8;
    public const int ButtonRadius = 6;
    public const int Inset = 16;
    public const int WidgetWidth = 340;
    public const int WidgetHeight = 432;
    public const int MemberGap = 12;
    public const int AvatarSize = 40;
    public const int IconSize = 17;

    public static readonly Color Background = Color.FromArgb(29, 31, 35);
    public static readonly Color Surface = Color.FromArgb(41, 44, 50);
    public static readonly Color Hover = Color.FromArgb(52, 55, 64);
    public static readonly Color Border = Color.FromArgb(52, 54, 60);
    public static readonly Color Text = Color.FromArgb(244, 244, 245);
    public static readonly Color Secondary = Color.FromArgb(161, 161, 170);
    public static readonly Color Accent = Color.FromArgb(165, 180, 252);
    public static readonly Color Online = Color.FromArgb(107, 198, 154);
    public static readonly Color Disabled = Color.FromArgb(121, 123, 134);
    public static readonly Color Danger = Color.FromArgb(255, 174, 180);
    public static readonly Color DangerSurface = Color.FromArgb(66, 43, 52);

    public static GraphicsPath Rounded(Rectangle bounds, int radius)
    {
        var path = new GraphicsPath();
        if (bounds.Width <= 0 || bounds.Height <= 0)
        {
            return path;
        }

        int diameter = Math.Clamp(radius * 2, 0, Math.Min(bounds.Width, bounds.Height));
        if (diameter < 2)
        {
            path.AddRectangle(bounds);
            return path;
        }

        path.AddArc(bounds.X, bounds.Y, diameter, diameter, 180, 90);
        path.AddArc(bounds.Right - diameter, bounds.Y, diameter, diameter, 270, 90);
        path.AddArc(bounds.Right - diameter, bounds.Bottom - diameter, diameter, diameter, 0, 90);
        path.AddArc(bounds.X, bounds.Bottom - diameter, diameter, diameter, 90, 90);
        path.CloseFigure();
        return path;
    }
}
