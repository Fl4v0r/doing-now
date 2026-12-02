using DoingNow.Models;
using DoingNow.Services;

namespace DoingNow.Forms;

public partial class MainForm
{
    private readonly LocalStorageService settingsStorage = new(Path.Combine(DataDirectory, "app-settings.json"));
    private AppSettings appSettings = new();
    private bool syncingControls;
    private bool exitRequested;

    private void WireSettingsControls()
    {
        details.Settings.NicknameEditRequested += SettingsView_NicknameEditRequested;
        details.Settings.ModeChanged += SettingsView_ModeChanged;
        details.Settings.OverlayChanged += SettingsView_OverlayChanged;
        details.Settings.DefaultPositionRequested += SettingsView_DefaultPositionRequested;
        details.Settings.ResetRequested += SettingsView_ResetRequested;
    }

    private void LoadLocalData()
    {
        appSettings = (settingsStorage.Load<AppSettings>() ?? new AppSettings()).Normalize();
        overlayPreferences = overlayStorage.Load<OverlayPreferences>() ?? new OverlayPreferences();
        activityState.Reset();
        activityState.SetMode(appSettings.Mode);
        activityState.SetMessage(messageStorage.Load());
        messageInput.Text = activityState.Message;
        UpdateSendButton();

        activityHistory = new ActivityHistoryService(
            new LocalStorageService(Path.Combine(DataDirectory, "activity-history.json")), TimeZoneInfo.Local);
        UnsubscribeFromGroupService();
        groupService = new GroupService(new LocalStorageService(Path.Combine(DataDirectory, "groups.json")));
        details.Groups.Bind(groupService);
        details.Groups.ShowOwnState(activityState);
        groupService.Changed += GroupService_Changed;

        ApplyNickname();
        SyncSettingsControls();
        RefreshWidgetGroups();
    }

    private bool EnsureNickname(IWin32Window? owner = null)
    {
        if (appSettings.Nickname.Length > 0)
        {
            return true;
        }

        using var dialog = new GroupEditDialog();
        return dialog.EditName(owner ?? this, "닉네임 설정", string.Empty, SaveNickname, "닉네임") == DialogResult.OK;
    }

    private string? SaveNickname(string text)
    {
        string nickname = text.Trim();
        if (nickname.Length == 0)
        {
            return "닉네임을 입력하세요.";
        }

        AppSettings updated = appSettings with { Nickname = nickname };
        if (!settingsStorage.TrySave(updated))
        {
            return "닉네임을 저장하지 못했습니다.";
        }

        appSettings = updated;
        ApplyNickname();
        return null;
    }

    private void ApplyNickname()
    {
        details.Settings.ShowNickname(appSettings.Nickname);
        details.Groups.ShowOwnName(appSettings.Nickname);
        ShowOwnState();
    }

    private void SyncSettingsControls()
    {
        syncingControls = true;
        try
        {
            TopMost = overlayPreferences.TopMost;
            pinButton.SetSelected(TopMost);
            string pinLabel = TopMost ? "항상 위에 · 켜짐" : "항상 위에 · 꺼짐";
            pinButton.AccessibleName = pinLabel;
            hints.SetToolTip(pinButton, pinLabel);
            string modeLabel = appSettings.Mode switch
            {
                ActivityMode.Manual => "활동 표시 · 수동 입력",
                ActivityMode.Hidden => "활동 표시 · 꺼짐",
                _ => "활동 표시 · 자동 감지"
            };
            modeButton.AccessibleName = modeLabel;
            hints.SetToolTip(modeButton, modeLabel);
            details.Settings.ShowOptions(appSettings.Mode, overlayPreferences);
        }
        finally
        {
            syncingControls = false;
        }
    }

    private void SettingsView_NicknameEditRequested(object? sender, EventArgs e)
    {
        using var dialog = new GroupEditDialog();
        if (dialog.EditName(details, "닉네임 변경", appSettings.Nickname, SaveNickname, "닉네임") == DialogResult.OK)
        {
            details.Settings.ShowFeedback("닉네임을 저장했습니다.");
        }
    }

    private void ChangeActivityMode(ActivityMode mode, IWin32Window? owner = null)
    {
        if (syncingControls || appSettings.Mode == mode)
        {
            return;
        }

        appSettings = appSettings with { Mode = mode };
        bool saved = settingsStorage.TrySave(appSettings);
        activityState.SetMode(mode);
        RefreshActivity();
        SyncSettingsControls();
        details.Settings.ShowFeedback(saved ? null : "활동 표시 방식을 저장하지 못했습니다.", !saved);
        if (!saved && !details.Settings.Visible)
        {
            PromptDialog.Alert(owner ?? this, "설정", "활동 표시 방식을 저장하지 못했습니다.");
        }
    }

    private void SettingsView_ModeChanged(object? sender, EventArgs e) => ChangeActivityMode(details.Settings.SelectedMode);
    private void SettingsView_OverlayChanged(object? sender, EventArgs e) => ChangeTopMost(details.Settings.OverlayTopMost);

    private void ChangeTopMost(bool topMost)
    {
        if (syncingControls || overlayPreferences.TopMost == topMost)
        {
            return;
        }

        overlayPreferences = overlayPreferences with { TopMost = topMost };
        SaveOverlayPreferences();
    }

    private void SettingsView_DefaultPositionRequested(object? sender, EventArgs e)
    {
        overlayPreferences = overlayPreferences with { X = null, Y = null };
        RestoreWidgetPosition();
        SaveOverlayPreferences();
    }

    private void SaveOverlayPreferences()
    {
        bool saved = overlayStorage.TrySave(overlayPreferences);
        details.Settings.ShowFeedback(saved ? null : "위젯 설정을 저장하지 못했습니다.", !saved);
        localLabel.Text = saved || details.Settings.Visible ? "로컬 전용" : "위젯 설정 저장 실패";
        SyncSettingsControls();
    }

    private void SettingsView_ResetRequested(object? sender, EventArgs e)
    {
        if (!PromptDialog.Confirm(details, "모든 데이터 초기화",
                "닉네임, 한마디, 그룹, 활동 기록과 설정을 모두 초기화하시겠습니까?", "초기화"))
        {
            return;
        }

        if (!DataResetService.TryReset(DataDirectory, out string? remainingDirectory))
        {
            details.Settings.ShowFeedback("데이터를 초기화하지 못했습니다.", error: true);
            return;
        }

        activityTimer.Stop();
        LoadLocalData();
        RestoreWidgetPosition();
        localLabel.Text = "로컬 전용";
        details.Settings.ShowFeedback("데이터를 초기화했습니다.");
        if (remainingDirectory is not null)
        {
            PromptDialog.Alert(details, "데이터 초기화", $"이전 데이터 일부가 이 폴더에 남아 있습니다.\r\n{remainingDirectory}");
        }

        if (!EnsureNickname(details))
        {
            ExitApplication();
            return;
        }

        RefreshActivity();
        activityTimer.Start();
    }

    private void TrayShowItem_Click(object? sender, EventArgs e) => ShowMainWindow();
    private void TrayIcon_DoubleClick(object? sender, EventArgs e) => ShowMainWindow();

    private void ShowMainWindow()
    {
        Show();
        if (WindowState == FormWindowState.Minimized)
        {
            WindowState = FormWindowState.Normal;
        }
        Activate();
    }

    private void TrayExitItem_Click(object? sender, EventArgs e) => ExitApplication();

    private void ExitApplication()
    {
        exitRequested = true;
        Close();
    }
}
