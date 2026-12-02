namespace DoingNow.Controls;

partial class SettingsView
{
    private TableLayoutPanel settingsLayout = null!;
    private TableLayoutPanel nicknameEditor = null!;
    private TableLayoutPanel positionEditor = null!;
    private FlowLayoutPanel overlayOptions = null!;
    private Label profileLabel = null!;
    private Label modeLabel = null!;
    private Label overlayLabel = null!;
    private Label positionLabel = null!;
    private Label resetLabel = null!;
    private TextBox nicknameBox = null!;
    private ComboBox modePicker = null!;
    private CheckBox overlayVisibleCheckBox = null!;
    private CheckBox overlayTopMostCheckBox = null!;
    private Label positionValueLabel = null!;
    private Label feedbackLabel = null!;
    private Button nicknameSaveButton = null!;
    private Button defaultPositionButton = null!;
    private Button resetButton = null!;

    private void InitializeComponent()
    {
        settingsLayout = new TableLayoutPanel();
        nicknameEditor = new TableLayoutPanel();
        positionEditor = new TableLayoutPanel();
        overlayOptions = new FlowLayoutPanel();
        profileLabel = new Label();
        modeLabel = new Label();
        overlayLabel = new Label();
        positionLabel = new Label();
        resetLabel = new Label();
        nicknameBox = new TextBox();
        modePicker = new ComboBox();
        overlayVisibleCheckBox = new CheckBox();
        overlayTopMostCheckBox = new CheckBox();
        positionValueLabel = new Label();
        feedbackLabel = new Label();
        nicknameSaveButton = new Button();
        defaultPositionButton = new Button();
        resetButton = new Button();

        settingsLayout.SuspendLayout();
        nicknameEditor.SuspendLayout();
        positionEditor.SuspendLayout();
        overlayOptions.SuspendLayout();
        SuspendLayout();

        settingsLayout.BackColor = Color.FromArgb(27, 38, 57);
        settingsLayout.ColumnCount = 2;
        settingsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 138F));
        settingsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        settingsLayout.RowCount = 6;
        settingsLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 48F));
        settingsLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 48F));
        settingsLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 48F));
        settingsLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 48F));
        settingsLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 54F));
        settingsLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        settingsLayout.Padding = new Padding(20, 10, 20, 12);
        settingsLayout.Dock = DockStyle.Top;
        settingsLayout.Height = 312;
        settingsLayout.Name = "settingsLayout";
        settingsLayout.Controls.Add(profileLabel, 0, 0);
        settingsLayout.Controls.Add(modeLabel, 0, 1);
        settingsLayout.Controls.Add(overlayLabel, 0, 2);
        settingsLayout.Controls.Add(positionLabel, 0, 3);
        settingsLayout.Controls.Add(resetLabel, 0, 4);
        settingsLayout.Controls.Add(nicknameEditor, 1, 0);
        settingsLayout.Controls.Add(modePicker, 1, 1);
        settingsLayout.Controls.Add(overlayOptions, 1, 2);
        settingsLayout.Controls.Add(positionEditor, 1, 3);
        settingsLayout.Controls.Add(resetButton, 1, 4);
        settingsLayout.Controls.Add(feedbackLabel, 0, 5);
        settingsLayout.SetColumnSpan(feedbackLabel, 2);

        profileLabel.Dock = DockStyle.Fill;
        profileLabel.ForeColor = Color.FromArgb(173, 187, 210);
        profileLabel.Margin = Padding.Empty;
        profileLabel.Name = "profileLabel";
        profileLabel.Text = "닉네임";
        profileLabel.TextAlign = ContentAlignment.MiddleLeft;

        modeLabel.Dock = DockStyle.Fill;
        modeLabel.ForeColor = Color.FromArgb(173, 187, 210);
        modeLabel.Margin = Padding.Empty;
        modeLabel.Name = "modeLabel";
        modeLabel.Text = "활동 표시 방식";
        modeLabel.TextAlign = ContentAlignment.MiddleLeft;

        overlayLabel.Dock = DockStyle.Fill;
        overlayLabel.ForeColor = Color.FromArgb(173, 187, 210);
        overlayLabel.Margin = Padding.Empty;
        overlayLabel.Name = "overlayLabel";
        overlayLabel.Text = "오버레이";
        overlayLabel.TextAlign = ContentAlignment.MiddleLeft;

        positionLabel.Dock = DockStyle.Fill;
        positionLabel.ForeColor = Color.FromArgb(173, 187, 210);
        positionLabel.Margin = Padding.Empty;
        positionLabel.Name = "positionLabel";
        positionLabel.Text = "오버레이 위치";
        positionLabel.TextAlign = ContentAlignment.MiddleLeft;

        resetLabel.Dock = DockStyle.Fill;
        resetLabel.ForeColor = Color.FromArgb(173, 187, 210);
        resetLabel.Margin = Padding.Empty;
        resetLabel.Name = "resetLabel";
        resetLabel.Text = "로컬 데이터";
        resetLabel.TextAlign = ContentAlignment.MiddleLeft;

        nicknameEditor.ColumnCount = 2;
        nicknameEditor.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        nicknameEditor.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 76F));
        nicknameEditor.RowCount = 1;
        nicknameEditor.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        nicknameEditor.Dock = DockStyle.Fill;
        nicknameEditor.Margin = Padding.Empty;
        nicknameEditor.Name = "nicknameEditor";
        nicknameEditor.TabIndex = 0;
        nicknameEditor.Controls.Add(nicknameBox, 0, 0);
        nicknameEditor.Controls.Add(nicknameSaveButton, 1, 0);

        nicknameBox.AccessibleName = "닉네임";
        nicknameBox.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        nicknameBox.BackColor = Color.FromArgb(16, 22, 34);
        nicknameBox.BorderStyle = BorderStyle.FixedSingle;
        nicknameBox.ForeColor = Color.FromArgb(239, 244, 255);
        nicknameBox.Margin = new Padding(0, 0, 8, 0);
        nicknameBox.Name = "nicknameBox";
        nicknameBox.TabIndex = 0;

        modePicker.AccessibleName = "활동 표시 방식";
        modePicker.Anchor = AnchorStyles.Left;
        modePicker.BackColor = Color.FromArgb(16, 22, 34);
        modePicker.DropDownStyle = ComboBoxStyle.DropDownList;
        modePicker.FlatStyle = FlatStyle.Flat;
        modePicker.ForeColor = Color.FromArgb(239, 244, 255);
        modePicker.Items.AddRange(new object[] { "자동 감지", "수동 입력", "활동 표시 끄기" });
        modePicker.Margin = Padding.Empty;
        modePicker.Name = "modePicker";
        modePicker.TabIndex = 1;
        modePicker.Width = 186;
        modePicker.SelectedIndexChanged += ModePicker_SelectedIndexChanged;

        overlayOptions.Dock = DockStyle.Fill;
        overlayOptions.FlowDirection = FlowDirection.LeftToRight;
        overlayOptions.Margin = Padding.Empty;
        overlayOptions.Name = "overlayOptions";
        overlayOptions.Padding = new Padding(0, 12, 0, 0);
        overlayOptions.TabIndex = 2;
        overlayOptions.WrapContents = false;
        overlayOptions.Controls.Add(overlayVisibleCheckBox);
        overlayOptions.Controls.Add(overlayTopMostCheckBox);

        overlayVisibleCheckBox.AutoSize = true;
        overlayVisibleCheckBox.ForeColor = Color.FromArgb(239, 244, 255);
        overlayVisibleCheckBox.Margin = new Padding(0, 0, 18, 0);
        overlayVisibleCheckBox.Name = "overlayVisibleCheckBox";
        overlayVisibleCheckBox.TabIndex = 0;
        overlayVisibleCheckBox.Text = "표시";
        overlayVisibleCheckBox.CheckedChanged += OverlayCheckBox_CheckedChanged;

        overlayTopMostCheckBox.AutoSize = true;
        overlayTopMostCheckBox.ForeColor = Color.FromArgb(239, 244, 255);
        overlayTopMostCheckBox.Margin = new Padding(0, 0, 18, 0);
        overlayTopMostCheckBox.Name = "overlayTopMostCheckBox";
        overlayTopMostCheckBox.TabIndex = 1;
        overlayTopMostCheckBox.Text = "항상 위에";
        overlayTopMostCheckBox.CheckedChanged += OverlayCheckBox_CheckedChanged;

        positionEditor.ColumnCount = 2;
        positionEditor.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        positionEditor.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 106F));
        positionEditor.RowCount = 1;
        positionEditor.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        positionEditor.Dock = DockStyle.Fill;
        positionEditor.Margin = Padding.Empty;
        positionEditor.Name = "positionEditor";
        positionEditor.TabIndex = 3;
        positionEditor.Controls.Add(positionValueLabel, 0, 0);
        positionEditor.Controls.Add(defaultPositionButton, 1, 0);

        positionValueLabel.AutoEllipsis = true;
        positionValueLabel.Dock = DockStyle.Fill;
        positionValueLabel.ForeColor = Color.FromArgb(239, 244, 255);
        positionValueLabel.Margin = new Padding(0, 0, 8, 0);
        positionValueLabel.Name = "positionValueLabel";
        positionValueLabel.TextAlign = ContentAlignment.MiddleLeft;

        nicknameSaveButton.BackColor = Color.FromArgb(43, 60, 100);
        nicknameSaveButton.Dock = DockStyle.Fill;
        nicknameSaveButton.FlatAppearance.BorderSize = 0;
        nicknameSaveButton.FlatStyle = FlatStyle.Flat;
        nicknameSaveButton.ForeColor = Color.FromArgb(239, 244, 255);
        nicknameSaveButton.Margin = new Padding(0, 6, 0, 6);
        nicknameSaveButton.Name = "nicknameSaveButton";
        nicknameSaveButton.TabIndex = 1;
        nicknameSaveButton.Text = "저장";
        nicknameSaveButton.UseVisualStyleBackColor = false;
        nicknameSaveButton.Click += NicknameSaveButton_Click;

        defaultPositionButton.BackColor = Color.FromArgb(37, 52, 82);
        defaultPositionButton.Dock = DockStyle.Fill;
        defaultPositionButton.FlatAppearance.BorderSize = 0;
        defaultPositionButton.FlatStyle = FlatStyle.Flat;
        defaultPositionButton.ForeColor = Color.FromArgb(239, 244, 255);
        defaultPositionButton.Margin = new Padding(0, 6, 0, 6);
        defaultPositionButton.Name = "defaultPositionButton";
        defaultPositionButton.TabIndex = 0;
        defaultPositionButton.Text = "기본 위치로";
        defaultPositionButton.UseVisualStyleBackColor = false;
        defaultPositionButton.Click += DefaultPositionButton_Click;

        resetButton.BackColor = Color.FromArgb(51, 45, 64);
        resetButton.Anchor = AnchorStyles.Left;
        resetButton.FlatAppearance.BorderSize = 0;
        resetButton.FlatStyle = FlatStyle.Flat;
        resetButton.ForeColor = Color.FromArgb(239, 244, 255);
        resetButton.Margin = new Padding(0, 6, 0, 6);
        resetButton.Name = "resetButton";
        resetButton.TabIndex = 4;
        resetButton.Text = "모든 데이터 초기화";
        resetButton.UseVisualStyleBackColor = false;
        resetButton.Click += ResetButton_Click;
        resetButton.Size = new Size(170, 36);

        feedbackLabel.Dock = DockStyle.Fill;
        feedbackLabel.ForeColor = Color.FromArgb(173, 187, 210);
        feedbackLabel.Margin = Padding.Empty;
        feedbackLabel.Name = "feedbackLabel";
        feedbackLabel.TextAlign = ContentAlignment.MiddleLeft;

        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        BackColor = Color.FromArgb(16, 22, 34);
        Font = new Font("Segoe UI", 10F);
        Name = "SettingsView";
        Size = new Size(786, 500);
        TabStop = false;
        Controls.Add(settingsLayout);

        overlayOptions.ResumeLayout(false);
        overlayOptions.PerformLayout();
        positionEditor.ResumeLayout(false);
        nicknameEditor.ResumeLayout(false);
        settingsLayout.ResumeLayout(false);
        ResumeLayout(false);
    }
}
