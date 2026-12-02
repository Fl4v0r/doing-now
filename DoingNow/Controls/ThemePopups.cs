using System.ComponentModel;
using DoingNow.Utilities;

namespace DoingNow.Controls;

public sealed class ThemeContextMenu : ContextMenuStrip
{
    public ThemeContextMenu() => ApplyTheme();
    public ThemeContextMenu(IContainer container) : base(container) => ApplyTheme();

    private void ApplyTheme()
    {
        Renderer = new ToolStripProfessionalRenderer(new MenuColors()) { RoundedEdges = false };
        ForeColor = Theme.Text;
        BackColor = Theme.Surface;
        ShowImageMargin = false;
    }

    private sealed class MenuColors : ProfessionalColorTable
    {
        public override Color ToolStripDropDownBackground => Theme.Surface;
        public override Color MenuBorder => Theme.Border;
        public override Color MenuItemBorder => Theme.Hover;
        public override Color MenuItemSelected => Theme.Hover;
        public override Color SeparatorDark => Theme.Border;
        public override Color SeparatorLight => Theme.Border;
    }
}

public sealed class ThemeToolTip : ToolTip
{
    public ThemeToolTip() => ApplyTheme();
    public ThemeToolTip(IContainer container) : base(container) => ApplyTheme();

    private void ApplyTheme()
    {
        OwnerDraw = true;
        Popup += (_, e) =>
        {
            Control? target = e.AssociatedControl;
            string tip = target is null ? string.Empty : GetToolTip(target) ?? string.Empty;
            Size measured = TextRenderer.MeasureText(tip, SystemFonts.MessageBoxFont);
            e.ToolTipSize = new Size(measured.Width + 14, measured.Height + 10);
        };
        Draw += (_, e) =>
        {
            e.Graphics.Clear(Theme.Surface);
            using var outline = new Pen(Theme.Border);
            e.Graphics.DrawRectangle(outline, 0, 0, e.Bounds.Width - 1, e.Bounds.Height - 1);
            TextRenderer.DrawText(e.Graphics, e.ToolTipText, SystemFonts.MessageBoxFont,
                Rectangle.Inflate(e.Bounds, -7, -4), Theme.Text, TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix);
        };
    }
}
