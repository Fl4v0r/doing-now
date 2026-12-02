namespace DoingNow.Forms;

public partial class PromptDialog : FramelessForm
{
    public PromptDialog()
    {
        InitializeComponent();
        EnableDrag(titleLabel);
    }

    internal static bool Confirm(IWin32Window owner, string title, string message, string action = "확인")
    {
        using var dialog = new PromptDialog();
        dialog.Configure(title, message, action, true);
        return dialog.ShowDialog(owner) == DialogResult.OK;
    }

    internal static void Alert(IWin32Window? owner, string title, string message)
    {
        using var dialog = new PromptDialog();
        dialog.Configure(title, message, "확인", false);
        dialog.ShowDialog(owner);
    }

    private void Configure(string title, string message, string action, bool canCancel)
    {
        Text = titleLabel.Text = title;
        messageBox.Text = message;
        acceptButton.Text = action;
        cancelButton.Visible = canCancel;
        CancelButton = canCancel ? cancelButton : acceptButton;
        AcceptButton = acceptButton;
        ActiveControl = acceptButton;
    }

    protected override void OnShown(EventArgs e)
    {
        base.OnShown(e);
        PlaceOnScreen(Screen.FromRectangle(Bounds), Location);
    }
}
