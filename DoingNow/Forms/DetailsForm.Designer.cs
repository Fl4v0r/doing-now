using DoingNow.Controls;
using DoingNow.Utilities;

namespace DoingNow.Forms;

partial class DetailsForm
{
    private TableLayoutPanel detailsLayout = null!;
    private TableLayoutPanel headerLayout = null!;
    private Label titleLabel = null!;
    private ThemeButton closeButton = null!;
    private Label descriptionLabel = null!;
    private Panel contentHost = null!;
    private GroupsView groupsView = null!;
    private ActivityReportView reportView = null!;
    private SettingsView settingsView = null!;

    private void InitializeComponent()
    {
        detailsLayout = new TableLayoutPanel();
        detailsLayout.Name = "detailsLayout";
        headerLayout = new TableLayoutPanel();
        headerLayout.Name = "headerLayout";
        titleLabel = new Label();
        titleLabel.Name = "titleLabel";
        closeButton = new ThemeButton();
        closeButton.Name = "closeButton";
        descriptionLabel = new Label();
        descriptionLabel.Name = "descriptionLabel";
        contentHost = new Panel();
        contentHost.Name = "contentHost";
        groupsView = new GroupsView();
        groupsView.Name = "groupsView";
        reportView = new ActivityReportView();
        reportView.Name = "reportView";
        settingsView = new SettingsView();
        settingsView.Name = "settingsView";
        SuspendLayout();

        detailsLayout.Dock = DockStyle.Fill;
        detailsLayout.Padding = new Padding(Theme.Inset);
        detailsLayout.ColumnCount = 1;
        detailsLayout.RowCount = 3;
        detailsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        detailsLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 36F));
        detailsLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 36F));
        detailsLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        detailsLayout.Controls.Add(headerLayout, 0, 0);
        detailsLayout.Controls.Add(descriptionLabel, 0, 1);
        detailsLayout.Controls.Add(contentHost, 0, 2);

        headerLayout.Dock = DockStyle.Fill;
        headerLayout.Margin = Padding.Empty;
        headerLayout.ColumnCount = 2;
        headerLayout.RowCount = 1;
        headerLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        headerLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 36F));
        headerLayout.Controls.Add(titleLabel, 0, 0);
        headerLayout.Controls.Add(closeButton, 1, 0);

        titleLabel.Dock = DockStyle.Fill;
        titleLabel.Margin = Padding.Empty;
        titleLabel.ForeColor = Theme.Text;
        titleLabel.Font = new Font(Theme.FontFamily, 15F, FontStyle.Bold);
        titleLabel.TextAlign = ContentAlignment.MiddleLeft;
        titleLabel.UseMnemonic = false;

        closeButton.Dock = DockStyle.Fill;
        closeButton.Margin = Padding.Empty;
        closeButton.BackColor = Theme.Background;
        closeButton.ForeColor = Theme.Secondary;
        closeButton.AccessibleName = "상세 창 닫기";
        closeButton.Icon = WidgetIcon.Close;
        closeButton.Click += CloseButton_Click;

        descriptionLabel.Dock = DockStyle.Fill;
        descriptionLabel.Margin = Padding.Empty;
        descriptionLabel.TextAlign = ContentAlignment.MiddleLeft;
        descriptionLabel.ForeColor = Theme.Secondary;

        contentHost.Dock = DockStyle.Fill;
        contentHost.Margin = Padding.Empty;
        contentHost.Controls.Add(groupsView);
        contentHost.Controls.Add(reportView);
        contentHost.Controls.Add(settingsView);

        groupsView.Dock = DockStyle.Fill;
        reportView.Dock = DockStyle.Fill;
        reportView.Visible = false;
        settingsView.Dock = DockStyle.Fill;
        settingsView.Visible = false;

        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        ClientSize = new Size(712, 520);
        Font = new Font(Theme.FontFamily, 10F);
        FormBorderStyle = FormBorderStyle.None;
        Name = "DetailsForm";
        ShowInTaskbar = false;
        StartPosition = FormStartPosition.Manual;
        Controls.Add(detailsLayout);
        ResumeLayout(false);
    }
}
