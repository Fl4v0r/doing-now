using DoingNow.Controls;
using DoingNow.Utilities;
namespace DoingNow.Forms;

partial class GroupEditDialog
{
    private TableLayoutPanel editorLayout = null!;
    private FlowLayoutPanel buttonLayout = null!;
    private Label titleLabel = null!;
    private Label nameLabel = null!;
    private ThemeInput nameTextBox = null!;
    private Label activityLabel = null!;
    private ThemeInput activityTextBox = null!;
    private Label messageLabel = null!;
    private ThemeInput messageTextBox = null!;
    private Label errorLabel = null!;
    private ThemeButton saveButton = null!;
    private ThemeButton cancelButton = null!;

    private void InitializeComponent()
    {
        editorLayout = new TableLayoutPanel();
        buttonLayout = new FlowLayoutPanel();
        titleLabel = new Label();
        nameLabel = new Label();
        nameTextBox = new ThemeInput();
        activityLabel = new Label();
        activityTextBox = new ThemeInput();
        messageLabel = new Label();
        messageTextBox = new ThemeInput();
        errorLabel = new Label();
        saveButton = new ThemeButton();
        cancelButton = new ThemeButton();

        editorLayout.SuspendLayout();
        buttonLayout.SuspendLayout();
        SuspendLayout();

        editorLayout.ColumnCount = 2;
        editorLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 132F));
        editorLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        editorLayout.RowCount = 6;
        editorLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 36F));
        editorLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 42F));
        editorLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 42F));
        editorLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 42F));
        editorLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        editorLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 36F));
        editorLayout.Dock = DockStyle.Fill;
        editorLayout.Padding = new Padding(18, 16, 18, 16);
        editorLayout.Name = "editorLayout";
        editorLayout.Controls.Add(titleLabel, 0, 0);
        editorLayout.SetColumnSpan(titleLabel, 2);
        editorLayout.Controls.Add(nameLabel, 0, 1);
        editorLayout.Controls.Add(nameTextBox, 1, 1);
        editorLayout.Controls.Add(activityLabel, 0, 2);
        editorLayout.Controls.Add(activityTextBox, 1, 2);
        editorLayout.Controls.Add(messageLabel, 0, 3);
        editorLayout.Controls.Add(messageTextBox, 1, 3);
        editorLayout.Controls.Add(errorLabel, 0, 4);
        editorLayout.SetColumnSpan(errorLabel, 2);
        editorLayout.Controls.Add(buttonLayout, 0, 5);
        editorLayout.SetColumnSpan(buttonLayout, 2);

        titleLabel.Dock = DockStyle.Fill;
        titleLabel.ForeColor = Theme.Text;
        titleLabel.Font = new Font(Theme.FontFamily, 14F, FontStyle.Bold);
        titleLabel.Margin = Padding.Empty;
        titleLabel.Name = "titleLabel";
        titleLabel.TextAlign = ContentAlignment.MiddleLeft;
        titleLabel.UseMnemonic = false;

        nameLabel.Dock = DockStyle.Fill;
        nameLabel.ForeColor = Theme.Secondary;
        nameLabel.Margin = Padding.Empty;
        nameLabel.Name = "nameLabel";
        nameLabel.Text = "이름";
        nameLabel.TextAlign = ContentAlignment.MiddleLeft;

        nameTextBox.AccessibleName = "이름";
        nameTextBox.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        nameTextBox.Height = 36;
        nameTextBox.BackColor = Theme.Surface;
        nameTextBox.ForeColor = Theme.Text;
        nameTextBox.Margin = Padding.Empty;
        nameTextBox.Name = "nameTextBox";
        nameTextBox.TabIndex = 0;

        activityLabel.Dock = DockStyle.Fill;
        activityLabel.ForeColor = Theme.Secondary;
        activityLabel.Margin = Padding.Empty;
        activityLabel.Name = "activityLabel";
        activityLabel.Text = "활동";
        activityLabel.TextAlign = ContentAlignment.MiddleLeft;

        activityTextBox.AccessibleName = "활동";
        activityTextBox.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        activityTextBox.Height = 36;
        activityTextBox.BackColor = Theme.Surface;
        activityTextBox.ForeColor = Theme.Text;
        activityTextBox.Margin = Padding.Empty;
        activityTextBox.Name = "activityTextBox";
        activityTextBox.TabIndex = 1;

        messageLabel.Dock = DockStyle.Fill;
        messageLabel.ForeColor = Theme.Secondary;
        messageLabel.Margin = Padding.Empty;
        messageLabel.Name = "messageLabel";
        messageLabel.Text = "한마디 · 최대 60자";
        messageLabel.TextAlign = ContentAlignment.MiddleLeft;

        messageTextBox.AccessibleName = "한마디 · 최대 60자";
        messageTextBox.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        messageTextBox.Height = 36;
        messageTextBox.BackColor = Theme.Surface;
        messageTextBox.ForeColor = Theme.Text;
        messageTextBox.Margin = Padding.Empty;
        messageTextBox.Name = "messageTextBox";
        messageTextBox.TabIndex = 2;

        errorLabel.Dock = DockStyle.Fill;
        errorLabel.ForeColor = Theme.Danger;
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

        saveButton.BackColor = Theme.Hover;
        saveButton.FlatAppearance.BorderSize = 0;
        saveButton.FlatStyle = FlatStyle.Flat;
        saveButton.ForeColor = Theme.Text;
        saveButton.Margin = new Padding(0, 0, 8, 0);
        saveButton.Name = "saveButton";
        saveButton.Size = new Size(86, 34);
        saveButton.TabIndex = 0;
        saveButton.Text = "저장";
        saveButton.UseVisualStyleBackColor = false;
        saveButton.Click += SaveButton_Click;

        cancelButton.BackColor = Theme.Surface;
        cancelButton.DialogResult = DialogResult.Cancel;
        cancelButton.FlatAppearance.BorderSize = 0;
        cancelButton.FlatStyle = FlatStyle.Flat;
        cancelButton.ForeColor = Theme.Text;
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
        BackColor = Theme.Background;
        ClientSize = new Size(450, 278);
        Font = new Font(Theme.FontFamily, 10F);
        FormBorderStyle = FormBorderStyle.None;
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
