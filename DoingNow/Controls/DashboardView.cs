using System.ComponentModel;
using DoingNow.Models;
using DoingNow.Services;
using DoingNow.Utilities;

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

    internal void SetMode(ActivityMode mode)
    {
        modeComboBox.SelectedIndex = (int)mode;
    }

    internal void ClearManualActivity()
    {
        manualActivityTextBox.Clear();
    }

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    internal string MessageDraft
    {
        get => messageTextBox.Text.Trim();
        set => messageTextBox.Text = value;
    }

    internal void ShowState(ActivityState state)
    {
        activityValueLabel.Text = ActivityDisplayText.ForActivity(state);

        durationValueLabel.Text = state.ActivityName is null
            ? "—"
            : ActivityDisplayText.ForDuration(state.Elapsed);
        messageValueLabel.Text = ActivityDisplayText.ForMessage(state);
    }

    internal void ShowToday(ActivityDayReport report)
    {
        totalTimeValueLabel.Text = ActivityDisplayText.ForDuration(report.Total);
        topProgramValueLabel.Text = report.Programs.FirstOrDefault()?.Program ?? "—";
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
