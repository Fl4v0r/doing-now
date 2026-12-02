using DoingNow.Controls;
using DoingNow.Utilities;

namespace DoingNow.Forms;

partial class MainForm
{
    private System.ComponentModel.IContainer components = null!;
    private System.Windows.Forms.Timer activityTimer = null!;
    private NotifyIcon trayIcon = null!;
    private ThemeContextMenu trayMenu = null!;
    private ThemeContextMenu modeMenu = null!;
    private ToolStripMenuItem trayShowItem = null!;
    private ToolStripMenuItem trayExitItem = null!;
    private ToolStripMenuItem autoModeItem = null!;
    private ToolStripMenuItem manualModeItem = null!;
    private ToolStripMenuItem hiddenModeItem = null!;
    private ThemeToolTip hints = null!;
    private TableLayoutPanel widgetLayout = null!;
    private TableLayoutPanel headerLayout = null!;
    private TableLayoutPanel composerLayout = null!;
    private TableLayoutPanel footerLayout = null!;
    private Label brandDot = null!;
    private Label brandLabel = null!;
    private SurfaceCard groupCard = null!;
    private TableLayoutPanel groupLayout = null!;
    private ThemeComboBox groupPicker = null!;
    private WidgetMemberList memberList = null!;
    private Panel divider = null!;
    private ThemeInput messageInput = null!;
    private Label localLabel = null!;
    private ThemeButton pinButton = null!;
    private ThemeButton settingsButton = null!;
    private ThemeButton minimizeButton = null!;
    private ThemeButton closeButton = null!;
    private ThemeButton sendButton = null!;
    private ThemeButton modeButton = null!;
    private ThemeButton statisticsButton = null!;
    private ThemeButton historyButton = null!;
    private ThemeButton groupsButton = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            activityState.Changed -= ActivityState_Changed;
            UnsubscribeFromGroupService();
            details?.Dispose();
            components?.Dispose();
        }
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        components = new System.ComponentModel.Container();
        activityTimer = new System.Windows.Forms.Timer(components);
        trayMenu = new ThemeContextMenu(components);
        trayMenu.Name = "trayMenu";
        modeMenu = new ThemeContextMenu(components);
        modeMenu.Name = "modeMenu";
        trayIcon = new NotifyIcon(components);
        hints = new ThemeToolTip(components);
        trayShowItem = new ToolStripMenuItem();
        trayShowItem.Name = "trayShowItem";
        trayExitItem = new ToolStripMenuItem();
        trayExitItem.Name = "trayExitItem";
        autoModeItem = new ToolStripMenuItem();
        autoModeItem.Name = "autoModeItem";
        manualModeItem = new ToolStripMenuItem();
        manualModeItem.Name = "manualModeItem";
        hiddenModeItem = new ToolStripMenuItem();
        hiddenModeItem.Name = "hiddenModeItem";
        widgetLayout = new TableLayoutPanel();
        widgetLayout.Name = "widgetLayout";
        headerLayout = new TableLayoutPanel();
        headerLayout.Name = "headerLayout";
        composerLayout = new TableLayoutPanel();
        composerLayout.Name = "composerLayout";
        footerLayout = new TableLayoutPanel();
        footerLayout.Name = "footerLayout";
        brandDot = new Label();
        brandDot.Name = "brandDot";
        brandLabel = new Label();
        brandLabel.Name = "brandLabel";
        groupCard = new SurfaceCard();
        groupCard.Name = "groupCard";
        groupLayout = new TableLayoutPanel();
        groupLayout.Name = "groupLayout";
        groupPicker = new ThemeComboBox();
        groupPicker.Name = "groupPicker";
        memberList = new WidgetMemberList();
        memberList.Name = "memberList";
        divider = new Panel();
        divider.Name = "divider";
        messageInput = new ThemeInput();
        messageInput.Name = "messageInput";
        localLabel = new Label();
        localLabel.Name = "localLabel";
        pinButton = new ThemeButton();
        settingsButton = new ThemeButton();
        minimizeButton = new ThemeButton();
        closeButton = new ThemeButton();
        sendButton = new ThemeButton();
        modeButton = new ThemeButton();
        statisticsButton = new ThemeButton();
        historyButton = new ThemeButton();
        groupsButton = new ThemeButton();
        SuspendLayout();

        activityTimer.Interval = 2500;
        activityTimer.Tick += ActivityTimer_Tick;
        trayIcon.ContextMenuStrip = trayMenu;
        trayIcon.Text = "DoingNow";
        trayIcon.DoubleClick += TrayIcon_DoubleClick;
        trayMenu.Items.AddRange(new ToolStripItem[] { trayShowItem, trayExitItem });
        trayShowItem.Text = "위젯 열기";
        trayShowItem.Click += TrayShowItem_Click;
        trayExitItem.Text = "완전 종료";
        trayExitItem.Click += TrayExitItem_Click;
        modeMenu.Items.AddRange(new ToolStripItem[] { autoModeItem, manualModeItem, hiddenModeItem });
        autoModeItem.Text = "자동 감지";
        autoModeItem.Click += AutoModeItem_Click;
        manualModeItem.Text = "수동 활동 입력…";
        manualModeItem.Click += ManualModeItem_Click;
        hiddenModeItem.Text = "활동 표시 끄기";
        hiddenModeItem.Click += HiddenModeItem_Click;

        widgetLayout.Dock = DockStyle.Fill;
        widgetLayout.Padding = new Padding(Theme.Inset);
        widgetLayout.ColumnCount = 1;
        widgetLayout.RowCount = 7;
        widgetLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        widgetLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 36F));
        widgetLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 52F));
        widgetLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        widgetLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 1F));
        widgetLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 8F));
        widgetLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 42F));
        widgetLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 38F));
        widgetLayout.Controls.Add(headerLayout, 0, 0);
        widgetLayout.Controls.Add(groupCard, 0, 1);
        widgetLayout.Controls.Add(memberList, 0, 2);
        widgetLayout.Controls.Add(divider, 0, 3);
        widgetLayout.Controls.Add(composerLayout, 0, 5);
        widgetLayout.Controls.Add(footerLayout, 0, 6);

        headerLayout.Dock = DockStyle.Fill;
        headerLayout.Margin = Padding.Empty;
        headerLayout.ColumnCount = 6;
        headerLayout.RowCount = 1;
        headerLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 17F));
        headerLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        headerLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 28F));
        headerLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 28F));
        headerLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 28F));
        headerLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 28F));
        headerLayout.Controls.Add(brandDot, 0, 0);
        headerLayout.Controls.Add(brandLabel, 1, 0);
        headerLayout.Controls.Add(pinButton, 2, 0);
        headerLayout.Controls.Add(settingsButton, 3, 0);
        headerLayout.Controls.Add(minimizeButton, 4, 0);
        headerLayout.Controls.Add(closeButton, 5, 0);

        brandDot.Dock = DockStyle.Fill;
        brandDot.Margin = Padding.Empty;
        brandDot.Font = new Font(Theme.FontFamily, 9F);
        brandDot.ForeColor = Theme.Accent;
        brandDot.Text = "●";
        brandDot.TextAlign = ContentAlignment.MiddleLeft;

        brandLabel.Dock = DockStyle.Fill;
        brandLabel.Margin = Padding.Empty;
        brandLabel.AutoEllipsis = true;
        brandLabel.Font = new Font(Theme.FontFamily, 14F, FontStyle.Bold);
        brandLabel.ForeColor = Theme.Text;
        brandLabel.Text = "DoingNow";
        brandLabel.TextAlign = ContentAlignment.MiddleLeft;

        groupCard.Dock = DockStyle.Fill;
        groupCard.Margin = new Padding(0, 8, 0, 4);
        groupCard.Padding = new Padding(8, 0, 8, 0);
        groupCard.Controls.Add(groupLayout);
        groupLayout.Dock = DockStyle.Fill;
        groupLayout.Margin = Padding.Empty;
        groupLayout.ColumnCount = 1;
        groupLayout.RowCount = 1;
        groupLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        groupLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        groupLayout.Controls.Add(groupPicker, 0, 0);
        groupPicker.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        groupPicker.Margin = Padding.Empty;
        groupPicker.AccessibleName = "로컬 그룹 선택";
        groupPicker.Font = new Font(Theme.FontFamily, 11F);
        groupPicker.SelectedIndexChanged += GroupPicker_SelectedIndexChanged;

        memberList.Dock = DockStyle.Fill;
        memberList.Margin = new Padding(0, 4, 0, 6);
        memberList.AccessibleName = "내 활동 및 선택한 그룹의 테스트 구성원";

        divider.Dock = DockStyle.Fill;
        divider.Margin = Padding.Empty;
        divider.BackColor = Theme.Border;

        composerLayout.Dock = DockStyle.Fill;
        composerLayout.Margin = Padding.Empty;
        composerLayout.ColumnCount = 2;
        composerLayout.RowCount = 1;
        composerLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        composerLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 39F));
        composerLayout.Controls.Add(messageInput, 0, 0);
        composerLayout.Controls.Add(sendButton, 1, 0);
        messageInput.Dock = DockStyle.Fill;
        messageInput.Margin = new Padding(0, 3, 4, 3);
        messageInput.PlaceholderText = "한마디를 남겨보세요…";
        messageInput.AccessibleName = "한마디 입력";

        footerLayout.Dock = DockStyle.Fill;
        footerLayout.Margin = new Padding(0, 6, 0, 0);
        footerLayout.ColumnCount = 5;
        footerLayout.RowCount = 1;
        footerLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        footerLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 28F));
        footerLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 28F));
        footerLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 28F));
        footerLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 28F));
        footerLayout.Controls.Add(localLabel, 0, 0);
        footerLayout.Controls.Add(modeButton, 1, 0);
        footerLayout.Controls.Add(statisticsButton, 2, 0);
        footerLayout.Controls.Add(historyButton, 3, 0);
        footerLayout.Controls.Add(groupsButton, 4, 0);
        localLabel.Dock = DockStyle.Fill;
        localLabel.Margin = Padding.Empty;
        localLabel.ForeColor = Theme.Secondary;
        localLabel.Text = "로컬 전용";
        localLabel.TextAlign = ContentAlignment.MiddleLeft;

        pinButton.Dock = DockStyle.Fill;
        pinButton.Margin = new Padding(0, 2, 0, 2);
        pinButton.BackColor = Theme.Background;
        pinButton.ForeColor = Theme.Secondary;
        pinButton.Icon = WidgetIcon.Pin;
        pinButton.AccessibleName = "항상 위에";
        pinButton.Name = "pinButton";
        pinButton.TabIndex = 0;
        pinButton.Click += PinButton_Click;
        hints.SetToolTip(pinButton, "항상 위에");

        settingsButton.Dock = DockStyle.Fill;
        settingsButton.Margin = new Padding(0, 2, 0, 2);
        settingsButton.BackColor = Theme.Background;
        settingsButton.ForeColor = Theme.Secondary;
        settingsButton.Icon = WidgetIcon.Settings;
        settingsButton.AccessibleName = "설정";
        settingsButton.Name = "settingsButton";
        settingsButton.TabIndex = 1;
        settingsButton.Click += SettingsButton_Click;
        hints.SetToolTip(settingsButton, "설정");

        minimizeButton.Dock = DockStyle.Fill;
        minimizeButton.Margin = new Padding(0, 2, 0, 2);
        minimizeButton.BackColor = Theme.Background;
        minimizeButton.ForeColor = Theme.Secondary;
        minimizeButton.Icon = WidgetIcon.Minimize;
        minimizeButton.AccessibleName = "최소화";
        minimizeButton.Name = "minimizeButton";
        minimizeButton.TabIndex = 2;
        minimizeButton.Click += MinimizeButton_Click;
        hints.SetToolTip(minimizeButton, "최소화");

        closeButton.Dock = DockStyle.Fill;
        closeButton.Margin = new Padding(0, 2, 0, 2);
        closeButton.BackColor = Theme.Background;
        closeButton.ForeColor = Theme.Secondary;
        closeButton.Icon = WidgetIcon.Close;
        closeButton.AccessibleName = "트레이로 닫기";
        closeButton.Name = "closeButton";
        closeButton.TabIndex = 3;
        closeButton.Click += CloseButton_Click;
        hints.SetToolTip(closeButton, "트레이로 닫기");

        sendButton.Dock = DockStyle.Fill;
        sendButton.Margin = new Padding(0, 3, 0, 3);
        sendButton.BackColor = Theme.Surface;
        sendButton.ForeColor = Theme.Accent;
        sendButton.Icon = WidgetIcon.Send;
        sendButton.AccessibleName = "한마디 저장 또는 삭제";
        sendButton.Name = "sendButton";
        sendButton.TabIndex = 5;
        sendButton.Click += SendButton_Click;
        hints.SetToolTip(sendButton, "저장 · 비우고 누르면 삭제");

        modeButton.Dock = DockStyle.Fill;
        modeButton.Margin = new Padding(0, 2, 0, 2);
        modeButton.BackColor = Theme.Background;
        modeButton.ForeColor = Theme.Secondary;
        modeButton.Icon = WidgetIcon.Activity;
        modeButton.AccessibleName = "활동 표시 방식";
        modeButton.Name = "modeButton";
        modeButton.TabIndex = 5;
        modeButton.Click += ModeButton_Click;
        hints.SetToolTip(modeButton, "활동 표시 방식");

        statisticsButton.Dock = DockStyle.Fill;
        statisticsButton.Margin = new Padding(0, 2, 0, 2);
        statisticsButton.BackColor = Theme.Background;
        statisticsButton.ForeColor = Theme.Secondary;
        statisticsButton.Icon = WidgetIcon.Graph;
        statisticsButton.AccessibleName = "활동 통계";
        statisticsButton.Name = "statisticsButton";
        statisticsButton.TabIndex = 6;
        statisticsButton.Click += StatisticsButton_Click;
        hints.SetToolTip(statisticsButton, "활동 통계");

        historyButton.Dock = DockStyle.Fill;
        historyButton.Margin = new Padding(0, 2, 0, 2);
        historyButton.BackColor = Theme.Background;
        historyButton.ForeColor = Theme.Secondary;
        historyButton.Icon = WidgetIcon.History;
        historyButton.AccessibleName = "활동 기록";
        historyButton.Name = "historyButton";
        historyButton.TabIndex = 7;
        historyButton.Click += HistoryButton_Click;
        hints.SetToolTip(historyButton, "활동 기록");

        groupsButton.Dock = DockStyle.Fill;
        groupsButton.Margin = new Padding(0, 2, 0, 2);
        groupsButton.BackColor = Theme.Background;
        groupsButton.ForeColor = Theme.Secondary;
        groupsButton.Icon = WidgetIcon.Group;
        groupsButton.AccessibleName = "그룹 관리";
        groupsButton.Name = "groupsButton";
        groupsButton.TabIndex = 8;
        groupsButton.Click += GroupsButton_Click;
        hints.SetToolTip(groupsButton, "그룹 관리");

        headerLayout.TabIndex = 0;
        groupCard.TabIndex = 1;
        memberList.TabIndex = 2;
        composerLayout.TabIndex = 3;
        footerLayout.TabIndex = 4;
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        BackColor = Theme.Background;
        Font = new Font(Theme.FontFamily, 10F);
        ClientSize = new Size(Theme.WidgetWidth, Theme.WidgetHeight);
        FormBorderStyle = FormBorderStyle.None;
        Name = "MainForm";
        StartPosition = FormStartPosition.Manual;
        Text = "DoingNow";
        Controls.Add(widgetLayout);
        ResumeLayout(false);
    }
}
