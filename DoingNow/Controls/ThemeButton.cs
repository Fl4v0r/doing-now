using System.ComponentModel;
using System.Drawing.Drawing2D;
using DoingNow.Utilities;

namespace DoingNow.Controls;

public class ThemeButton : Button
{
    private bool hovered;
    private bool pressed;
    private WidgetIcon icon;
    private bool selected;

    public ThemeButton()
    {
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
            ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
        FlatStyle = FlatStyle.Flat;
        FlatAppearance.BorderSize = 0;
        BackColor = Theme.Surface;
        ForeColor = Theme.Text;
        UseVisualStyleBackColor = false;
    }

    [DefaultValue(WidgetIcon.None)]
    public WidgetIcon Icon
    {
        get => icon;
        set { icon = value; Invalidate(); }
    }

    internal void SetSelected(bool value)
    {
        if (selected != value)
        {
            selected = value;
            Invalidate();
        }
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        e.Graphics.Clear(Parent?.BackColor ?? Theme.Background);
        if (Width < 2 || Height < 2)
        {
            return;
        }

        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
        Rectangle bounds = new(0, 0, Width - 1, Height - 1);
        using var path = Theme.Rounded(bounds, LogicalToDeviceUnits(Theme.ButtonRadius));
        Color fill = !Enabled ? BackColor : pressed ? Theme.Border : hovered || selected ? Theme.Hover : BackColor;
        using var brush = new SolidBrush(fill);
        if (fill.A > 0)
        {
            e.Graphics.FillPath(brush, path);
        }

        if (Focused && (ShowFocusCues || IsDefault))
        {
            using var outline = new Pen(Theme.Accent);
            e.Graphics.DrawPath(outline, path);
        }

        Color ink = Enabled ? selected ? Theme.Accent : ForeColor : Theme.Disabled;
        if (icon == WidgetIcon.None)
        {
            TextRenderer.DrawText(e.Graphics, Text, Font, bounds, ink,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis |
                (UseMnemonic ? TextFormatFlags.Default : TextFormatFlags.NoPrefix));
        }
        else
        {
            int size = LogicalToDeviceUnits(Theme.IconSize);
            IconDrawing.Draw(e.Graphics, icon, new Rectangle((Width - size) / 2, (Height - size) / 2, size, size), ink);
        }
    }

    protected override void OnMouseEnter(EventArgs e) { hovered = true; Invalidate(); base.OnMouseEnter(e); }
    protected override void OnMouseLeave(EventArgs e) { hovered = false; Invalidate(); base.OnMouseLeave(e); }
    protected override void OnMouseDown(MouseEventArgs e) { pressed = e.Button == MouseButtons.Left; Invalidate(); base.OnMouseDown(e); }
    protected override void OnMouseUp(MouseEventArgs e) { pressed = false; Invalidate(); base.OnMouseUp(e); }
    protected override void OnMouseCaptureChanged(EventArgs e) { pressed = false; Invalidate(); base.OnMouseCaptureChanged(e); }
    protected override void OnKeyDown(KeyEventArgs e) { if (e.KeyCode == Keys.Space) { pressed = true; Invalidate(); } base.OnKeyDown(e); }
    protected override void OnKeyUp(KeyEventArgs e) { pressed = false; Invalidate(); base.OnKeyUp(e); }
    protected override void OnGotFocus(EventArgs e) { Invalidate(); base.OnGotFocus(e); }
    protected override void OnLostFocus(EventArgs e) { pressed = false; Invalidate(); base.OnLostFocus(e); }
}
