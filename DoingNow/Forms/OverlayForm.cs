using DoingNow.Models;
using DoingNow.Services;
using DoingNow.Utilities;

namespace DoingNow.Forms;

public partial class OverlayForm : Form
{
    private const int WsExNoActivate = 0x08000000;
    private const int CollapsedHeight = 146;
    private const int GroupSectionHeight = 150;
    private Point? dragOffset;
    private Point dragStart;
    private Group? shownGroup;

    public OverlayForm()
    {
        InitializeComponent();
    }

    internal event EventHandler? PositionCommitted;

    protected override bool ShowWithoutActivation => true;

    protected override CreateParams CreateParams
    {
        get
        {
            CreateParams parameters = base.CreateParams;
            parameters.ExStyle |= WsExNoActivate;
            return parameters;
        }
    }

    internal void ShowAt(Point? rememberedLocation)
    {
        Screen screen = rememberedLocation is Point location
            ? Screen.FromPoint(location)
            : Screen.PrimaryScreen ?? Screen.FromPoint(Point.Empty);

        MoveInside(screen, rememberedLocation);
        Show();
        // 창이 표시된 모니터의 DPI로 크기가 바뀔 수 있다.
        MoveInside(screen, rememberedLocation);
    }

    internal void KeepOnScreen()
    {
        if (dragOffset is null)
        {
            MoveInside(Screen.FromRectangle(Bounds), Location);
        }
    }

    internal void MoveToDefaultPosition()
    {
        MoveInside(Screen.PrimaryScreen ?? Screen.FromPoint(Point.Empty), null);
    }

    internal void ShowOwnName(string nickname)
    {
        headerLabel.Text = nickname.Length == 0 ? "DoingNow" : $"DoingNow · {nickname}";
    }

    internal void ShowState(ActivityState state)
    {
        activityLabel.Text = ActivityDisplayText.ForActivity(state);
        messageLabel.Text = ActivityDisplayText.ForMessage(state);
    }

    internal void ShowGroup(Group? group)
    {
        if (ReferenceEquals(shownGroup, group))
        {
            return;
        }

        bool needsResize = (shownGroup is null) != (group is null);
        shownGroup = group;
        groupPanel.Visible = group is not null;
        if (needsResize)
        {
            int sectionHeight = group is null ? 0 : GroupSectionHeight;
            overlayLayout.RowStyles[3].Height = LogicalToDeviceUnits(sectionHeight);
            ClientSize = new Size(ClientSize.Width, LogicalToDeviceUnits(CollapsedHeight + sectionHeight));
            if (Visible)
            {
                KeepOnScreen();
            }
        }

        groupList.BeginUpdate();
        try
        {
            groupList.Items.Clear();
            if (group is not null)
            {
                groupTitleLabel.Text = $"테스트 구성원 · {group.Name}";
                if (group.Members.Count == 0)
                {
                    groupList.Items.Add("등록된 테스트 구성원 없음");
                }

                foreach (GroupMember member in group.Members)
                {
                    string activity = member.Activity.Length == 0 ? "활동 미입력" : member.Activity;
                    string message = member.Message.Length == 0 ? string.Empty : $"  |  {member.Message}";
                    groupList.Items.Add($"{member.Name}  ·  {activity}{message}");
                }
            }
        }
        finally
        {
            groupList.EndUpdate();
        }
    }

    private void MoveInside(Screen screen, Point? requestedLocation)
    {
        Rectangle fitted = OverlayPlacement.Fit(screen.WorkingArea, Size, requestedLocation, LogicalToDeviceUnits(16));
        if (Bounds != fitted)
        {
            Bounds = fitted;
        }
    }

    private void HeaderLabel_MouseDown(object? sender, MouseEventArgs e)
    {
        if (e.Button == MouseButtons.Left)
        {
            Point mouse = MousePosition;
            dragStart = Location;
            dragOffset = new Point(mouse.X - Left, mouse.Y - Top);
            headerLabel.Capture = true;
        }
    }

    private void HeaderLabel_MouseMove(object? sender, MouseEventArgs e)
    {
        if (dragOffset is Point offset)
        {
            Point mouse = MousePosition;
            MoveInside(Screen.FromPoint(mouse), new Point(mouse.X - offset.X, mouse.Y - offset.Y));
        }
    }

    private void HeaderLabel_MouseUp(object? sender, MouseEventArgs e)
    {
        if (e.Button == MouseButtons.Left)
        {
            headerLabel.Capture = false;
            FinishDrag();
        }
    }

    private void HeaderLabel_MouseCaptureChanged(object? sender, EventArgs e)
    {
        if (!headerLabel.Capture)
        {
            FinishDrag();
        }
    }

    private void FinishDrag()
    {
        if (dragOffset is not null)
        {
            dragOffset = null;
            KeepOnScreen();
            if (Location != dragStart)
            {
                PositionCommitted?.Invoke(this, EventArgs.Empty);
            }
        }
    }
}
