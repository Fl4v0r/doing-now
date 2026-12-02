using DoingNow.Services;
using DoingNow.Utilities;

namespace DoingNow.Forms;

public partial class OverlayForm : Form
{
    private const int WsExNoActivate = 0x08000000;
    private Point? dragOffset;
    private Point dragStart;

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

    internal void ShowState(ActivityState state)
    {
        activityLabel.Text = ActivityDisplayText.ForActivity(state);
        messageLabel.Text = ActivityDisplayText.ForMessage(state);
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
