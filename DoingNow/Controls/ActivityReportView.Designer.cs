namespace DoingNow.Controls;

partial class ActivityReportView
{
    private TableLayoutPanel reportLayout = null!;
    private TableLayoutPanel toolbarLayout = null!;
    private DateTimePicker datePicker = null!;
    private Button deleteButton = null!;
    private CheckBox allTimeCheckBox = null!;
    private Label summaryLabel = null!;
    private Panel reportHost = null!;
    private ListView historyList = null!;
    private ColumnHeader programColumn = null!;
    private ColumnHeader startedColumn = null!;
    private ColumnHeader endedColumn = null!;
    private ColumnHeader elapsedColumn = null!;
    private Panel chartHost = null!;
    private ActivityChart chart = null!;
    private Label feedbackLabel = null!;

    private void InitializeComponent()
    {
        reportLayout = new TableLayoutPanel();
        toolbarLayout = new TableLayoutPanel();
        datePicker = new DateTimePicker();
        deleteButton = new Button();
        allTimeCheckBox = new CheckBox();
        summaryLabel = new Label();
        reportHost = new Panel();
        historyList = new ListView();
        programColumn = new ColumnHeader();
        startedColumn = new ColumnHeader();
        endedColumn = new ColumnHeader();
        elapsedColumn = new ColumnHeader();
        chartHost = new Panel();
        chart = new ActivityChart();
        feedbackLabel = new Label();

        reportLayout.SuspendLayout();
        toolbarLayout.SuspendLayout();
        reportHost.SuspendLayout();
        chartHost.SuspendLayout();
        SuspendLayout();

        reportLayout.ColumnCount = 1;
        reportLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        reportLayout.RowCount = 4;
        reportLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 38F));
        reportLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 44F));
        reportLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        reportLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 28F));
        reportLayout.Dock = DockStyle.Fill;
        reportLayout.Name = "reportLayout";
        reportLayout.Controls.Add(toolbarLayout, 0, 0);
        reportLayout.Controls.Add(summaryLabel, 0, 1);
        reportLayout.Controls.Add(reportHost, 0, 2);
        reportLayout.Controls.Add(feedbackLabel, 0, 3);

        toolbarLayout.ColumnCount = 3;
        toolbarLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 158F));
        toolbarLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        toolbarLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 148F));
        toolbarLayout.RowCount = 1;
        toolbarLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        toolbarLayout.Dock = DockStyle.Fill;
        toolbarLayout.Margin = Padding.Empty;
        toolbarLayout.Name = "toolbarLayout";
        toolbarLayout.Controls.Add(datePicker, 0, 0);
        toolbarLayout.Controls.Add(deleteButton, 2, 0);
        toolbarLayout.Controls.Add(allTimeCheckBox, 1, 0);

        datePicker.AccessibleName = "활동 조회 날짜";
        datePicker.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        datePicker.CustomFormat = "yyyy-MM-dd";
        datePicker.Format = DateTimePickerFormat.Custom;
        datePicker.Margin = Padding.Empty;
        datePicker.Name = "datePicker";
        datePicker.TabIndex = 0;
        datePicker.ValueChanged += DatePicker_ValueChanged;

        deleteButton.BackColor = Color.FromArgb(51, 45, 64);
        deleteButton.Dock = DockStyle.Fill;
        deleteButton.FlatAppearance.BorderSize = 0;
        deleteButton.FlatStyle = FlatStyle.Flat;
        deleteButton.ForeColor = Color.FromArgb(239, 244, 255);
        deleteButton.Margin = new Padding(0, 2, 0, 2);
        deleteButton.Name = "deleteButton";
        deleteButton.TabIndex = 1;
        deleteButton.Text = "이 날짜 기록 삭제";
        deleteButton.UseVisualStyleBackColor = false;
        deleteButton.Click += DeleteButton_Click;

        allTimeCheckBox.Dock = DockStyle.Fill;
        allTimeCheckBox.ForeColor = Color.FromArgb(239, 244, 255);
        allTimeCheckBox.Margin = new Padding(12, 0, 0, 0);
        allTimeCheckBox.Name = "allTimeCheckBox";
        allTimeCheckBox.TabIndex = 1;
        allTimeCheckBox.Text = "전체 기간";
        allTimeCheckBox.Visible = false;
        allTimeCheckBox.CheckedChanged += AllTimeCheckBox_CheckedChanged;

        summaryLabel.AutoEllipsis = true;
        summaryLabel.Dock = DockStyle.Fill;
        summaryLabel.ForeColor = Color.FromArgb(173, 187, 210);
        summaryLabel.Margin = Padding.Empty;
        summaryLabel.Name = "summaryLabel";
        summaryLabel.TextAlign = ContentAlignment.MiddleLeft;
        summaryLabel.UseMnemonic = false;

        reportHost.Dock = DockStyle.Fill;
        reportHost.Margin = Padding.Empty;
        reportHost.Name = "reportHost";
        reportHost.TabIndex = 1;
        reportHost.Controls.Add(historyList);
        reportHost.Controls.Add(chartHost);

        historyList.AccessibleName = "날짜별 프로그램 활동 기록";
        historyList.BackColor = Color.FromArgb(27, 38, 57);
        historyList.BorderStyle = BorderStyle.None;
        historyList.Columns.AddRange(new[] { programColumn, startedColumn, endedColumn, elapsedColumn });
        historyList.Dock = DockStyle.Fill;
        historyList.ForeColor = Color.FromArgb(239, 244, 255);
        historyList.FullRowSelect = true;
        historyList.HeaderStyle = ColumnHeaderStyle.Nonclickable;
        historyList.MultiSelect = false;
        historyList.Name = "historyList";
        historyList.TabIndex = 0;
        historyList.View = View.Details;
        historyList.Resize += HistoryList_Resize;

        programColumn.Text = "프로그램";
        startedColumn.Text = "시작";
        endedColumn.Text = "종료";
        elapsedColumn.Text = "사용 시간";

        chartHost.AutoScroll = true;
        chartHost.BackColor = Color.FromArgb(27, 38, 57);
        chartHost.Dock = DockStyle.Fill;
        chartHost.Name = "chartHost";
        chartHost.TabIndex = 0;
        chartHost.Visible = false;
        chartHost.Controls.Add(chart);

        chart.AccessibleName = "프로그램별 사용 시간 그래프";
        chart.Dock = DockStyle.Top;
        chart.ForeColor = Color.FromArgb(239, 244, 255);
        chart.Height = 76;
        chart.Name = "chart";
        chart.TabStop = false;

        feedbackLabel.Dock = DockStyle.Fill;
        feedbackLabel.ForeColor = Color.FromArgb(255, 174, 180);
        feedbackLabel.Margin = Padding.Empty;
        feedbackLabel.Name = "feedbackLabel";
        feedbackLabel.TextAlign = ContentAlignment.MiddleLeft;

        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        BackColor = Color.FromArgb(16, 22, 34);
        Font = new Font("Segoe UI", 10F);
        Name = "ActivityReportView";
        Size = new Size(786, 500);
        TabStop = false;
        Controls.Add(reportLayout);

        chartHost.ResumeLayout(false);
        reportHost.ResumeLayout(false);
        toolbarLayout.ResumeLayout(false);
        reportLayout.ResumeLayout(false);
        ResumeLayout(false);
    }
}
