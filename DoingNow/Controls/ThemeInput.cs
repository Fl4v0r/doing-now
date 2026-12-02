using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Drawing.Drawing2D;
using DoingNow.Utilities;

namespace DoingNow.Controls;

public sealed class ThemeInput : UserControl
{
    private readonly TextBox editor = new();

    public ThemeInput()
    {
        DoubleBuffered = true;
        ResizeRedraw = true;
        Height = 38;
        BackColor = Theme.Surface;
        ForeColor = Theme.Text;
        TabStop = false;
        editor.BorderStyle = BorderStyle.None;
        editor.ForeColor = Theme.Text;
        editor.BackColor = Theme.Surface;
        editor.TextChanged += (_, _) => OnTextChanged(EventArgs.Empty);
        editor.GotFocus += (_, _) => Invalidate();
        editor.LostFocus += (_, _) => Invalidate();
        Controls.Add(editor);
    }

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    [DefaultValue("")]
    [AllowNull]
    public override string Text
    {
        get => editor?.Text ?? base.Text;
        set { if (editor is not null) editor.Text = value; else base.Text = value; }
    }

    [DefaultValue("")]
    public string PlaceholderText
    {
        get => editor.PlaceholderText;
        set => editor.PlaceholderText = value;
    }

    internal void FocusEditor() => editor.Focus();

    protected override void OnLayout(LayoutEventArgs e)
    {
        base.OnLayout(e);
        if (editor is null)
        {
            return;
        }

        editor.BackColor = BackColor;
        editor.ForeColor = ForeColor;
        editor.AccessibleName = AccessibleName;
        int inset = LogicalToDeviceUnits(10);
        editor.Bounds = new Rectangle(inset, (Height - editor.PreferredHeight) / 2,
            Math.Max(0, Width - inset * 2), editor.PreferredHeight);
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        e.Graphics.Clear(Parent?.BackColor ?? Theme.Background);
        if (Width < 2 || Height < 2) return;

        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
        using var outline = Theme.Rounded(new Rectangle(0, 0, Width - 1, Height - 1),
            LogicalToDeviceUnits(Theme.InputRadius));
        using var background = new SolidBrush(BackColor);
        using var border = new Pen(ContainsFocus ? Theme.Accent : Theme.Border);
        e.Graphics.FillPath(background, outline);
        e.Graphics.DrawPath(border, outline);
    }

    protected override void OnMouseDown(MouseEventArgs e)
    {
        FocusEditor();
        base.OnMouseDown(e);
    }
}
