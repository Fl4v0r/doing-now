namespace DoingNow.Controls;

partial class DashboardView
{
    private TableLayoutPanel dashboardLayout = null!;
    private Label todayLabel = null!;
    private Panel activityCard = null!;
    private Label activityTitleLabel = null!;
    private Label activityValueLabel = null!;
    private Panel durationCard = null!;
    private Label durationTitleLabel = null!;
    private Label durationValueLabel = null!;
    private Panel messageCard = null!;
    private Label messageTitleLabel = null!;
    private Label messageValueLabel = null!;
    private Panel totalTimeCard = null!;
    private Label totalTimeTitleLabel = null!;
    private Label totalTimeValueLabel = null!;
    private Panel topProgramCard = null!;
    private Label topProgramTitleLabel = null!;
    private Label topProgramValueLabel = null!;
    private TableLayoutPanel modeLayout = null!;
    private ComboBox modeComboBox = null!;
    private TextBox manualActivityTextBox = null!;
    private Button manualApplyButton = null!;
    private TableLayoutPanel messageEditorLayout = null!;
    private TextBox messageTextBox = null!;
    private Button messageSaveButton = null!;
    private Button messageDeleteButton = null!;

    private void InitializeComponent()
    {
        dashboardLayout = new TableLayoutPanel();
        todayLabel = new Label();
        activityCard = new Panel();
        activityTitleLabel = new Label();
        activityValueLabel = new Label();
        durationCard = new Panel();
        durationTitleLabel = new Label();
        durationValueLabel = new Label();
        messageCard = new Panel();
        messageTitleLabel = new Label();
        messageValueLabel = new Label();
        totalTimeCard = new Panel();
        totalTimeTitleLabel = new Label();
        totalTimeValueLabel = new Label();
        topProgramCard = new Panel();
        topProgramTitleLabel = new Label();
        topProgramValueLabel = new Label();
        modeLayout = new TableLayoutPanel();
        modeComboBox = new ComboBox();
        manualActivityTextBox = new TextBox();
        manualApplyButton = new Button();
        messageEditorLayout = new TableLayoutPanel();
        messageTextBox = new TextBox();
        messageSaveButton = new Button();
        messageDeleteButton = new Button();

        dashboardLayout.SuspendLayout();
        activityCard.SuspendLayout();
        durationCard.SuspendLayout();
        messageCard.SuspendLayout();
        totalTimeCard.SuspendLayout();
        topProgramCard.SuspendLayout();
        modeLayout.SuspendLayout();
        messageEditorLayout.SuspendLayout();
        SuspendLayout();

        dashboardLayout.Dock = DockStyle.Fill;
        dashboardLayout.Margin = Padding.Empty;
        dashboardLayout.ColumnCount = 2;
        dashboardLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        dashboardLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        dashboardLayout.RowCount = 6;
        dashboardLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 112F));
        dashboardLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 46F));
        dashboardLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 136F));
        dashboardLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 32F));
        dashboardLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 86F));
        dashboardLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        dashboardLayout.Name = "dashboardLayout";
        dashboardLayout.Controls.Add(activityCard, 0, 0);
        dashboardLayout.Controls.Add(durationCard, 1, 0);
        dashboardLayout.Controls.Add(modeLayout, 0, 1);
        dashboardLayout.SetColumnSpan(modeLayout, 2);
        dashboardLayout.Controls.Add(messageCard, 0, 2);
        dashboardLayout.SetColumnSpan(messageCard, 2);
        dashboardLayout.Controls.Add(totalTimeCard, 0, 4);
        dashboardLayout.Controls.Add(topProgramCard, 1, 4);
        dashboardLayout.Controls.Add(todayLabel, 0, 3);
        dashboardLayout.SetColumnSpan(todayLabel, 2);

        todayLabel.Dock = DockStyle.Fill;
        todayLabel.Margin = Padding.Empty;
        todayLabel.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
        todayLabel.ForeColor = Color.FromArgb(239, 244, 255);
        todayLabel.Name = "todayLabel";
        todayLabel.Text = "오늘의 활동";
        todayLabel.TextAlign = ContentAlignment.MiddleLeft;

        activityCard.BackColor = Color.FromArgb(33, 48, 76);
        activityCard.Dock = DockStyle.Fill;
        activityCard.Margin = new Padding(0, 0, 8, 16);
        activityCard.Padding = new Padding(22, 12, 22, 12);
        activityCard.Name = "activityCard";
        activityCard.Controls.Add(activityValueLabel);
        activityCard.Controls.Add(activityTitleLabel);

        activityTitleLabel.Dock = DockStyle.Top;
        activityTitleLabel.Height = 27;
        activityTitleLabel.ForeColor = Color.FromArgb(173, 187, 210);
        activityTitleLabel.Name = "activityTitleLabel";
        activityTitleLabel.Text = "현재 활동";
        activityTitleLabel.TextAlign = ContentAlignment.MiddleLeft;

        activityValueLabel.AutoEllipsis = true;
        activityValueLabel.Dock = DockStyle.Fill;
        activityValueLabel.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
        activityValueLabel.ForeColor = Color.FromArgb(239, 244, 255);
        activityValueLabel.Name = "activityValueLabel";
        activityValueLabel.Text = "감지 대기 중";
        activityValueLabel.TextAlign = ContentAlignment.MiddleLeft;
        activityValueLabel.UseMnemonic = false;

        durationCard.BackColor = Color.FromArgb(27, 38, 57);
        durationCard.Dock = DockStyle.Fill;
        durationCard.Margin = new Padding(8, 0, 0, 16);
        durationCard.Padding = new Padding(22, 12, 22, 12);
        durationCard.Name = "durationCard";
        durationCard.Controls.Add(durationValueLabel);
        durationCard.Controls.Add(durationTitleLabel);

        durationTitleLabel.Dock = DockStyle.Top;
        durationTitleLabel.Height = 27;
        durationTitleLabel.ForeColor = Color.FromArgb(173, 187, 210);
        durationTitleLabel.Name = "durationTitleLabel";
        durationTitleLabel.Text = "활동 지속 시간";
        durationTitleLabel.TextAlign = ContentAlignment.MiddleLeft;

        durationValueLabel.AutoEllipsis = true;
        durationValueLabel.Dock = DockStyle.Fill;
        durationValueLabel.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
        durationValueLabel.ForeColor = Color.FromArgb(239, 244, 255);
        durationValueLabel.Name = "durationValueLabel";
        durationValueLabel.Text = "—";
        durationValueLabel.TextAlign = ContentAlignment.MiddleLeft;
        durationValueLabel.UseMnemonic = false;

        messageCard.BackColor = Color.FromArgb(27, 38, 57);
        messageCard.Dock = DockStyle.Fill;
        messageCard.Margin = new Padding(0, 0, 0, 16);
        messageCard.Padding = new Padding(22, 12, 22, 12);
        messageCard.Name = "messageCard";
        messageCard.TabIndex = 1;
        messageCard.Controls.Add(messageValueLabel);
        messageCard.Controls.Add(messageEditorLayout);
        messageCard.Controls.Add(messageTitleLabel);

        messageTitleLabel.Dock = DockStyle.Top;
        messageTitleLabel.Height = 27;
        messageTitleLabel.ForeColor = Color.FromArgb(173, 187, 210);
        messageTitleLabel.Name = "messageTitleLabel";
        messageTitleLabel.Text = "한마디 · 최대 60자";
        messageTitleLabel.TextAlign = ContentAlignment.MiddleLeft;

        messageValueLabel.AutoEllipsis = true;
        messageValueLabel.Dock = DockStyle.Fill;
        messageValueLabel.Font = new Font("Segoe UI", 11F);
        messageValueLabel.ForeColor = Color.FromArgb(239, 244, 255);
        messageValueLabel.Name = "messageValueLabel";
        messageValueLabel.Text = "등록된 한마디 없음";
        messageValueLabel.TextAlign = ContentAlignment.MiddleLeft;
        messageValueLabel.UseMnemonic = false;

        totalTimeCard.BackColor = Color.FromArgb(27, 38, 57);
        totalTimeCard.Dock = DockStyle.Fill;
        totalTimeCard.Margin = new Padding(0, 0, 8, 0);
        totalTimeCard.Padding = new Padding(22, 12, 22, 12);
        totalTimeCard.Name = "totalTimeCard";
        totalTimeCard.Controls.Add(totalTimeValueLabel);
        totalTimeCard.Controls.Add(totalTimeTitleLabel);

        totalTimeTitleLabel.Dock = DockStyle.Top;
        totalTimeTitleLabel.Height = 27;
        totalTimeTitleLabel.ForeColor = Color.FromArgb(173, 187, 210);
        totalTimeTitleLabel.Name = "totalTimeTitleLabel";
        totalTimeTitleLabel.Text = "총 활동 시간";
        totalTimeTitleLabel.TextAlign = ContentAlignment.MiddleLeft;

        totalTimeValueLabel.AutoEllipsis = true;
        totalTimeValueLabel.Dock = DockStyle.Fill;
        totalTimeValueLabel.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
        totalTimeValueLabel.ForeColor = Color.FromArgb(239, 244, 255);
        totalTimeValueLabel.Name = "totalTimeValueLabel";
        totalTimeValueLabel.Text = "—";
        totalTimeValueLabel.TextAlign = ContentAlignment.MiddleLeft;
        totalTimeValueLabel.UseMnemonic = false;

        topProgramCard.BackColor = Color.FromArgb(27, 38, 57);
        topProgramCard.Dock = DockStyle.Fill;
        topProgramCard.Margin = new Padding(8, 0, 0, 0);
        topProgramCard.Padding = new Padding(22, 12, 22, 12);
        topProgramCard.Name = "topProgramCard";
        topProgramCard.Controls.Add(topProgramValueLabel);
        topProgramCard.Controls.Add(topProgramTitleLabel);

        topProgramTitleLabel.Dock = DockStyle.Top;
        topProgramTitleLabel.Height = 27;
        topProgramTitleLabel.ForeColor = Color.FromArgb(173, 187, 210);
        topProgramTitleLabel.Name = "topProgramTitleLabel";
        topProgramTitleLabel.Text = "가장 많이 사용한 프로그램";
        topProgramTitleLabel.TextAlign = ContentAlignment.MiddleLeft;

        topProgramValueLabel.AutoEllipsis = true;
        topProgramValueLabel.Dock = DockStyle.Fill;
        topProgramValueLabel.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
        topProgramValueLabel.ForeColor = Color.FromArgb(239, 244, 255);
        topProgramValueLabel.Name = "topProgramValueLabel";
        topProgramValueLabel.Text = "—";
        topProgramValueLabel.TextAlign = ContentAlignment.MiddleLeft;
        topProgramValueLabel.UseMnemonic = false;

        modeLayout.ColumnCount = 3;
        modeLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 154F));
        modeLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        modeLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 76F));
        modeLayout.RowCount = 1;
        modeLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        modeLayout.Dock = DockStyle.Fill;
        modeLayout.Margin = new Padding(0, 0, 0, 12);
        modeLayout.Name = "modeLayout";
        modeLayout.TabIndex = 0;
        modeLayout.Controls.Add(modeComboBox, 0, 0);
        modeLayout.Controls.Add(manualActivityTextBox, 1, 0);
        modeLayout.Controls.Add(manualApplyButton, 2, 0);

        modeComboBox.AccessibleName = "활동 표시 방식";
        modeComboBox.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        modeComboBox.BackColor = Color.FromArgb(27, 38, 57);
        modeComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
        modeComboBox.FlatStyle = FlatStyle.Flat;
        modeComboBox.ForeColor = Color.FromArgb(239, 244, 255);
        modeComboBox.Items.AddRange(new object[] { "자동 감지", "수동 입력", "활동 표시 끄기" });
        modeComboBox.Margin = new Padding(0, 0, 8, 0);
        modeComboBox.Name = "modeComboBox";
        modeComboBox.TabIndex = 0;
        modeComboBox.SelectedIndexChanged += ModeComboBox_SelectedIndexChanged;

        manualActivityTextBox.AccessibleName = "수동 활동";
        manualActivityTextBox.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        manualActivityTextBox.BackColor = Color.FromArgb(16, 22, 34);
        manualActivityTextBox.BorderStyle = BorderStyle.FixedSingle;
        manualActivityTextBox.ForeColor = Color.FromArgb(239, 244, 255);
        manualActivityTextBox.Margin = new Padding(0, 0, 8, 0);
        manualActivityTextBox.Name = "manualActivityTextBox";
        manualActivityTextBox.TabIndex = 1;
        manualActivityTextBox.Enabled = false;
        manualActivityTextBox.PlaceholderText = "수동으로 표시할 활동";

        manualApplyButton.BackColor = Color.FromArgb(43, 60, 100);
        manualApplyButton.Dock = DockStyle.Fill;
        manualApplyButton.FlatAppearance.BorderSize = 0;
        manualApplyButton.FlatStyle = FlatStyle.Flat;
        manualApplyButton.ForeColor = Color.FromArgb(239, 244, 255);
        manualApplyButton.Margin = Padding.Empty;
        manualApplyButton.Name = "manualApplyButton";
        manualApplyButton.TabIndex = 2;
        manualApplyButton.Text = "적용";
        manualApplyButton.UseVisualStyleBackColor = false;
        manualApplyButton.Click += ManualApplyButton_Click;
        manualApplyButton.Enabled = false;

        messageEditorLayout.ColumnCount = 3;
        messageEditorLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        messageEditorLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 68F));
        messageEditorLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 68F));
        messageEditorLayout.RowCount = 1;
        messageEditorLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        messageEditorLayout.Dock = DockStyle.Bottom;
        messageEditorLayout.Height = 32;
        messageEditorLayout.Name = "messageEditorLayout";
        messageEditorLayout.Controls.Add(messageTextBox, 0, 0);
        messageEditorLayout.Controls.Add(messageSaveButton, 1, 0);
        messageEditorLayout.Controls.Add(messageDeleteButton, 2, 0);

        messageTextBox.AccessibleName = "한마디 입력";
        messageTextBox.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        messageTextBox.BackColor = Color.FromArgb(16, 22, 34);
        messageTextBox.BorderStyle = BorderStyle.FixedSingle;
        messageTextBox.ForeColor = Color.FromArgb(239, 244, 255);
        messageTextBox.Margin = new Padding(0, 0, 8, 0);
        messageTextBox.Name = "messageTextBox";
        messageTextBox.TabIndex = 0;
        messageTextBox.PlaceholderText = "한마디를 입력하세요";

        messageSaveButton.BackColor = Color.FromArgb(43, 60, 100);
        messageSaveButton.Dock = DockStyle.Fill;
        messageSaveButton.FlatAppearance.BorderSize = 0;
        messageSaveButton.FlatStyle = FlatStyle.Flat;
        messageSaveButton.ForeColor = Color.FromArgb(239, 244, 255);
        messageSaveButton.Margin = new Padding(0, 0, 6, 0);
        messageSaveButton.Name = "messageSaveButton";
        messageSaveButton.TabIndex = 1;
        messageSaveButton.Text = "저장";
        messageSaveButton.UseVisualStyleBackColor = false;
        messageSaveButton.Click += MessageSaveButton_Click;

        messageDeleteButton.BackColor = Color.FromArgb(51, 45, 64);
        messageDeleteButton.Dock = DockStyle.Fill;
        messageDeleteButton.FlatAppearance.BorderSize = 0;
        messageDeleteButton.FlatStyle = FlatStyle.Flat;
        messageDeleteButton.ForeColor = Color.FromArgb(239, 244, 255);
        messageDeleteButton.Margin = Padding.Empty;
        messageDeleteButton.Name = "messageDeleteButton";
        messageDeleteButton.TabIndex = 2;
        messageDeleteButton.Text = "삭제";
        messageDeleteButton.UseVisualStyleBackColor = false;
        messageDeleteButton.Click += MessageDeleteButton_Click;

        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        BackColor = Color.FromArgb(16, 22, 34);
        Font = new Font("Segoe UI", 10F);
        Name = "DashboardView";
        Size = new Size(786, 500);
        TabStop = false;
        Controls.Add(dashboardLayout);

        activityCard.ResumeLayout(false);
        durationCard.ResumeLayout(false);
        messageCard.ResumeLayout(false);
        totalTimeCard.ResumeLayout(false);
        topProgramCard.ResumeLayout(false);
        modeLayout.ResumeLayout(false);
        messageEditorLayout.ResumeLayout(false);
        dashboardLayout.ResumeLayout(false);
        ResumeLayout(false);
    }
}
