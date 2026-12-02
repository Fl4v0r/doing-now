using DoingNow.Models;

namespace DoingNow.Controls;

public partial class SettingsView : UserControl
{
    public SettingsView()
    {
        InitializeComponent();
        modePicker.SelectedIndex = 0;
    }

    internal event EventHandler? NicknameSubmitted;
    internal event EventHandler? ModeChanged;
    internal event EventHandler? OverlayChanged;
    internal event EventHandler? DefaultPositionRequested;
    internal event EventHandler? ResetRequested;

    internal string NicknameText => nicknameBox.Text;
    internal ActivityMode SelectedMode => modePicker.SelectedIndex < 0 ? ActivityMode.Automatic : (ActivityMode)modePicker.SelectedIndex;
    internal bool OverlayVisible => overlayVisibleCheckBox.Checked;
    internal bool OverlayTopMost => overlayTopMostCheckBox.Checked;

    internal void ShowNickname(string nickname)
    {
        nicknameBox.Text = nickname;
    }

    internal void ShowOptions(ActivityMode mode, OverlayPreferences overlay)
    {
        modePicker.SelectedIndex = (int)mode;
        overlayVisibleCheckBox.Checked = overlay.Visible;
        overlayTopMostCheckBox.Checked = overlay.TopMost;
        positionValueLabel.Text = overlay.X is int x && overlay.Y is int y
            ? $"저장 위치  ·  X {x}, Y {y}"
            : "기본 위치  ·  주 화면 오른쪽 아래";
    }

    internal void ShowFeedback(string? text, bool error = false)
    {
        feedbackLabel.ForeColor = error ? Color.FromArgb(255, 174, 180) : Color.FromArgb(173, 187, 210);
        feedbackLabel.Text = text ?? string.Empty;
    }

    private void NicknameSaveButton_Click(object? sender, EventArgs e)
    {
        NicknameSubmitted?.Invoke(this, EventArgs.Empty);
    }

    private void ModePicker_SelectedIndexChanged(object? sender, EventArgs e)
    {
        ModeChanged?.Invoke(this, EventArgs.Empty);
    }

    private void OverlayCheckBox_CheckedChanged(object? sender, EventArgs e)
    {
        OverlayChanged?.Invoke(this, EventArgs.Empty);
    }

    private void DefaultPositionButton_Click(object? sender, EventArgs e)
    {
        DefaultPositionRequested?.Invoke(this, EventArgs.Empty);
    }

    private void ResetButton_Click(object? sender, EventArgs e)
    {
        ResetRequested?.Invoke(this, EventArgs.Empty);
    }
}
