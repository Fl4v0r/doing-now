namespace DoingNow.Forms;

partial class GroupEditDialog
{
    private TableLayoutPanel editorLayout = null!;
    private FlowLayoutPanel buttonLayout = null!;
    private Label nameLabel = null!;
    private TextBox nameTextBox = null!;
    private Label activityLabel = null!;
    private TextBox activityTextBox = null!;
    private Label messageLabel = null!;
    private TextBox messageTextBox = null!;
    private Label errorLabel = null!;
    private Button saveButton = null!;
    private Button cancelButton = null!;

    private void InitializeComponent()
    {
        editorLayout = new TableLayoutPanel();
        buttonLayout = new FlowLayoutPanel();
        nameLabel = new Label();
        nameTextBox = new TextBox();
        activityLabel = new Label();
        activityTextBox = new TextBox();
        messageLabel = new Label();
        messageTextBox = new TextBox();
        errorLabel = new Label();
        saveButton = new Button();
        cancelButton = new Button();

        editorLayout.SuspendLayout();
        buttonLayout.SuspendLayout();
        SuspendLayout();

        editorLayout.ColumnCount = 2;
        editorLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 132F));
        editorLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        editorLayout.RowCount = 5;
        editorLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 42F));
        editorLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 42F));
        editorLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 42F));
        editorLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        editorLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 36F));
        editorLayout.Dock = DockStyle.Fill;
        editorLayout.Padding = new Padding(18, 16, 18, 16);
        editorLayout.Name = "editorLayout";
        editorLayout.Controls.Add(nameLabel, 0, 0);
        editorLayout.Controls.Add(nameTextBox, 1, 0);
        editorLayout.Controls.Add(activityLabel, 0, 1);
        editorLayout.Controls.Add(activityTextBox, 1, 1);
        editorLayout.Controls.Add(messageLabel, 0, 2);
        editorLayout.Controls.Add(messageTextBox, 1, 2);
        editorLayout.Controls.Add(errorLabel, 0, 3);
        editorLayout.SetColumnSpan(errorLabel, 2);
        editorLayout.Controls.Add(buttonLayout, 0, 4);
        editorLayout.SetColumnSpan(buttonLayout, 2);

        nameLabel.Dock = DockStyle.Fill;
        nameLabel.ForeColor = Color.FromArgb(173, 187, 210);
        nameLabel.Margin = Padding.Empty;
        nameLabel.Name = "nameLabel";
        nameLabel.Text = "이름";
        nameLabel.TextAlign = ContentAlignment.MiddleLeft;

        nameTextBox.AccessibleName = "이름";
        nameTextBox.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        nameTextBox.BackColor = Color.FromArgb(16, 22, 34);
        nameTextBox.BorderStyle = BorderStyle.FixedSingle;
        nameTextBox.ForeColor = Color.FromArgb(239, 244, 255);
        nameTextBox.Margin = Padding.Empty;
        nameTextBox.Name = "nameTextBox";
        nameTextBox.TabIndex = 0;

        activityLabel.Dock = DockStyle.Fill;
        activityLabel.ForeColor = Color.FromArgb(173, 187, 210);
        activityLabel.Margin = Padding.Empty;
        activityLabel.Name = "activityLabel";
        activityLabel.Text = "활동";
        activityLabel.TextAlign = ContentAlignment.MiddleLeft;

        activityTextBox.AccessibleName = "활동";
        activityTextBox.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        activityTextBox.BackColor = Color.FromArgb(16, 22, 34);
        activityTextBox.BorderStyle = BorderStyle.FixedSingle;
        activityTextBox.ForeColor = Color.FromArgb(239, 244, 255);
        activityTextBox.Margin = Padding.Empty;
        activityTextBox.Name = "activityTextBox";
        activityTextBox.TabIndex = 1;

        messageLabel.Dock = DockStyle.Fill;
        messageLabel.ForeColor = Color.FromArgb(173, 187, 210);
        messageLabel.Margin = Padding.Empty;
        messageLabel.Name = "messageLabel";
        messageLabel.Text = "한마디 · 최대 60자";
        messageLabel.TextAlign = ContentAlignment.MiddleLeft;

        messageTextBox.AccessibleName = "한마디 · 최대 60자";
        messageTextBox.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        messageTextBox.BackColor = Color.FromArgb(16, 22, 34);
        messageTextBox.BorderStyle = BorderStyle.FixedSingle;
        messageTextBox.ForeColor = Color.FromArgb(239, 244, 255);
        messageTextBox.Margin = Padding.Empty;
        messageTextBox.Name = "messageTextBox";
        messageTextBox.TabIndex = 2;

        errorLabel.Dock = DockStyle.Fill;
        errorLabel.ForeColor = Color.FromArgb(255, 174, 180);
        errorLabel.Margin = Padding.Empty;
        errorLabel.Name = "errorLabel";
        errorLabel.TextAlign = ContentAlignment.MiddleLeft;

        buttonLayout.Dock = DockStyle.Fill;
        buttonLayout.FlowDirection = FlowDirection.RightToLeft;
        buttonLayout.Margin = Padding.Empty;
        buttonLayout.Name = "buttonLayout";
        buttonLayout.TabIndex = 3;
        buttonLayout.WrapContents = false;
        buttonLayout.Controls.Add(cancelButton);
        buttonLayout.Controls.Add(saveButton);

        saveButton.BackColor = Color.FromArgb(43, 60, 100);
        saveButton.FlatAppearance.BorderSize = 0;
        saveButton.FlatStyle = FlatStyle.Flat;
        saveButton.ForeColor = Color.FromArgb(239, 244, 255);
        saveButton.Margin = new Padding(0, 0, 8, 0);
        saveButton.Name = "saveButton";
        saveButton.Size = new Size(86, 34);
        saveButton.TabIndex = 0;
        saveButton.Text = "저장";
        saveButton.UseVisualStyleBackColor = false;
        saveButton.Click += SaveButton_Click;

        cancelButton.BackColor = Color.FromArgb(37, 52, 82);
        cancelButton.DialogResult = DialogResult.Cancel;
        cancelButton.FlatAppearance.BorderSize = 0;
        cancelButton.FlatStyle = FlatStyle.Flat;
        cancelButton.ForeColor = Color.FromArgb(239, 244, 255);
        cancelButton.Margin = Padding.Empty;
        cancelButton.Name = "cancelButton";
        cancelButton.Size = new Size(86, 34);
        cancelButton.TabIndex = 1;
        cancelButton.Text = "취소";
        cancelButton.UseVisualStyleBackColor = false;

        AcceptButton = saveButton;
        CancelButton = cancelButton;
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        BackColor = Color.FromArgb(27, 38, 57);
        ClientSize = new Size(470, 242);
        Font = new Font("Segoe UI", 10F);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        Name = "GroupEditDialog";
        ShowInTaskbar = false;
        StartPosition = FormStartPosition.CenterParent;
        Controls.Add(editorLayout);

        buttonLayout.ResumeLayout(false);
        editorLayout.ResumeLayout(false);
        ResumeLayout(false);
    }
}
