namespace DoingNow.Forms;

internal enum DetailsPage { Groups, History, Statistics, Settings }

public partial class DetailsForm : FramelessForm
{
    public DetailsForm()
    {
        InitializeComponent();
        EnableDrag(titleLabel);
    }

    internal Controls.GroupsView Groups => groupsView;
    internal Controls.ActivityReportView Report => reportView;
    internal Controls.SettingsView Settings => settingsView;
    internal DetailsPage Page { get; private set; }
    internal bool ShowsReport => Visible && (Page == DetailsPage.History || Page == DetailsPage.Statistics);

    internal void Open(MainForm owner, DetailsPage page)
    {
        Page = page;
        (string title, string description) = page switch
        {
            DetailsPage.Groups => ("그룹 관리", "로컬 그룹과 테스트 구성원을 관리합니다."),
            DetailsPage.History => ("활동 기록", "날짜별 프로그램 사용 기록을 조회하고 삭제합니다."),
            DetailsPage.Statistics => ("활동 통계", "날짜별 또는 전체 기간의 프로그램별 사용량을 확인합니다."),
            _ => ("설정", "프로필, 활동 표시 방식, 위젯과 로컬 데이터를 관리합니다.")
        };
        Text = titleLabel.Text = title;
        descriptionLabel.Text = description;
        groupsView.Visible = page == DetailsPage.Groups;
        reportView.Visible = page is DetailsPage.History or DetailsPage.Statistics;
        settingsView.Visible = page == DetailsPage.Settings;

        if (!Visible)
        {
            PlaceBeside(owner);
            Show(owner);
            PlaceBeside(owner);
        }
        Activate();
    }

    private void PlaceBeside(Form owner)
    {
        Screen screen = Screen.FromRectangle(owner.Bounds);
        int left = owner.Left - Width - LogicalToDeviceUnits(12);
        if (left < screen.WorkingArea.Left)
        {
            left = screen.WorkingArea.Left + (screen.WorkingArea.Width - Width) / 2;
        }
        PlaceOnScreen(screen, new Point(left, owner.Bottom - Height));
    }

    protected override void OnFormClosing(FormClosingEventArgs e)
    {
        base.OnFormClosing(e);
        if (e.CloseReason == CloseReason.UserClosing && !e.Cancel)
        {
            e.Cancel = true;
            Hide();
        }
    }

    private void CloseButton_Click(object? sender, EventArgs e) => Close();
}
