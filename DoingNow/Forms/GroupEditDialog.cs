using DoingNow.Models;

namespace DoingNow.Forms;

public partial class GroupEditDialog : Form
{
    private Func<string, string, string, string?>? save;

    public GroupEditDialog()
    {
        InitializeComponent();
    }

    internal DialogResult EditName(IWin32Window owner, string title, string initialName, Func<string, string?> saveName,
        string fieldName = "그룹 이름")
    {
        Text = title;
        nameLabel.Text = fieldName;
        nameTextBox.AccessibleName = fieldName;
        nameTextBox.Text = initialName;
        activityLabel.Visible = activityTextBox.Visible = false;
        messageLabel.Visible = messageTextBox.Visible = false;
        editorLayout.RowStyles[1].Height = 0;
        editorLayout.RowStyles[2].Height = 0;
        ClientSize = new Size(ClientSize.Width, ClientSize.Height - 84);
        save = (name, _, _) => saveName(name);
        return ShowDialog(owner);
    }

    internal void EditMember(IWin32Window owner, GroupMember? member, Func<string, string, string, string?> saveMember)
    {
        Text = member is null ? "테스트 구성원 추가" : "테스트 구성원 수정";
        nameTextBox.Text = member?.Name ?? string.Empty;
        activityTextBox.Text = member?.Activity ?? string.Empty;
        messageTextBox.Text = member?.Message ?? string.Empty;
        save = saveMember;
        ShowDialog(owner);
    }

    private void SaveButton_Click(object? sender, EventArgs e)
    {
        if (save is null)
        {
            return;
        }

        errorLabel.Text = save(nameTextBox.Text, activityTextBox.Text, messageTextBox.Text) ?? string.Empty;
        if (errorLabel.Text.Length == 0)
        {
            DialogResult = DialogResult.OK;
        }
    }
}
