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
        settingsView.NicknameSubmitted += SettingsView_NicknameSubmitted;
        settingsView.ModeChanged += SettingsView_ModeChanged;
        settingsView.OverlayChanged += SettingsView_OverlayChanged;
        settingsView.DefaultPositionRequested += SettingsView_DefaultPositionRequested;
        settingsView.ResetRequested += SettingsView_ResetRequested;
        overlayVisibleCheckBox.CheckedChanged += OverlayPreferences_Changed;
        overlayTopMostCheckBox.CheckedChanged += OverlayPreferences_Changed;
    }

    private void LoadLocalData()
    {
        appSettings = (settingsStorage.Load<AppSettings>() ?? new AppSettings()).Normalize();
        overlayPreferences = overlayStorage.Load<OverlayPreferences>() ?? new OverlayPreferences();
        activityState.Reset();
        activityState.SetMode(appSettings.Mode);
        activityState.SetMessage(messageStorage.Load());
        dashboardView.ClearManualActivity();
        dashboardView.MessageDraft = activityState.Message;
        activityHistory = new ActivityHistoryService(
            new LocalStorageService(Path.Combine(DataDirectory, "activity-history.json")), TimeZoneInfo.Local);
        UnsubscribeFromGroupService();
        groupService = new GroupService(new LocalStorageService(Path.Combine(DataDirectory, "groups.json")));
        groupsView.Bind(groupService);
        groupsView.ShowOwnState(activityState);
        groupService.Changed += GroupService_Changed;
        ApplyNickname();
        SyncSettingsControls();
    }

    private bool EnsureNickname()
    {
        if (appSettings.Nickname.Length > 0)
        {
            return true;
        }

        using var dialog = new GroupEditDialog();
        return dialog.EditName(this, "닉네임 설정", string.Empty, SaveNickname, "닉네임") == DialogResult.OK;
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
        settingsView.ShowNickname(appSettings.Nickname);
        groupsView.ShowOwnName(appSettings.Nickname);
        overlay?.ShowOwnName(appSettings.Nickname);
    }

    private void SyncSettingsControls()
    {
        syncingControls = true;
        try
        {
            dashboardView.SetMode(appSettings.Mode);
            overlayVisibleCheckBox.Checked = overlayPreferences.Visible;
            overlayTopMostCheckBox.Checked = overlayPreferences.TopMost;
            settingsView.ShowOptions(appSettings.Mode, overlayPreferences);
        }
        finally
        {
            syncingControls = false;
        }
    }

    private void SettingsView_NicknameSubmitted(object? sender, EventArgs e)
    {
        string? error = SaveNickname(settingsView.NicknameText);
        settingsView.ShowFeedback(error ?? "닉네임을 저장했습니다.", error is not null);
    }

    private void ChangeActivityMode(ActivityMode mode)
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
        settingsView.ShowFeedback(saved ? null : "활동 표시 방식을 저장하지 못했습니다.", !saved);
        if (!saved && dashboardView.Visible)
        {
            MessageBox.Show(this, "활동 표시 방식을 저장하지 못했습니다.", "설정",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    private void SettingsView_ModeChanged(object? sender, EventArgs e)
    {
        ChangeActivityMode(settingsView.SelectedMode);
    }

    private void OverlayPreferences_Changed(object? sender, EventArgs e)
    {
        ChangeOverlayOptions(overlayVisibleCheckBox.Checked, overlayTopMostCheckBox.Checked);
    }

    private void SettingsView_OverlayChanged(object? sender, EventArgs e)
    {
        ChangeOverlayOptions(settingsView.OverlayVisible, settingsView.OverlayTopMost);
    }

    private void ChangeOverlayOptions(bool visible, bool topMost)
    {
        if (syncingControls)
        {
            return;
        }

        overlayPreferences = overlayPreferences with { Visible = visible, TopMost = topMost };
        ApplyOverlayPreferences();
        SaveOverlayPreferences();
    }

    private void SettingsView_DefaultPositionRequested(object? sender, EventArgs e)
    {
        overlayPreferences = overlayPreferences with { X = null, Y = null };
        if (overlay?.Visible == true)
        {
            overlay.MoveToDefaultPosition();
        }
        SaveOverlayPreferences();
    }

    private void SaveOverlayPreferences()
    {
        bool saved = overlayStorage.TrySave(overlayPreferences);
        overlayFeedbackLabel.Text = saved ? string.Empty : "오버레이 설정 저장 실패";
        settingsView.ShowFeedback(saved ? null : "오버레이 설정을 저장하지 못했습니다.", !saved);
        SyncSettingsControls();
    }

    private void SettingsView_ResetRequested(object? sender, EventArgs e)
    {
        if (MessageBox.Show(this, "닉네임, 한마디, 그룹, 활동 기록과 설정을 모두 초기화하시겠습니까?",
                "모든 데이터 초기화", MessageBoxButtons.YesNo, MessageBoxIcon.Warning,
                MessageBoxDefaultButton.Button2) != DialogResult.Yes)
        {
            return;
        }

        if (!DataResetService.TryReset(DataDirectory, out string? remainingDirectory))
        {
            settingsView.ShowFeedback("데이터를 초기화하지 못했습니다.", error: true);
            return;
        }

        activityTimer.Stop();
        DisposeOverlay();
        LoadLocalData();
        overlayFeedbackLabel.Text = string.Empty;
        settingsView.ShowFeedback("데이터를 초기화했습니다.");
        if (remainingDirectory is not null)
        {
            MessageBox.Show(this, $"이전 데이터 일부가 이 폴더에 남아 있습니다.\n{remainingDirectory}",
                "데이터 초기화", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        if (!EnsureNickname())
        {
            ExitApplication();
            return;
        }

        RefreshActivity();
        activityTimer.Start();
    }

    private void TrayShowItem_Click(object? sender, EventArgs e)
    {
        ShowMainWindow();
    }

    private void TrayIcon_DoubleClick(object? sender, EventArgs e)
    {
        ShowMainWindow();
    }

    private void ShowMainWindow()
    {
        Show();
        if (WindowState == FormWindowState.Minimized)
        {
            WindowState = FormWindowState.Normal;
        }
        Activate();
    }

    private void TrayExitItem_Click(object? sender, EventArgs e)
    {
        ExitApplication();
    }

    private void ExitApplication()
    {
        exitRequested = true;
        Close();
    }
}
