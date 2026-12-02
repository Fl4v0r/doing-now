using System.ComponentModel;
using DoingNow.Models;
using DoingNow.Services;

namespace DoingNow.Controls;

public partial class DashboardView : UserControl
{
    public DashboardView()
    {
        InitializeComponent();
        modeComboBox.SelectedIndex = 0;
    }

    internal event EventHandler? ModeChanged;
    internal event EventHandler? ManualActivitySubmitted;
    internal event EventHandler? MessageSubmitted;
    internal event EventHandler? MessageDeleted;

    internal ActivityMode SelectedMode => modeComboBox.SelectedIndex switch
    {
        1 => ActivityMode.Manual,
        2 => ActivityMode.Hidden,
        _ => ActivityMode.Automatic
    };

    internal string ManualActivityText => manualActivityTextBox.Text.Trim();

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    internal string MessageDraft
    {
        get => messageTextBox.Text.Trim();
        set => messageTextBox.Text = value;
    }

    internal void ShowState(ActivityState state)
    {
        activityValueLabel.Text = state.ActivityName ?? (state.Mode switch
        {
            ActivityMode.Hidden => "표시 꺼짐",
            ActivityMode.Manual => "활동을 입력하세요",
            _ => state.IsAway ? "자리 비움" : "감지 대기 중"
        });

        TimeSpan elapsed = state.Elapsed;
        durationValueLabel.Text = state.ActivityName is null
            ? "—"
            : $"{(long)elapsed.TotalHours:00}:{elapsed.Minutes:00}:{elapsed.Seconds:00}";
        messageValueLabel.Text = state.Message.Length == 0 ? "등록된 한마디 없음" : state.Message;
    }

    private void ModeComboBox_SelectedIndexChanged(object? sender, EventArgs e)
    {
        bool isManual = SelectedMode == ActivityMode.Manual;
        manualActivityTextBox.Enabled = isManual;
        manualApplyButton.Enabled = isManual;
        ModeChanged?.Invoke(this, EventArgs.Empty);
    }

    private void ManualApplyButton_Click(object? sender, EventArgs e)
    {
        ManualActivitySubmitted?.Invoke(this, EventArgs.Empty);
    }

    private void MessageSaveButton_Click(object? sender, EventArgs e)
    {
        MessageSubmitted?.Invoke(this, EventArgs.Empty);
    }

    private void MessageDeleteButton_Click(object? sender, EventArgs e)
    {
        MessageDeleted?.Invoke(this, EventArgs.Empty);
    }
}
