using DoingNow.Controls;
using DoingNow.Utilities;

namespace DoingNow.Forms;

partial class PromptDialog
{
    private TableLayoutPanel promptLayout = null!;
    private Label titleLabel = null!;
    private TextBox messageBox = null!;
    private FlowLayoutPanel buttonLayout = null!;
    private ThemeButton acceptButton = null!;
    private ThemeButton cancelButton = null!;

    private void InitializeComponent()
    {
        promptLayout = new TableLayoutPanel();
        promptLayout.Name = "promptLayout";
        titleLabel = new Label();
        titleLabel.Name = "titleLabel";
        messageBox = new TextBox();
        messageBox.Name = "messageBox";
        buttonLayout = new FlowLayoutPanel();
        buttonLayout.Name = "buttonLayout";
        acceptButton = new ThemeButton();
        acceptButton.Name = "acceptButton";
        cancelButton = new ThemeButton();
        cancelButton.Name = "cancelButton";
        SuspendLayout();

        promptLayout.Dock = DockStyle.Fill;
        promptLayout.Padding = new Padding(20);
        promptLayout.ColumnCount = 1;
        promptLayout.RowCount = 3;
        promptLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        promptLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 38F));
        promptLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        promptLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 36F));
        promptLayout.Controls.Add(titleLabel, 0, 0);
        promptLayout.Controls.Add(messageBox, 0, 1);
        promptLayout.Controls.Add(buttonLayout, 0, 2);

        titleLabel.Dock = DockStyle.Fill;
        titleLabel.Margin = Padding.Empty;
        titleLabel.Font = new Font(Theme.FontFamily, 14F, FontStyle.Bold);
        titleLabel.ForeColor = Theme.Text;
        titleLabel.TextAlign = ContentAlignment.MiddleLeft;
        titleLabel.UseMnemonic = false;

        messageBox.Dock = DockStyle.Fill;
        messageBox.Margin = new Padding(0, 6, 0, 6);
        messageBox.BackColor = Theme.Background;
        messageBox.ForeColor = Theme.Secondary;
        messageBox.BorderStyle = BorderStyle.None;
        messageBox.Multiline = true;
        messageBox.ReadOnly = true;
        messageBox.ScrollBars = ScrollBars.Vertical;
        messageBox.AccessibleName = "안내 내용";

        buttonLayout.Dock = DockStyle.Fill;
        buttonLayout.Margin = Padding.Empty;
        buttonLayout.FlowDirection = FlowDirection.RightToLeft;
        buttonLayout.WrapContents = false;
        buttonLayout.Controls.Add(acceptButton);
        buttonLayout.Controls.Add(cancelButton);

        acceptButton.DialogResult = DialogResult.OK;
        acceptButton.BackColor = Theme.Hover;
        acceptButton.ForeColor = Theme.Accent;
        acceptButton.Size = new Size(94, 36);
        acceptButton.Margin = Padding.Empty;
        acceptButton.TabIndex = 0;

        cancelButton.DialogResult = DialogResult.Cancel;
        cancelButton.Size = new Size(84, 36);
        cancelButton.Margin = new Padding(0, 0, 8, 0);
        cancelButton.Text = "취소";
        cancelButton.TabIndex = 1;

        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        ClientSize = new Size(412, 212);
        Font = new Font(Theme.FontFamily, 10F);
        FormBorderStyle = FormBorderStyle.None;
        ShowInTaskbar = false;
        StartPosition = FormStartPosition.CenterParent;
        Controls.Add(promptLayout);
        ResumeLayout(false);
    }
}
