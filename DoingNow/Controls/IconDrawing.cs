using System.Drawing.Drawing2D;

namespace DoingNow.Controls;

public enum WidgetIcon { None, Pin, Settings, Minimize, Close, Send, Graph, History, Group, Activity, Person }

internal static class IconDrawing
{
    public static void Draw(Graphics graphics, WidgetIcon icon, Rectangle bounds, Color color)
    {
        var state = graphics.Save();
        graphics.TranslateTransform(bounds.X, bounds.Y);
        graphics.ScaleTransform(bounds.Width / 18f, bounds.Height / 18f);
        graphics.SmoothingMode = SmoothingMode.AntiAlias;
        using var pen = new Pen(color, 1.5f) { StartCap = LineCap.Round, EndCap = LineCap.Round, LineJoin = LineJoin.Round };
        void Line(int x1, int y1, int x2, int y2) => graphics.DrawLine(pen, x1, y1, x2, y2);
        void Circle(int x, int y, int size) => graphics.DrawEllipse(pen, x, y, size, size);
        switch (icon)
        {
            case WidgetIcon.Pin:
                graphics.DrawPolygon(pen, [new Point(9, 2), new Point(15, 8), new Point(12, 9), new Point(10, 14),
                    new Point(4, 8), new Point(9, 6)]);
                Line(7, 11, 2, 16);
                break;
            case WidgetIcon.Settings:
                graphics.DrawPolygon(pen, [new Point(7, 2), new Point(11, 2), new Point(12, 4),
                    new Point(15, 4), new Point(16, 7), new Point(14, 9), new Point(16, 11), new Point(15, 14),
                    new Point(12, 14), new Point(11, 16), new Point(7, 16), new Point(6, 14),
                    new Point(3, 14), new Point(2, 11), new Point(4, 9), new Point(2, 7), new Point(3, 4), new Point(6, 4)]);
                Circle(6, 6, 6);
                break;
            case WidgetIcon.Minimize:
                Line(4, 10, 14, 10);
                break;
            case WidgetIcon.Close:
                Line(4, 4, 14, 14); Line(14, 4, 4, 14);
                break;
            case WidgetIcon.Send:
                graphics.DrawPolygon(pen, [new Point(2, 7), new Point(16, 2), new Point(11, 16), new Point(8, 10)]);
                Line(8, 10, 15, 3);
                break;
            case WidgetIcon.Graph:
                Line(4, 15, 4, 9); Line(9, 15, 9, 3); Line(14, 15, 14, 6);
                break;
            case WidgetIcon.History:
                graphics.DrawArc(pen, 2, 2, 14, 14, 220, 312);
                Line(2, 3, 2, 7); Line(2, 7, 6, 7); Line(9, 5, 9, 9); Line(9, 9, 12, 11);
                break;
            case WidgetIcon.Group:
                Circle(3, 3, 5); Circle(11, 4, 4);
                graphics.DrawArc(pen, 1, 9, 10, 10, 180, 180);
                graphics.DrawArc(pen, 10, 10, 7, 8, 195, 165);
                break;
            case WidgetIcon.Person:
                Circle(6, 2, 6);
                graphics.DrawArc(pen, 3, 10, 12, 10, 180, 180);
                break;
            case WidgetIcon.Activity:
                graphics.DrawLines(pen, [new Point(1, 9), new Point(5, 9), new Point(8, 3),
                    new Point(10, 15), new Point(13, 9), new Point(17, 9)]);
                break;
        }
        graphics.Restore(state);
    }
}
