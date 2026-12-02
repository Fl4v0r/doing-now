using DoingNow.Utilities;

namespace DoingNow.Forms;

public class FramelessForm : Form
{
    private Point? dragOffset;
    private Point dragStart;

    protected virtual int CornerRadius => Theme.DialogRadius;
    protected bool IsDragging => dragOffset is not null;
    protected event EventHandler? PositionCommitted;

    public FramelessForm()
    {
        FormBorderStyle = FormBorderStyle.None;
        ControlBox = false;
        MaximizeBox = false;
        DoubleBuffered = true;
        BackColor = Theme.Background;
    }

    protected override void OnHandleCreated(EventArgs e) { base.OnHandleCreated(e); RoundWindow(); }
    protected override void OnSizeChanged(EventArgs e) { base.OnSizeChanged(e); RoundWindow(); }
    protected override void OnDpiChanged(DpiChangedEventArgs e) { base.OnDpiChanged(e); RoundWindow(); }

    protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
    {
        if (keyData == (Keys.Alt | Keys.F4))
        {
            Close();
            return true;
        }
        return base.ProcessCmdKey(ref msg, keyData);
    }

    private void RoundWindow()
    {
        if (IsHandleCreated && !DesignMode && WindowState == FormWindowState.Normal && Width > 0 && Height > 0)
        {
            using var shape = Theme.Rounded(new Rectangle(Point.Empty, Size), LogicalToDeviceUnits(CornerRadius));
            Region = new Region(shape);
        }
    }

    protected void EnableDrag(Control grip)
    {
        grip.Cursor = Cursors.SizeAll;
        grip.MouseDown += Grip_MouseDown;
        grip.MouseMove += Grip_MouseMove;
        grip.MouseUp += Grip_MouseUp;
        grip.MouseCaptureChanged += Grip_MouseCaptureChanged;
    }

    private void Grip_MouseDown(object? sender, MouseEventArgs e)
    {
        if (e.Button != MouseButtons.Left || sender is not Control grip) return;

        Point mouse = MousePosition;
        dragStart = Location;
        dragOffset = new Point(mouse.X - Left, mouse.Y - Top);
        grip.Capture = true;
    }

    private void Grip_MouseMove(object? sender, MouseEventArgs e)
    {
        if (dragOffset is not Point offset) return;

        Point mouse = MousePosition;
        Point requested = new(mouse.X - offset.X, mouse.Y - offset.Y);
        // 모니터 사이를 넘을 수 있도록 드래그 중에는 포인터가 있는 화면을 기준으로 한다.
        PlaceOnScreen(Screen.FromPoint(mouse), requested);
    }

    private void Grip_MouseUp(object? sender, MouseEventArgs e)
    {
        if (e.Button == MouseButtons.Left && sender is Control grip)
        {
            grip.Capture = false;
            FinishDrag();
        }
    }

    private void Grip_MouseCaptureChanged(object? sender, EventArgs e)
    {
        if (sender is Control { Capture: false }) FinishDrag();
    }

    private void FinishDrag()
    {
        if (dragOffset is null) return;

        dragOffset = null;
        PlaceOnScreen(Screen.FromRectangle(Bounds), Location);
        if (Location != dragStart)
        {
            PositionCommitted?.Invoke(this, EventArgs.Empty);
        }
    }

    protected void PlaceOnScreen(Screen screen, Point? point, Size? size = null)
    {
        Rectangle fitted = OverlayPlacement.Fit(screen.WorkingArea, size ?? Size, point, LogicalToDeviceUnits(Theme.Inset));
        if (Bounds != fitted) Bounds = fitted;
    }
}
