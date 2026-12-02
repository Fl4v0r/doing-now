namespace DoingNow.Forms;

partial class OverlayForm
{
    private TableLayoutPanel overlayLayout = null!;
    private Label headerLabel = null!;
    private Label activityLabel = null!;
    private Label messageLabel = null!;

    private void InitializeComponent()
    {
        overlayLayout = new TableLayoutPanel();
        headerLabel = new Label();
        activityLabel = new Label();
        messageLabel = new Label();

        overlayLayout.SuspendLayout();
        SuspendLayout();

        overlayLayout.Dock = DockStyle.Fill;
        overlayLayout.BackColor = Color.FromArgb(27, 38, 57);
        overlayLayout.Padding = new Padding(16, 8, 16, 12);
        overlayLayout.Name = "overlayLayout";
        overlayLayout.ColumnCount = 1;
        overlayLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        overlayLayout.RowCount = 3;
        overlayLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 30F));
        overlayLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 32F));
        overlayLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        overlayLayout.Controls.Add(headerLabel, 0, 0);
        overlayLayout.Controls.Add(activityLabel, 0, 1);
        overlayLayout.Controls.Add(messageLabel, 0, 2);

        headerLabel.Dock = DockStyle.Fill;
        headerLabel.Margin = Padding.Empty;
        headerLabel.Cursor = Cursors.SizeAll;
        headerLabel.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        headerLabel.ForeColor = Color.FromArgb(156, 183, 255);
        headerLabel.Name = "headerLabel";
        headerLabel.Text = "DoingNow";
        headerLabel.TextAlign = ContentAlignment.MiddleLeft;
        headerLabel.MouseDown += HeaderLabel_MouseDown;
        headerLabel.MouseMove += HeaderLabel_MouseMove;
        headerLabel.MouseUp += HeaderLabel_MouseUp;
        headerLabel.MouseCaptureChanged += HeaderLabel_MouseCaptureChanged;

        activityLabel.AutoEllipsis = true;
        activityLabel.Dock = DockStyle.Fill;
        activityLabel.Margin = Padding.Empty;
        activityLabel.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
        activityLabel.ForeColor = Color.FromArgb(239, 244, 255);
        activityLabel.Name = "activityLabel";
        activityLabel.Text = "감지 대기 중";
        activityLabel.TextAlign = ContentAlignment.MiddleLeft;
        activityLabel.UseMnemonic = false;

        messageLabel.AutoEllipsis = true;
        messageLabel.Dock = DockStyle.Fill;
        messageLabel.Margin = Padding.Empty;
        messageLabel.ForeColor = Color.FromArgb(173, 187, 210);
        messageLabel.Name = "messageLabel";
        messageLabel.Text = "등록된 한마디 없음";
        messageLabel.TextAlign = ContentAlignment.MiddleLeft;
        messageLabel.UseMnemonic = false;

        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        BackColor = Color.FromArgb(43, 60, 100);
        ClientSize = new Size(340, 146);
        DoubleBuffered = true;
        Font = new Font("Segoe UI", 10F);
        FormBorderStyle = FormBorderStyle.None;
        Name = "OverlayForm";
        Padding = new Padding(1);
        ShowInTaskbar = false;
        StartPosition = FormStartPosition.Manual;
        Text = "DoingNow 오버레이";
        Controls.Add(overlayLayout);

        overlayLayout.ResumeLayout(false);
        ResumeLayout(false);
    }
}
