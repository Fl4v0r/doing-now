using System.Drawing.Drawing2D;
using DoingNow.Utilities;

namespace DoingNow.Controls;

public sealed class ThemeComboBox : ComboBox
{
    public ThemeComboBox()
    {
        DrawMode = DrawMode.OwnerDrawFixed;
        DropDownStyle = ComboBoxStyle.DropDownList;
        FlatStyle = FlatStyle.Flat;
        BackColor = Theme.Surface;
        ForeColor = Theme.Text;
    }

    protected override void OnFontChanged(EventArgs e) { base.OnFontChanged(e); UpdateItemHeight(); }
    protected override void OnDpiChangedAfterParent(EventArgs e) { base.OnDpiChangedAfterParent(e); UpdateItemHeight(); }

    private void UpdateItemHeight()
    {
        ItemHeight = Math.Max(Font.Height + LogicalToDeviceUnits(8), LogicalToDeviceUnits(28));
    }

    protected override void OnDrawItem(DrawItemEventArgs e)
    {
        using var fill = new SolidBrush(e.State.HasFlag(DrawItemState.Selected) ? Theme.Hover : BackColor);
        e.Graphics.FillRectangle(fill, e.Bounds);
        if (e.Index >= 0 && e.Index < Items.Count)
        {
            var textBounds = Rectangle.Inflate(e.Bounds, -LogicalToDeviceUnits(7), 0);
            TextRenderer.DrawText(e.Graphics, GetItemText(Items[e.Index]), Font, textBounds,
                Enabled ? ForeColor : Theme.Disabled,
                TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix);
        }
        if (e.State.HasFlag(DrawItemState.Focus))
        {
            ControlPaint.DrawFocusRectangle(e.Graphics, e.Bounds, Theme.Accent, Theme.Hover);
        }
    }
}

public sealed class ThemeCheckBox : CheckBox
{
    public ThemeCheckBox()
    {
        SetStyle(ControlStyles.UserPaint | ControlStyles.OptimizedDoubleBuffer, true);
        ForeColor = Theme.Text;
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        e.Graphics.Clear(Parent?.BackColor ?? Theme.Background);
        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
        int size = LogicalToDeviceUnits(14);
        var bounds = new Rectangle(1, (Height - size) / 2, size, size);
        using var box = Theme.Rounded(bounds, LogicalToDeviceUnits(4));
        using var fill = new SolidBrush(Checked && Enabled ? Theme.Accent : Theme.Surface);
        using var border = new Pen(Focused && ShowFocusCues ? Theme.Accent : Theme.Secondary);
        e.Graphics.FillPath(fill, box);
        e.Graphics.DrawPath(border, box);
        if (Checked)
        {
            using var mark = new Pen(Theme.Background, Math.Max(1, LogicalToDeviceUnits(2)));
            e.Graphics.DrawLines(mark, [new Point(bounds.X + size / 4, bounds.Y + size / 2),
                new Point(bounds.X + size * 2 / 5, bounds.Y + size * 3 / 4),
                new Point(bounds.X + size * 4 / 5, bounds.Y + size / 3)]);
        }
        int left = size + LogicalToDeviceUnits(6);
        TextRenderer.DrawText(e.Graphics, Text, Font, new Rectangle(left, 0, Math.Max(0, Width - left), Height),
            Enabled ? ForeColor : Theme.Disabled, TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
    }
}

public sealed class ThemeListView : ListView
{
    public ThemeListView()
    {
        DoubleBuffered = true;
        OwnerDraw = true;
        BackColor = Theme.Surface;
        ForeColor = Theme.Text;
    }

    protected override void OnDrawColumnHeader(DrawListViewColumnHeaderEventArgs e)
    {
        using var fill = new SolidBrush(Theme.Hover);
        e.Graphics.FillRectangle(fill, e.Bounds);
        DrawCell(e.Graphics, e.Header?.Text ?? string.Empty, e.Bounds, Theme.Secondary);
    }

    protected override void OnDrawItem(DrawListViewItemEventArgs e)
    {
        e.DrawDefault = View != View.Details;
    }

    protected override void OnDrawSubItem(DrawListViewSubItemEventArgs e)
    {
        Color background = e.Item!.Selected ? Theme.Hover : Theme.Surface;
        using var fill = new SolidBrush(background);
        e.Graphics.FillRectangle(fill, e.Bounds);
        DrawCell(e.Graphics, e.SubItem?.Text ?? string.Empty, e.Bounds, e.SubItem?.ForeColor ?? ForeColor);
        if (e.Item.Focused && Focused && ShowFocusCues && e.ColumnIndex == 0)
        {
            ControlPaint.DrawFocusRectangle(e.Graphics, e.Bounds, Theme.Accent, background);
        }
    }

    private void DrawCell(Graphics graphics, string text, Rectangle bounds, Color color)
    {
        int inset = LogicalToDeviceUnits(5);
        bounds.Inflate(-inset, 0);
        if (bounds.Width > 0)
        {
            TextRenderer.DrawText(graphics, text, Font, bounds, color, TextFormatFlags.EndEllipsis |
                TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix | TextFormatFlags.SingleLine);
        }
    }
}
