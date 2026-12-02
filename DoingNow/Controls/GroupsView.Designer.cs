namespace DoingNow.Controls;

partial class GroupsView
{
    private TableLayoutPanel viewLayout = null!;
    private TableLayoutPanel groupToolbar = null!;
    private TableLayoutPanel memberToolbar = null!;
    private ComboBox groupPicker = null!;
    private Label groupInfoLabel = null!;
    private ListView membersList = null!;
    private ColumnHeader nameColumn = null!;
    private ColumnHeader kindColumn = null!;
    private ColumnHeader activityColumn = null!;
    private ColumnHeader messageColumn = null!;
    private Button groupAddButton = null!;
    private Button groupRenameButton = null!;
    private Button groupRemoveButton = null!;
    private Button memberAddButton = null!;
    private Button memberEditButton = null!;
    private Button memberRemoveButton = null!;

    private void InitializeComponent()
    {
        viewLayout = new TableLayoutPanel();
        groupToolbar = new TableLayoutPanel();
        memberToolbar = new TableLayoutPanel();
        groupPicker = new ComboBox();
        groupInfoLabel = new Label();
        membersList = new ListView();
        nameColumn = new ColumnHeader();
        kindColumn = new ColumnHeader();
        activityColumn = new ColumnHeader();
        messageColumn = new ColumnHeader();
        groupAddButton = new Button();
        groupRenameButton = new Button();
        groupRemoveButton = new Button();
        memberAddButton = new Button();
        memberEditButton = new Button();
        memberRemoveButton = new Button();

        viewLayout.SuspendLayout();
        groupToolbar.SuspendLayout();
        memberToolbar.SuspendLayout();
        SuspendLayout();

        viewLayout.ColumnCount = 1;
        viewLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        viewLayout.RowCount = 4;
        viewLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 38F));
        viewLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 48F));
        viewLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        viewLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 48F));
        viewLayout.Dock = DockStyle.Fill;
        viewLayout.Name = "viewLayout";
        viewLayout.Controls.Add(groupToolbar, 0, 0);
        viewLayout.Controls.Add(groupInfoLabel, 0, 1);
        viewLayout.Controls.Add(membersList, 0, 2);
        viewLayout.Controls.Add(memberToolbar, 0, 3);

        groupToolbar.ColumnCount = 4;
        groupToolbar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        groupToolbar.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 92F));
        groupToolbar.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 92F));
        groupToolbar.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 92F));
        groupToolbar.RowCount = 1;
        groupToolbar.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        groupToolbar.Dock = DockStyle.Fill;
        groupToolbar.Margin = Padding.Empty;
        groupToolbar.Name = "groupToolbar";
        groupToolbar.TabIndex = 0;
        groupToolbar.Controls.Add(groupPicker, 0, 0);
        groupToolbar.Controls.Add(groupAddButton, 1, 0);
        groupToolbar.Controls.Add(groupRenameButton, 2, 0);
        groupToolbar.Controls.Add(groupRemoveButton, 3, 0);

        groupPicker.AccessibleName = "선택한 로컬 그룹";
        groupPicker.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        groupPicker.BackColor = Color.FromArgb(27, 38, 57);
        groupPicker.DisplayMember = "Name";
        groupPicker.DropDownStyle = ComboBoxStyle.DropDownList;
        groupPicker.FlatStyle = FlatStyle.Flat;
        groupPicker.ForeColor = Color.FromArgb(239, 244, 255);
        groupPicker.Margin = Padding.Empty;
        groupPicker.Name = "groupPicker";
        groupPicker.TabIndex = 0;
        groupPicker.SelectedIndexChanged += GroupPicker_SelectedIndexChanged;

        groupInfoLabel.Dock = DockStyle.Fill;
        groupInfoLabel.ForeColor = Color.FromArgb(173, 187, 210);
        groupInfoLabel.Margin = Padding.Empty;
        groupInfoLabel.Name = "groupInfoLabel";
        groupInfoLabel.TextAlign = ContentAlignment.MiddleLeft;

        membersList.AccessibleName = "선택한 그룹의 본인 및 테스트 구성원";
        membersList.BackColor = Color.FromArgb(27, 38, 57);
        membersList.BorderStyle = BorderStyle.None;
        membersList.Columns.AddRange(new[] { nameColumn, kindColumn, activityColumn, messageColumn });
        membersList.Dock = DockStyle.Fill;
        membersList.ForeColor = Color.FromArgb(239, 244, 255);
        membersList.FullRowSelect = true;
        membersList.HeaderStyle = ColumnHeaderStyle.Nonclickable;
        membersList.HideSelection = false;
        membersList.Margin = Padding.Empty;
        membersList.MultiSelect = false;
        membersList.Name = "membersList";
        membersList.TabIndex = 1;
        membersList.View = View.Details;
        membersList.SelectedIndexChanged += MembersList_SelectedIndexChanged;
        membersList.Resize += MembersList_Resize;

        nameColumn.Text = "이름";
        nameColumn.Width = 120;
        kindColumn.Text = "구분";
        kindColumn.Width = 90;
        activityColumn.Text = "활동";
        activityColumn.Width = 150;
        messageColumn.Text = "한마디";
        messageColumn.Width = 220;

        memberToolbar.ColumnCount = 4;
        memberToolbar.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 148F));
        memberToolbar.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 112F));
        memberToolbar.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 112F));
        memberToolbar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        memberToolbar.RowCount = 1;
        memberToolbar.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        memberToolbar.Dock = DockStyle.Fill;
        memberToolbar.Margin = new Padding(0, 8, 0, 0);
        memberToolbar.Name = "memberToolbar";
        memberToolbar.TabIndex = 2;
        memberToolbar.Controls.Add(memberAddButton, 0, 0);
        memberToolbar.Controls.Add(memberEditButton, 1, 0);
        memberToolbar.Controls.Add(memberRemoveButton, 2, 0);

        groupAddButton.BackColor = Color.FromArgb(43, 60, 100);
        groupAddButton.Dock = DockStyle.Fill;
        groupAddButton.FlatAppearance.BorderSize = 0;
        groupAddButton.FlatStyle = FlatStyle.Flat;
        groupAddButton.ForeColor = Color.FromArgb(239, 244, 255);
        groupAddButton.Margin = new Padding(8, 2, 0, 2);
        groupAddButton.Name = "groupAddButton";
        groupAddButton.TabIndex = 1;
        groupAddButton.Text = "새 그룹";
        groupAddButton.UseVisualStyleBackColor = false;
        groupAddButton.Click += GroupAddButton_Click;

        groupRenameButton.BackColor = Color.FromArgb(37, 52, 82);
        groupRenameButton.Dock = DockStyle.Fill;
        groupRenameButton.FlatAppearance.BorderSize = 0;
        groupRenameButton.FlatStyle = FlatStyle.Flat;
        groupRenameButton.ForeColor = Color.FromArgb(239, 244, 255);
        groupRenameButton.Margin = new Padding(8, 2, 0, 2);
        groupRenameButton.Name = "groupRenameButton";
        groupRenameButton.TabIndex = 2;
        groupRenameButton.Text = "이름 변경";
        groupRenameButton.UseVisualStyleBackColor = false;
        groupRenameButton.Click += GroupRenameButton_Click;

        groupRemoveButton.BackColor = Color.FromArgb(51, 45, 64);
        groupRemoveButton.Dock = DockStyle.Fill;
        groupRemoveButton.FlatAppearance.BorderSize = 0;
        groupRemoveButton.FlatStyle = FlatStyle.Flat;
        groupRemoveButton.ForeColor = Color.FromArgb(239, 244, 255);
        groupRemoveButton.Margin = new Padding(8, 2, 0, 2);
        groupRemoveButton.Name = "groupRemoveButton";
        groupRemoveButton.TabIndex = 3;
        groupRemoveButton.Text = "그룹 삭제";
        groupRemoveButton.UseVisualStyleBackColor = false;
        groupRemoveButton.Click += GroupRemoveButton_Click;

        memberAddButton.BackColor = Color.FromArgb(43, 60, 100);
        memberAddButton.Dock = DockStyle.Fill;
        memberAddButton.FlatAppearance.BorderSize = 0;
        memberAddButton.FlatStyle = FlatStyle.Flat;
        memberAddButton.ForeColor = Color.FromArgb(239, 244, 255);
        memberAddButton.Margin = new Padding(0, 2, 8, 2);
        memberAddButton.Name = "memberAddButton";
        memberAddButton.TabIndex = 0;
        memberAddButton.Text = "테스트 구성원 추가";
        memberAddButton.UseVisualStyleBackColor = false;
        memberAddButton.Click += MemberAddButton_Click;

        memberEditButton.BackColor = Color.FromArgb(37, 52, 82);
        memberEditButton.Dock = DockStyle.Fill;
        memberEditButton.FlatAppearance.BorderSize = 0;
        memberEditButton.FlatStyle = FlatStyle.Flat;
        memberEditButton.ForeColor = Color.FromArgb(239, 244, 255);
        memberEditButton.Margin = new Padding(0, 2, 8, 2);
        memberEditButton.Name = "memberEditButton";
        memberEditButton.TabIndex = 1;
        memberEditButton.Text = "구성원 수정";
        memberEditButton.UseVisualStyleBackColor = false;
        memberEditButton.Click += MemberEditButton_Click;

        memberRemoveButton.BackColor = Color.FromArgb(51, 45, 64);
        memberRemoveButton.Dock = DockStyle.Fill;
        memberRemoveButton.FlatAppearance.BorderSize = 0;
        memberRemoveButton.FlatStyle = FlatStyle.Flat;
        memberRemoveButton.ForeColor = Color.FromArgb(239, 244, 255);
        memberRemoveButton.Margin = new Padding(0, 2, 8, 2);
        memberRemoveButton.Name = "memberRemoveButton";
        memberRemoveButton.TabIndex = 2;
        memberRemoveButton.Text = "구성원 삭제";
        memberRemoveButton.UseVisualStyleBackColor = false;
        memberRemoveButton.Click += MemberRemoveButton_Click;

        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        BackColor = Color.FromArgb(16, 22, 34);
        Font = new Font("Segoe UI", 10F);
        Name = "GroupsView";
        Size = new Size(786, 500);
        TabStop = false;
        Controls.Add(viewLayout);

        memberToolbar.ResumeLayout(false);
        groupToolbar.ResumeLayout(false);
        viewLayout.ResumeLayout(false);
        ResumeLayout(false);
    }
}
