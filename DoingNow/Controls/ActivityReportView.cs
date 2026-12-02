using DoingNow.Models;
using DoingNow.Utilities;

namespace DoingNow.Controls;

public partial class ActivityReportView : UserControl
{
    public ActivityReportView()
    {
        InitializeComponent();
    }

    internal event EventHandler? ReportDateChanged;
    internal event EventHandler? DeleteRequested;
    internal DateOnly SelectedDate => DateOnly.FromDateTime(datePicker.Value);
    internal bool ShowsAllTime => allTimeCheckBox.Checked;

    internal void ShowReport(ActivityDayReport report, bool statistics, bool saveFailed)
    {
        historyList.Visible = !statistics;
        chartHost.Visible = statistics;
        deleteButton.Visible = !statistics;
        allTimeCheckBox.Visible = statistics;
        datePicker.Enabled = !statistics || !ShowsAllTime;
        deleteButton.Enabled = report.Records.Count > 0;
        summaryLabel.Text = statistics
            ? $"총 활동 시간  {ActivityDisplayText.ForDuration(report.Total)}    |    최다 사용  {report.Programs.FirstOrDefault()?.Program ?? "—"}"
            : report.Records.Count == 0 ? "선택한 날짜의 활동 기록이 없습니다." : $"활동 기록 {report.Records.Count:N0}건";
        feedbackLabel.Text = saveFailed ? "활동 기록 저장 실패 · 다시 시도 중" : string.Empty;

        if (statistics)
        {
            chart.ShowPrograms(report.Programs);
        }
        else
        {
            ShowRecords(report.Records);
        }
    }

    private void ShowRecords(IReadOnlyList<ActivityRecord> records)
    {
        historyList.BeginUpdate();
        try
        {
            while (historyList.Items.Count > records.Count)
            {
                historyList.Items.RemoveAt(historyList.Items.Count - 1);
            }

            for (int index = 0; index < records.Count; index++)
            {
                ActivityRecord record = records[index];
                DateTimeOffset end = record.EndedAt.ToLocalTime();
                string endText = record.IsOngoing
                    ? "진행 중"
                    : DateOnly.FromDateTime(end.DateTime) > SelectedDate ? $"익일 {end:HH:mm:ss}" : $"{end:HH:mm:ss}";
                string[] values = [
                    record.Program, $"{record.StartedAt.ToLocalTime():HH:mm:ss}", endText,
                    ActivityDisplayText.ForDuration(record.Duration)
                ];
                if (index == historyList.Items.Count)
                {
                    historyList.Items.Add(new ListViewItem(values));
                    continue;
                }

                ListViewItem row = historyList.Items[index];
                for (int column = 0; column < values.Length; column++)
                {
                    if (row.SubItems[column].Text != values[column])
                    {
                        row.SubItems[column].Text = values[column];
                    }
                }
            }
        }
        finally
        {
            historyList.EndUpdate();
        }
    }

    private void DatePicker_ValueChanged(object? sender, EventArgs e)
    {
        ReportDateChanged?.Invoke(this, EventArgs.Empty);
    }

    private void DeleteButton_Click(object? sender, EventArgs e)
    {
        DeleteRequested?.Invoke(this, EventArgs.Empty);
    }

    private void TodayButton_Click(object? sender, EventArgs e)
    {
        allTimeCheckBox.Checked = false;
        datePicker.Value = DateTime.Today;
    }

    private void AllTimeCheckBox_CheckedChanged(object? sender, EventArgs e)
    {
        ReportDateChanged?.Invoke(this, EventArgs.Empty);
    }

    private void HistoryList_Resize(object? sender, EventArgs e)
    {
        int width = Math.Max(0, historyList.ClientSize.Width - SystemInformation.VerticalScrollBarWidth);
        startedColumn.Width = width * 20 / 100;
        endedColumn.Width = width * 22 / 100;
        elapsedColumn.Width = width * 20 / 100;
        programColumn.Width = width - startedColumn.Width - endedColumn.Width - elapsedColumn.Width;
    }
}
