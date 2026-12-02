using DoingNow.Models;
using DoingNow.Services;
using DoingNow.Utilities;

namespace DoingNow.Forms;

public partial class MainForm : FramelessForm
{
    private static readonly string DataDirectory = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "DoingNow");

    private readonly ActivityState activityState = new();
    private readonly ActivityDetectionService activityDetection = new();
    private readonly MessageStorage messageStorage = new(Path.Combine(DataDirectory, "message.json"));
    private readonly LocalStorageService overlayStorage = new(Path.Combine(DataDirectory, "overlay.json"));
    private readonly DetailsForm details;
    private OverlayPreferences overlayPreferences = new();
    private GroupService? groupService;
    private ActivityHistoryService? activityHistory;
    private bool changingGroupPicker;

    public MainForm()
    {
        InitializeComponent();
        details = new DetailsForm();
        EnableDrag(brandLabel);
        EnableDrag(brandDot);
        PositionCommitted += Widget_PositionCommitted;
        messageInput.TextChanged += (_, _) => UpdateSendButton();
        details.Report.ReportDateChanged += ActivityReportView_ReportDateChanged;
        details.Report.DeleteRequested += ActivityReportView_DeleteRequested;
        activityState.Changed += ActivityState_Changed;
        WireSettingsControls();
    }

    protected override int CornerRadius => Theme.WindowRadius;
    protected override bool ShowWithoutActivation => true;

    protected override void OnLoad(EventArgs e)
    {
        LoadLocalData();
        RestoreWidgetPosition();
        base.OnLoad(e);
    }

    protected override void OnShown(EventArgs e)
    {
        base.OnShown(e);
        RestoreWidgetPosition();
        if (!EnsureNickname())
        {
            ExitApplication();
            return;
        }

        trayIcon.Icon = SystemIcons.Application;
        trayIcon.Visible = true;
        RefreshActivity();
        activityTimer.Start();
    }

    protected override void OnFormClosing(FormClosingEventArgs e)
    {
        base.OnFormClosing(e);
        if (e.Cancel)
        {
            exitRequested = false;
            return;
        }

        if (!exitRequested && trayIcon.Visible && e.CloseReason == CloseReason.UserClosing)
        {
            e.Cancel = true;
            details.Hide();
            Hide();
            return;
        }

        if (activityHistory is not null && !activityHistory.Finish(DateTimeOffset.UtcNow) &&
            e.CloseReason == CloseReason.UserClosing)
        {
            ShowMainWindow();
            e.Cancel = !PromptDialog.Confirm(this, "활동 기록 저장 실패", "활동 기록을 저장하지 못했습니다. 종료하시겠습니까?", "종료");
        }

        if (e.Cancel)
        {
            exitRequested = false;
        }
        else
        {
            activityTimer.Stop();
            trayIcon.Visible = false;
        }
    }

    private Size PreferredWidgetSize => new(LogicalToDeviceUnits(Theme.WidgetWidth), LogicalToDeviceUnits(Theme.WidgetHeight));

    private void RestoreWidgetPosition()
    {
        Point? point = overlayPreferences.X is int x && overlayPreferences.Y is int y ? new Point(x, y) : null;
        Screen screen = point is Point saved
            ? Screen.FromPoint(saved)
            : Screen.PrimaryScreen ?? Screen.FromPoint(Point.Empty);
        PlaceOnScreen(screen, point, PreferredWidgetSize);
    }

    private void Widget_PositionCommitted(object? sender, EventArgs e)
    {
        overlayPreferences = overlayPreferences with { X = Left, Y = Top };
        SaveOverlayPreferences();
    }

    private void ActivityTimer_Tick(object? sender, EventArgs e)
    {
        RefreshActivity();
        if (Visible && WindowState == FormWindowState.Normal && !IsDragging)
        {
            PlaceOnScreen(Screen.FromRectangle(Bounds), Location, PreferredWidgetSize);
        }
    }

    private void RefreshActivity()
    {
        string? recordedProgram = null;
        TimeSpan awayOverrun = TimeSpan.Zero;
        if (activityState.Mode == ActivityMode.Automatic)
        {
            var (processName, isAway, overrun) = activityDetection.Detect();
            activityState.ApplyAutomatic(processName, isAway);
            recordedProgram = activityState.ActivityName;
            awayOverrun = overrun;
        }

        DateTimeOffset now = DateTimeOffset.UtcNow;
        activityHistory?.Observe(recordedProgram, now, awayOverrun);
        ShowOwnState();
        RefreshReports(now);
    }

    private void RefreshReports(DateTimeOffset now)
    {
        if (activityHistory is not ActivityHistoryService history || !details.ShowsReport)
        {
            return;
        }

        bool statistics = details.Page == DetailsPage.Statistics;
        ActivityDayReport report = statistics && details.Report.ShowsAllTime
            ? history.GetTotalReport(now)
            : history.GetDayReport(details.Report.SelectedDate, now);
        details.Report.ShowReport(report, statistics, history.SaveFailed);
    }

    private void ActivityReportView_ReportDateChanged(object? sender, EventArgs e) => RefreshReports(DateTimeOffset.UtcNow);

    private void ActivityReportView_DeleteRequested(object? sender, EventArgs e)
    {
        DateOnly day = details.Report.SelectedDate;
        if (activityHistory is not ActivityHistoryService history ||
            !PromptDialog.Confirm(details, "기록 삭제", $"{day:yyyy-MM-dd}의 활동 기록을 삭제하시겠습니까?", "삭제"))
        {
            return;
        }

        DateTimeOffset now = DateTimeOffset.UtcNow;
        if (!history.DeleteDay(day, now))
        {
            PromptDialog.Alert(details, "활동 기록", "활동 기록을 삭제하지 못했습니다. 다시 시도하세요.");
        }
        RefreshReports(now);
    }

    private void ActivityState_Changed(object? sender, EventArgs e)
    {
        ShowOwnState();
        details.Groups.ShowOwnState(activityState);
        UpdateSendButton();
    }

    private void ShowOwnState()
    {
        bool active = activityState.ActivityName is not null;
        memberList.ShowSelf(appSettings.Nickname, ActivityDisplayText.ForActivity(activityState),
            ActivityDisplayText.ForMessage(activityState), active,
            active ? ActivityDisplayText.ForDuration(activityState.Elapsed) : string.Empty);
    }

    private void GroupService_Changed(object? sender, EventArgs e)
    {
        details.Groups.RefreshGroups();
        RefreshWidgetGroups();
    }

    private void UnsubscribeFromGroupService()
    {
        if (groupService is not null) groupService.Changed -= GroupService_Changed;
    }

    private sealed record GroupChoice(Group? Group)
    {
        public override string ToString() => Group?.Name ?? "선택할 로컬 그룹 없음";
    }

    private void RefreshWidgetGroups()
    {
        Group? selected = groupService?.SelectedGroup;
        changingGroupPicker = true;
        groupPicker.BeginUpdate();
        try
        {
            groupPicker.Items.Clear();
            if (groupService is not null)
            {
                foreach (Group group in groupService.Groups)
                {
                    int index = groupPicker.Items.Add(new GroupChoice(group));
                    if (group.Id == selected?.Id) groupPicker.SelectedIndex = index;
                }
            }
            if (groupPicker.Items.Count == 0)
            {
                groupPicker.Items.Add(new GroupChoice(null));
                groupPicker.SelectedIndex = 0;
            }
            groupPicker.Enabled = selected is not null;
        }
        finally
        {
            groupPicker.EndUpdate();
            changingGroupPicker = false;
        }
        memberList.ShowGroup(selected);
        ShowOwnState();
    }

    private void GroupPicker_SelectedIndexChanged(object? sender, EventArgs e)
    {
        if (!changingGroupPicker && groupPicker.SelectedItem is GroupChoice { Group: Group group } &&
            groupService?.SelectGroup(group.Id) is string error)
        {
            RefreshWidgetGroups();
            PromptDialog.Alert(this, "로컬 그룹", error);
        }
    }

    private void UpdateSendButton() => sendButton.Enabled = messageInput.Text.Trim() != activityState.Message;

    private void SendButton_Click(object? sender, EventArgs e)
    {
        string message = messageInput.Text.Trim();
        if (!ActivityState.IsValidMessage(message))
        {
            PromptDialog.Alert(this, "한마디", "한마디는 최대 60자까지 저장할 수 있습니다.");
            return;
        }
        if (!messageStorage.TrySave(message))
        {
            PromptDialog.Alert(this, "한마디", "한마디를 저장하지 못했습니다. 다시 시도하세요.");
            return;
        }

        activityState.SetMessage(message);
        messageInput.Text = message;
        UpdateSendButton();
    }

    private void ModeButton_Click(object? sender, EventArgs e)
    {
        autoModeItem.Checked = appSettings.Mode == ActivityMode.Automatic;
        manualModeItem.Checked = appSettings.Mode == ActivityMode.Manual;
        hiddenModeItem.Checked = appSettings.Mode == ActivityMode.Hidden;
        modeMenu.Show(modeButton, Point.Empty, ToolStripDropDownDirection.AboveLeft);
    }

    private void AutoModeItem_Click(object? sender, EventArgs e) => ChangeActivityMode(ActivityMode.Automatic);
    private void HiddenModeItem_Click(object? sender, EventArgs e) => ChangeActivityMode(ActivityMode.Hidden);

    private void ManualModeItem_Click(object? sender, EventArgs e)
    {
        using var dialog = new GroupEditDialog();
        string activity = activityState.Mode == ActivityMode.Manual ? activityState.ActivityName ?? "" : "";
        dialog.EditName(this, "수동 활동", activity, value =>
        {
            if (string.IsNullOrWhiteSpace(value)) return "표시할 활동을 입력하세요.";

            ChangeActivityMode(ActivityMode.Manual, dialog);
            activityState.SetManualActivity(value);
            return null;
        }, "현재 활동");
    }

    private void PinButton_Click(object? sender, EventArgs e) => ChangeTopMost(!overlayPreferences.TopMost);
    private void SettingsButton_Click(object? sender, EventArgs e) => OpenDetails(DetailsPage.Settings);
    private void GroupsButton_Click(object? sender, EventArgs e) => OpenDetails(DetailsPage.Groups);
    private void HistoryButton_Click(object? sender, EventArgs e) => OpenDetails(DetailsPage.History);
    private void StatisticsButton_Click(object? sender, EventArgs e) => OpenDetails(DetailsPage.Statistics);
    private void MinimizeButton_Click(object? sender, EventArgs e) => WindowState = FormWindowState.Minimized;
    private void CloseButton_Click(object? sender, EventArgs e) => Close();

    private void OpenDetails(DetailsPage page)
    {
        details.Open(this, page);
        RefreshReports(DateTimeOffset.UtcNow);
    }
}
