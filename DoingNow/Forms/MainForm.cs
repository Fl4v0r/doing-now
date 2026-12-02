using DoingNow.Models;
using DoingNow.Services;

namespace DoingNow.Forms;

public partial class MainForm : Form
{
    private static readonly string DataDirectory = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "DoingNow");

    private readonly ActivityState activityState = new();
    private readonly ActivityDetectionService activityDetection = new();
    private readonly MessageStorage messageStorage = new(Path.Combine(DataDirectory, "message.json"));
    private readonly LocalStorageService overlayStorage = new(Path.Combine(DataDirectory, "overlay.json"));
    private OverlayPreferences overlayPreferences = new();
    private OverlayForm? overlay;
    private GroupService? groupService;

    public MainForm()
    {
        InitializeComponent();
        dashboardView.ModeChanged += DashboardView_ModeChanged;
        dashboardView.ManualActivitySubmitted += DashboardView_ManualActivitySubmitted;
        dashboardView.MessageSubmitted += DashboardView_MessageSubmitted;
        dashboardView.MessageDeleted += DashboardView_MessageDeleted;
        activityState.Changed += ActivityState_Changed;
    }

    protected override void OnShown(EventArgs e)
    {
        base.OnShown(e);
        activityState.SetMessage(messageStorage.Load());
        dashboardView.MessageDraft = activityState.Message;
        groupService = new GroupService(new LocalStorageService(Path.Combine(DataDirectory, "groups.json")));
        groupsView.Bind(groupService);
        groupsView.ShowOwnState(activityState);
        groupService.Changed += GroupService_Changed;
        overlayPreferences = overlayStorage.Load<OverlayPreferences>() ?? new OverlayPreferences();
        overlayVisibleCheckBox.Checked = overlayPreferences.Visible;
        overlayTopMostCheckBox.Checked = overlayPreferences.TopMost;
        overlayVisibleCheckBox.CheckedChanged += OverlayPreferences_Changed;
        overlayTopMostCheckBox.CheckedChanged += OverlayPreferences_Changed;
        ApplyOverlayPreferences();
        RefreshActivity();
        activityTimer.Start();
    }

    private void ActivityTimer_Tick(object? sender, EventArgs e)
    {
        RefreshActivity();
        if (overlay?.Visible == true)
        {
            overlay.KeepOnScreen();
        }
    }

    private void RefreshActivity()
    {
        if (activityState.Mode == ActivityMode.Automatic)
        {
            var (processName, isAway) = activityDetection.Detect();
            activityState.ApplyAutomatic(processName, isAway);
        }

        dashboardView.ShowState(activityState);
    }

    private void ActivityState_Changed(object? sender, EventArgs e)
    {
        dashboardView.ShowState(activityState);
        groupsView.ShowOwnState(activityState);
        overlay?.ShowState(activityState);
    }

    private void GroupService_Changed(object? sender, EventArgs e)
    {
        groupsView.RefreshGroups();
        overlay?.ShowGroup(groupService?.SelectedGroup);
    }

    private void UnsubscribeFromGroupService()
    {
        if (groupService is not null)
        {
            groupService.Changed -= GroupService_Changed;
        }
    }

    private void OverlayPreferences_Changed(object? sender, EventArgs e)
    {
        overlayPreferences = overlayPreferences with
        {
            Visible = overlayVisibleCheckBox.Checked,
            TopMost = overlayTopMostCheckBox.Checked
        };
        ApplyOverlayPreferences();
        SaveOverlayPreferences();
    }

    private void ApplyOverlayPreferences()
    {
        if (!overlayPreferences.Visible)
        {
            overlay?.Hide();
            return;
        }

        if (overlay is null)
        {
            overlay = new OverlayForm();
            overlay.PositionCommitted += Overlay_PositionCommitted;
        }

        overlay.TopMost = overlayPreferences.TopMost;
        overlay.ShowState(activityState);
        overlay.ShowGroup(groupService?.SelectedGroup);
        if (!overlay.Visible)
        {
            Point? location = overlayPreferences.X is int x && overlayPreferences.Y is int y
                ? new Point(x, y)
                : null;
            overlay.ShowAt(location);
        }
    }

    private void Overlay_PositionCommitted(object? sender, EventArgs e)
    {
        SaveOverlayPreferences();
    }

    private void SaveOverlayPreferences()
    {
        if (overlay is not null)
        {
            overlayPreferences = overlayPreferences with { X = overlay.Left, Y = overlay.Top };
        }

        overlayFeedbackLabel.Text = overlayStorage.TrySave(overlayPreferences)
            ? string.Empty
            : "오버레이 설정 저장 실패";
    }

    private void DisposeOverlay()
    {
        if (overlay is not null)
        {
            overlay.PositionCommitted -= Overlay_PositionCommitted;
            overlay.Dispose();
            overlay = null;
        }
    }

    private void DashboardView_ModeChanged(object? sender, EventArgs e)
    {
        activityState.SetMode(dashboardView.SelectedMode);
        RefreshActivity();
    }

    private void DashboardView_ManualActivitySubmitted(object? sender, EventArgs e)
    {
        if (dashboardView.ManualActivityText.Length == 0)
        {
            MessageBox.Show(this, "표시할 활동을 입력하세요.", "수동 입력",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        activityState.SetManualActivity(dashboardView.ManualActivityText);
    }

    private void DashboardView_MessageSubmitted(object? sender, EventArgs e)
    {
        string message = dashboardView.MessageDraft;
        if (!ActivityState.IsValidMessage(message))
        {
            MessageBox.Show(this, "한마디는 최대 60자까지 저장할 수 있습니다.", "한마디",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        SaveMessage(message);
    }

    private void DashboardView_MessageDeleted(object? sender, EventArgs e)
    {
        SaveMessage(string.Empty);
    }

    private void SaveMessage(string message)
    {
        if (!messageStorage.TrySave(message))
        {
            MessageBox.Show(this, "한마디를 저장하지 못했습니다. 다시 시도하세요.", "한마디",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        activityState.SetMessage(message);
        dashboardView.MessageDraft = message;
    }

    private void DashboardButton_Click(object? sender, EventArgs e)
    {
        ShowPage(dashboardButton, "현재 활동과 오늘의 사용 시간을 확인합니다.");
    }

    private void GroupsButton_Click(object? sender, EventArgs e)
    {
        ShowPage(groupsButton, "로컬 그룹과 테스트 구성원을 관리합니다.");
    }

    private void HistoryButton_Click(object? sender, EventArgs e)
    {
        ShowPage(historyButton, "날짜별 프로그램 사용 기록을 확인하는 화면입니다.",
            "활동 기록 기능은 Phase 5에서 추가됩니다.");
    }

    private void StatisticsButton_Click(object? sender, EventArgs e)
    {
        ShowPage(statisticsButton, "프로그램별 사용 시간과 순위를 확인하는 화면입니다.",
            "활동 통계 기능은 Phase 5에서 추가됩니다.");
    }

    private void SettingsButton_Click(object? sender, EventArgs e)
    {
        ShowPage(settingsButton, "프로필, 오버레이, 데이터 설정을 관리하는 화면입니다.",
            "설정 기능은 Phase 6에서 추가됩니다.");
    }

    private void ShowPage(Button selectedButton, string description, string? notice = null)
    {
        foreach (Control control in sidebarLayout.Controls)
        {
            if (control is Button button)
            {
                button.BackColor = button == selectedButton
                    ? Color.FromArgb(43, 60, 100)
                    : sidebarLayout.BackColor;
                button.ForeColor = button == selectedButton
                    ? pageTitleLabel.ForeColor
                    : pageDescriptionLabel.ForeColor;
            }
        }

        pageTitleLabel.Text = selectedButton.Text;
        pageDescriptionLabel.Text = description;
        sectionNoticeLabel.Text = notice ?? string.Empty;
        dashboardView.Visible = selectedButton == dashboardButton;
        groupsView.Visible = selectedButton == groupsButton;
        sectionNoticePanel.Visible = notice is not null;
    }
}
