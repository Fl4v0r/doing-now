using System.Drawing.Drawing2D;
using DoingNow.Models;
using DoingNow.Utilities;

namespace DoingNow.Controls;

public sealed class WidgetMemberList : ListBox
{
    private sealed record Entry(string Name, string Activity, string Message, bool IsTest, bool Active, string Elapsed = "")
    {
        public override string ToString() => $"{Name} · {(IsTest ? "테스트 · " : "")}{Activity} · {Message}";
    }

    public WidgetMemberList()
    {
        DrawMode = DrawMode.OwnerDrawFixed;
        SelectionMode = SelectionMode.One;
        IntegralHeight = false;
        BorderStyle = BorderStyle.None;
        BackColor = Theme.Background;
        ForeColor = Theme.Text;
        UpdateItemHeight();
    }

    internal void ShowGroup(Group? group)
    {
        Entry self = Items.Count > 0 && Items[0] is Entry first
            ? first : new Entry("나", "감지 대기 중", "등록된 한마디 없음", false, false);
        BeginUpdate();
        try
        {
            Items.Clear();
            Items.Add(self);
            if (group is not null)
            {
                foreach (GroupMember member in group.Members)
                {
                    Items.Add(new Entry(member.Name,
                        member.Activity.Length == 0 ? "활동 미입력" : member.Activity,
                        member.Message.Length == 0 ? "한마디 없음" : member.Message,
                        true, false));
                }
            }
        }
        finally
        {
            EndUpdate();
        }
    }

    internal void ShowSelf(string nickname, string activity, string message, bool active, string elapsed)
    {
        var self = new Entry(nickname.Length == 0 ? "나" : nickname, activity, message, false, active, elapsed);
        if (Items.Count == 0)
        {
            Items.Add(self);
        }
        else if (!Equals(Items[0], self))
        {
            int selection = SelectedIndex;
            int top = TopIndex;
            Items[0] = self;
            if (SelectedIndex != selection) SelectedIndex = selection;
            if (TopIndex != top) TopIndex = top;
        }
    }

    protected override void OnFontChanged(EventArgs e) { base.OnFontChanged(e); UpdateItemHeight(); }
    protected override void OnDpiChangedAfterParent(EventArgs e) { base.OnDpiChangedAfterParent(e); UpdateItemHeight(); }

    private void UpdateItemHeight() => ItemHeight = Math.Clamp(LogicalToDeviceUnits(52 + Theme.MemberGap), 1, 255);

    protected override void OnDrawItem(DrawItemEventArgs e)
    {
        if (e.Index < 0 || e.Index >= Items.Count || Items[e.Index] is not Entry entry) return;

        Rectangle row = e.Bounds;
        bool focused = Focused && e.State.HasFlag(DrawItemState.Selected);
        using var background = new SolidBrush(Theme.Background);
        e.Graphics.FillRectangle(background, row);
        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
        if (focused)
        {
            using var shape = Theme.Rounded(row, LogicalToDeviceUnits(Theme.CardRadius));
            using var selection = new SolidBrush(Theme.Hover);
            e.Graphics.FillPath(selection, shape);
            if (ShowFocusCues) ControlPaint.DrawFocusRectangle(e.Graphics, row, Theme.Accent, Theme.Hover);
        }

        int avatar = LogicalToDeviceUnits(Theme.AvatarSize);
        int glyph = LogicalToDeviceUnits(Theme.IconSize);
        int avatarX = row.X + LogicalToDeviceUnits(1);
        int avatarY = row.Y + (row.Height - avatar) / 2;
        using var avatarFill = new SolidBrush(Theme.Surface);
        e.Graphics.FillEllipse(avatarFill, avatarX, avatarY, avatar, avatar);
        IconDrawing.Draw(e.Graphics, WidgetIcon.Person,
            new Rectangle(avatarX + (avatar - glyph) / 2, avatarY + (avatar - glyph) / 2, glyph, glyph),
            entry.IsTest ? Theme.Secondary : Theme.Accent);

        int left = avatarX + avatar + LogicalToDeviceUnits(Theme.MemberGap);
        int reserve = LogicalToDeviceUnits(entry.IsTest ? 48 : entry.Elapsed.Length > 0 ? 64 : 16);
        int line = LogicalToDeviceUnits(17);
        int y = row.Y + (row.Height - line * 3) / 2;
        int width = Math.Max(0, row.Right - left - reserve);
        DrawLine(e.Graphics, entry.Name, left, y, width, line, Theme.Text);
        DrawLine(e.Graphics, entry.Activity, left, y + line, width, line, Theme.Accent);
        DrawLine(e.Graphics, entry.Message, left, y + line * 2, Math.Max(0, row.Right - left), line, Theme.Secondary);
        if (entry.IsTest)
        {
            DrawLine(e.Graphics, "테스트", row.Right - reserve, y, reserve, line, Theme.Secondary, rightAligned: true);
        }
        else if (entry.Active)
        {
            int dot = LogicalToDeviceUnits(6);
            using var online = new SolidBrush(Theme.Online);
            e.Graphics.FillEllipse(online, row.Right - dot - 1, y + line / 2 - dot / 2, dot, dot);
            DrawLine(e.Graphics, entry.Elapsed, row.Right - reserve, y + line, reserve, line, Theme.Secondary, rightAligned: true);
        }
    }

    private void DrawLine(Graphics graphics, string text, int x, int y, int width, int height, Color color, bool rightAligned = false)
    {
        if (width == 0) return;

        TextRenderer.DrawText(graphics, text, Font, new Rectangle(x, y, width, height), color,
            TextFormatFlags.SingleLine | TextFormatFlags.NoPrefix | TextFormatFlags.EndEllipsis |
            TextFormatFlags.VerticalCenter | (rightAligned ? TextFormatFlags.Right : TextFormatFlags.Left));
    }
}
