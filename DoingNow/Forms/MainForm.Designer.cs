using DoingNow.Controls;

namespace DoingNow.Forms;

partial class MainForm
{
    private System.ComponentModel.IContainer components = null!;
    private System.Windows.Forms.Timer activityTimer = null!;
    private TableLayoutPanel windowLayout = null!;
    private TableLayoutPanel sidebarLayout = null!;
    private Label brandLabel = null!;
    private Button dashboardButton = null!;
    private Button groupsButton = null!;
    private Button historyButton = null!;
    private Button statisticsButton = null!;
    private Button settingsButton = null!;
    private CheckBox overlayVisibleCheckBox = null!;
    private CheckBox overlayTopMostCheckBox = null!;
    private Label overlayFeedbackLabel = null!;
    private TableLayoutPanel pageLayout = null!;
    private Label pageTitleLabel = null!;
    private Label pageDescriptionLabel = null!;
    private Panel contentHost = null!;
    private DashboardView dashboardView = null!;
    private GroupsView groupsView = null!;
    private ActivityReportView activityReportView = null!;
    private SettingsView settingsView = null!;
    private NotifyIcon trayIcon = null!;
    private ContextMenuStrip trayMenu = null!;
    private ToolStripMenuItem trayShowItem = null!;
    private ToolStripMenuItem trayExitItem = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            activityState.Changed -= ActivityState_Changed;
            UnsubscribeFromGroupService();
            components?.Dispose();
            DisposeOverlay();
        }
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        components = new System.ComponentModel.Container();
        activityTimer = new System.Windows.Forms.Timer(components);
        trayIcon = new NotifyIcon(components);
        trayMenu = new ContextMenuStrip(components);
        trayShowItem = new ToolStripMenuItem();
        trayExitItem = new ToolStripMenuItem();
        windowLayout = new TableLayoutPanel();
        sidebarLayout = new TableLayoutPanel();
        brandLabel = new Label();
        dashboardButton = new Button();
        groupsButton = new Button();
        historyButton = new Button();
        statisticsButton = new Button();
        settingsButton = new Button();
        overlayVisibleCheckBox = new CheckBox();
        overlayTopMostCheckBox = new CheckBox();
        overlayFeedbackLabel = new Label();
        pageLayout = new TableLayoutPanel();
        pageTitleLabel = new Label();
        pageDescriptionLabel = new Label();
        contentHost = new Panel();
        dashboardView = new DashboardView();
        groupsView = new GroupsView();
        activityReportView = new ActivityReportView();
        settingsView = new SettingsView();

        windowLayout.SuspendLayout();
        sidebarLayout.SuspendLayout();
        pageLayout.SuspendLayout();
        contentHost.SuspendLayout();
        trayMenu.SuspendLayout();
        SuspendLayout();

        activityTimer.Interval = 2500;
        activityTimer.Tick += ActivityTimer_Tick;

        trayIcon.ContextMenuStrip = trayMenu;
        trayIcon.Text = "DoingNow";
        trayIcon.DoubleClick += TrayIcon_DoubleClick;

        trayMenu.Items.AddRange(new ToolStripItem[] { trayShowItem, trayExitItem });
        trayMenu.Name = "trayMenu";
        trayShowItem.Name = "trayShowItem";
        trayShowItem.Text = "메인 화면 열기";
        trayShowItem.Click += TrayShowItem_Click;
        trayExitItem.Name = "trayExitItem";
        trayExitItem.Text = "완전 종료";
        trayExitItem.Click += TrayExitItem_Click;

        windowLayout.ColumnCount = 2;
        windowLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 222F));
        windowLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        windowLayout.RowCount = 1;
        windowLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        windowLayout.Dock = DockStyle.Fill;
        windowLayout.Name = "windowLayout";
        windowLayout.Controls.Add(sidebarLayout, 0, 0);
        windowLayout.Controls.Add(pageLayout, 1, 0);

        sidebarLayout.BackColor = Color.FromArgb(20, 29, 44);
        sidebarLayout.Dock = DockStyle.Fill;
        sidebarLayout.Margin = Padding.Empty;
        sidebarLayout.Padding = new Padding(18, 20, 18, 18);
        sidebarLayout.ColumnCount = 1;
        sidebarLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        sidebarLayout.RowCount = 10;
        sidebarLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 70F));
        sidebarLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 52F));
        sidebarLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 52F));
        sidebarLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 52F));
        sidebarLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 52F));
        sidebarLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 52F));
        sidebarLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        sidebarLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 34F));
        sidebarLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 34F));
        sidebarLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 28F));
        sidebarLayout.Name = "sidebarLayout";
        sidebarLayout.Controls.Add(brandLabel, 0, 0);
        sidebarLayout.Controls.Add(dashboardButton, 0, 1);
        sidebarLayout.Controls.Add(groupsButton, 0, 2);
        sidebarLayout.Controls.Add(historyButton, 0, 3);
        sidebarLayout.Controls.Add(statisticsButton, 0, 4);
        sidebarLayout.Controls.Add(settingsButton, 0, 5);
        sidebarLayout.Controls.Add(overlayVisibleCheckBox, 0, 7);
        sidebarLayout.Controls.Add(overlayTopMostCheckBox, 0, 8);
        sidebarLayout.Controls.Add(overlayFeedbackLabel, 0, 9);

        brandLabel.Dock = DockStyle.Fill;
        brandLabel.Margin = Padding.Empty;
        brandLabel.Padding = new Padding(12, 0, 0, 8);
        brandLabel.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
        brandLabel.ForeColor = Color.FromArgb(156, 183, 255);
        brandLabel.Name = "brandLabel";
        brandLabel.Text = "DoingNow";
        brandLabel.TextAlign = ContentAlignment.MiddleLeft;

        dashboardButton.BackColor = Color.FromArgb(43, 60, 100);
        dashboardButton.Cursor = Cursors.Hand;
        dashboardButton.Dock = DockStyle.Fill;
        dashboardButton.FlatAppearance.BorderSize = 0;
        dashboardButton.FlatAppearance.MouseDownBackColor = Color.FromArgb(51, 71, 113);
        dashboardButton.FlatAppearance.MouseOverBackColor = Color.FromArgb(37, 52, 82);
        dashboardButton.FlatStyle = FlatStyle.Flat;
        dashboardButton.ForeColor = Color.FromArgb(239, 244, 255);
        dashboardButton.Margin = new Padding(0, 0, 0, 6);
        dashboardButton.Padding = new Padding(12, 0, 0, 0);
        dashboardButton.Name = "dashboardButton";
        dashboardButton.TabIndex = 0;
        dashboardButton.Text = "대시보드";
        dashboardButton.TextAlign = ContentAlignment.MiddleLeft;
        dashboardButton.UseVisualStyleBackColor = false;
        dashboardButton.Click += DashboardButton_Click;

        groupsButton.BackColor = Color.FromArgb(20, 29, 44);
        groupsButton.Cursor = Cursors.Hand;
        groupsButton.Dock = DockStyle.Fill;
        groupsButton.FlatAppearance.BorderSize = 0;
        groupsButton.FlatAppearance.MouseDownBackColor = Color.FromArgb(51, 71, 113);
        groupsButton.FlatAppearance.MouseOverBackColor = Color.FromArgb(37, 52, 82);
        groupsButton.FlatStyle = FlatStyle.Flat;
        groupsButton.ForeColor = Color.FromArgb(173, 187, 210);
        groupsButton.Margin = new Padding(0, 0, 0, 6);
        groupsButton.Padding = new Padding(12, 0, 0, 0);
        groupsButton.Name = "groupsButton";
        groupsButton.TabIndex = 1;
        groupsButton.Text = "그룹";
        groupsButton.TextAlign = ContentAlignment.MiddleLeft;
        groupsButton.UseVisualStyleBackColor = false;
        groupsButton.Click += GroupsButton_Click;

        historyButton.BackColor = Color.FromArgb(20, 29, 44);
        historyButton.Cursor = Cursors.Hand;
        historyButton.Dock = DockStyle.Fill;
        historyButton.FlatAppearance.BorderSize = 0;
        historyButton.FlatAppearance.MouseDownBackColor = Color.FromArgb(51, 71, 113);
        historyButton.FlatAppearance.MouseOverBackColor = Color.FromArgb(37, 52, 82);
        historyButton.FlatStyle = FlatStyle.Flat;
        historyButton.ForeColor = Color.FromArgb(173, 187, 210);
        historyButton.Margin = new Padding(0, 0, 0, 6);
        historyButton.Padding = new Padding(12, 0, 0, 0);
        historyButton.Name = "historyButton";
        historyButton.TabIndex = 2;
        historyButton.Text = "활동 기록";
        historyButton.TextAlign = ContentAlignment.MiddleLeft;
        historyButton.UseVisualStyleBackColor = false;
        historyButton.Click += HistoryButton_Click;

        statisticsButton.BackColor = Color.FromArgb(20, 29, 44);
        statisticsButton.Cursor = Cursors.Hand;
        statisticsButton.Dock = DockStyle.Fill;
        statisticsButton.FlatAppearance.BorderSize = 0;
        statisticsButton.FlatAppearance.MouseDownBackColor = Color.FromArgb(51, 71, 113);
        statisticsButton.FlatAppearance.MouseOverBackColor = Color.FromArgb(37, 52, 82);
        statisticsButton.FlatStyle = FlatStyle.Flat;
        statisticsButton.ForeColor = Color.FromArgb(173, 187, 210);
        statisticsButton.Margin = new Padding(0, 0, 0, 6);
        statisticsButton.Padding = new Padding(12, 0, 0, 0);
        statisticsButton.Name = "statisticsButton";
        statisticsButton.TabIndex = 3;
        statisticsButton.Text = "통계";
        statisticsButton.TextAlign = ContentAlignment.MiddleLeft;
        statisticsButton.UseVisualStyleBackColor = false;
        statisticsButton.Click += StatisticsButton_Click;

        settingsButton.BackColor = Color.FromArgb(20, 29, 44);
        settingsButton.Cursor = Cursors.Hand;
        settingsButton.Dock = DockStyle.Fill;
        settingsButton.FlatAppearance.BorderSize = 0;
        settingsButton.FlatAppearance.MouseDownBackColor = Color.FromArgb(51, 71, 113);
        settingsButton.FlatAppearance.MouseOverBackColor = Color.FromArgb(37, 52, 82);
        settingsButton.FlatStyle = FlatStyle.Flat;
        settingsButton.ForeColor = Color.FromArgb(173, 187, 210);
        settingsButton.Margin = new Padding(0, 0, 0, 6);
        settingsButton.Padding = new Padding(12, 0, 0, 0);
        settingsButton.Name = "settingsButton";
        settingsButton.TabIndex = 4;
        settingsButton.Text = "설정";
        settingsButton.TextAlign = ContentAlignment.MiddleLeft;
        settingsButton.UseVisualStyleBackColor = false;
        settingsButton.Click += SettingsButton_Click;

        overlayVisibleCheckBox.Dock = DockStyle.Fill;
        overlayVisibleCheckBox.ForeColor = Color.FromArgb(239, 244, 255);
        overlayVisibleCheckBox.Margin = new Padding(12, 0, 0, 0);
        overlayVisibleCheckBox.Name = "overlayVisibleCheckBox";
        overlayVisibleCheckBox.TabIndex = 5;
        overlayVisibleCheckBox.Text = "오버레이 표시";

        overlayTopMostCheckBox.Checked = true;
        overlayTopMostCheckBox.Dock = DockStyle.Fill;
        overlayTopMostCheckBox.ForeColor = Color.FromArgb(173, 187, 210);
        overlayTopMostCheckBox.Margin = new Padding(12, 0, 0, 0);
        overlayTopMostCheckBox.Name = "overlayTopMostCheckBox";
        overlayTopMostCheckBox.TabIndex = 6;
        overlayTopMostCheckBox.Text = "오버레이 항상 위에";

        overlayFeedbackLabel.Dock = DockStyle.Fill;
        overlayFeedbackLabel.ForeColor = Color.FromArgb(255, 174, 180);
        overlayFeedbackLabel.Margin = new Padding(12, 0, 0, 0);
        overlayFeedbackLabel.Name = "overlayFeedbackLabel";
        overlayFeedbackLabel.TextAlign = ContentAlignment.MiddleLeft;

        pageLayout.Dock = DockStyle.Fill;
        pageLayout.Margin = Padding.Empty;
        pageLayout.Padding = new Padding(36, 26, 36, 24);
        pageLayout.ColumnCount = 1;
        pageLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        pageLayout.RowCount = 3;
        pageLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 48F));
        pageLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 52F));
        pageLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        pageLayout.Name = "pageLayout";
        pageLayout.TabIndex = 1;
        pageLayout.Controls.Add(pageTitleLabel, 0, 0);
        pageLayout.Controls.Add(pageDescriptionLabel, 0, 1);
        pageLayout.Controls.Add(contentHost, 0, 2);

        pageTitleLabel.Dock = DockStyle.Fill;
        pageTitleLabel.Margin = Padding.Empty;
        pageTitleLabel.Font = new Font("Segoe UI", 25F, FontStyle.Bold);
        pageTitleLabel.ForeColor = Color.FromArgb(239, 244, 255);
        pageTitleLabel.Name = "pageTitleLabel";
        pageTitleLabel.Text = "대시보드";
        pageTitleLabel.TextAlign = ContentAlignment.MiddleLeft;

        pageDescriptionLabel.Dock = DockStyle.Fill;
        pageDescriptionLabel.Margin = Padding.Empty;
        pageDescriptionLabel.Padding = new Padding(0, 4, 0, 0);
        pageDescriptionLabel.ForeColor = Color.FromArgb(173, 187, 210);
        pageDescriptionLabel.Name = "pageDescriptionLabel";
        pageDescriptionLabel.Text = "현재 활동과 오늘의 사용 시간을 확인합니다.";

        contentHost.Dock = DockStyle.Fill;
        contentHost.Margin = Padding.Empty;
        contentHost.Name = "contentHost";
        contentHost.Controls.Add(dashboardView);
        contentHost.Controls.Add(groupsView);
        contentHost.Controls.Add(activityReportView);
        contentHost.Controls.Add(settingsView);

        dashboardView.Dock = DockStyle.Fill;
        dashboardView.Name = "dashboardView";
        dashboardView.TabStop = false;

        groupsView.Dock = DockStyle.Fill;
        groupsView.Name = "groupsView";
        groupsView.TabStop = false;
        groupsView.Visible = false;

        activityReportView.Dock = DockStyle.Fill;
        activityReportView.Name = "activityReportView";
        activityReportView.TabStop = false;
        activityReportView.Visible = false;

        settingsView.Dock = DockStyle.Fill;
        settingsView.Name = "settingsView";
        settingsView.TabStop = false;
        settingsView.Visible = false;

        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        BackColor = Color.FromArgb(16, 22, 34);
        ClientSize = new Size(1080, 650);
        Font = new Font("Segoe UI", 10F);
        MinimumSize = new Size(810, 610);
        Name = "MainForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "DoingNow";
        Controls.Add(windowLayout);

        trayMenu.ResumeLayout(false);
        contentHost.ResumeLayout(false);
        pageLayout.ResumeLayout(false);
        sidebarLayout.ResumeLayout(false);
        windowLayout.ResumeLayout(false);
        ResumeLayout(false);
    }
}
