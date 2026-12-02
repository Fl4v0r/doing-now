using DoingNow.Forms;
using DoingNow.Models;
using DoingNow.Services;
using DoingNow.Utilities;

namespace DoingNow.Controls;

public partial class GroupsView : UserControl
{
    private GroupService? service;
    private Group? displayedGroup;
    private ListViewItem? ownRow;
    private bool refreshing;
    private string ownName = "나";
    private string ownActivity = "감지 대기 중";
    private string ownMessage = "등록된 한마디 없음";

    public GroupsView()
    {
        InitializeComponent();
    }

    internal void Bind(GroupService groupService)
    {
        service = groupService;
        RefreshGroups();
    }

    internal void RefreshGroups()
    {
        if (service is null)
        {
            return;
        }

        Group? nextGroup = service.SelectedGroup;
        Guid? memberId = displayedGroup?.Id == nextGroup?.Id ? SelectedMember()?.Id : null;
        displayedGroup = nextGroup;
        refreshing = true;
        try
        {
            groupPicker.Items.Clear();
            foreach (Group group in service.Groups)
            {
                int index = groupPicker.Items.Add(group);
                if (group.Id == nextGroup?.Id)
                {
                    groupPicker.SelectedIndex = index;
                }
            }

            membersList.BeginUpdate();
            try
            {
                membersList.Items.Clear();
                ownRow = null;
                if (nextGroup is not null)
                {
                    ownRow = new ListViewItem(new[] { ownName, "내 상태", ownActivity, ownMessage })
                    {
                        ForeColor = Color.FromArgb(156, 183, 255)
                    };
                    membersList.Items.Add(ownRow);
                    foreach (GroupMember member in nextGroup.Members)
                    {
                        var row = new ListViewItem(new[] { member.Name, "테스트", member.Activity, member.Message })
                        {
                            Tag = member
                        };
                        membersList.Items.Add(row);
                        row.Selected = member.Id == memberId;
                    }
                }
            }
            finally
            {
                membersList.EndUpdate();
            }
        }
        finally
        {
            refreshing = false;
        }

        groupPicker.Enabled = nextGroup is not null;
        groupInfoLabel.Text = nextGroup is null
            ? "새 그룹을 만들면 본인 활동과 테스트 구성원을 볼 수 있습니다."
            : "본인 상태는 대시보드와 연동됩니다. 테스트 구성원은 이 PC에서 편집한 데이터입니다.";
        UpdateButtons();
        ResizeColumns();
    }

    internal void ShowOwnState(ActivityState state)
    {
        ownActivity = ActivityDisplayText.ForActivity(state);
        ownMessage = ActivityDisplayText.ForMessage(state);
        if (ownRow is not null)
        {
            ownRow.SubItems[2].Text = ownActivity;
            ownRow.SubItems[3].Text = ownMessage;
        }
    }

    internal void ShowOwnName(string nickname)
    {
        ownName = nickname.Length == 0 ? "나" : nickname;
        if (ownRow is not null)
        {
            ownRow.Text = ownName;
        }
    }

    private GroupMember? SelectedMember()
    {
        return membersList.SelectedItems.Count > 0 ? membersList.SelectedItems[0].Tag as GroupMember : null;
    }

    private void UpdateButtons()
    {
        bool hasGroup = displayedGroup is not null;
        bool hasMember = SelectedMember() is not null;
        groupRenameButton.Enabled = hasGroup;
        groupRemoveButton.Enabled = hasGroup;
        memberAddButton.Enabled = hasGroup;
        memberEditButton.Enabled = hasMember;
        memberRemoveButton.Enabled = hasMember;
    }

    private void GroupPicker_SelectedIndexChanged(object? sender, EventArgs e)
    {
        if (!refreshing && service is not null && groupPicker.SelectedItem is Group group &&
            service.SelectGroup(group.Id) is string error)
        {
            RefreshGroups();
            ShowError(error);
        }
    }

    private void GroupAddButton_Click(object? sender, EventArgs e)
    {
        if (service is GroupService groupService)
        {
            using var dialog = new GroupEditDialog();
            dialog.EditName(this, "새 그룹", string.Empty, groupService.AddGroup);
        }
    }

    private void GroupRenameButton_Click(object? sender, EventArgs e)
    {
        if (service is GroupService groupService && displayedGroup is Group group)
        {
            using var dialog = new GroupEditDialog();
            dialog.EditName(this, "그룹 이름 변경", group.Name, name => groupService.RenameGroup(group.Id, name));
        }
    }

    private void GroupRemoveButton_Click(object? sender, EventArgs e)
    {
        if (service is not null && displayedGroup is Group group &&
            ConfirmRemoval($"‘{group.Name}’ 그룹과 테스트 구성원을 삭제하시겠습니까?"))
        {
            ShowError(service.RemoveGroup(group.Id));
        }
    }

    private void MemberAddButton_Click(object? sender, EventArgs e)
    {
        EditMember(null);
    }

    private void MemberEditButton_Click(object? sender, EventArgs e)
    {
        if (SelectedMember() is GroupMember member)
        {
            EditMember(member);
        }
    }

    private void EditMember(GroupMember? member)
    {
        if (service is GroupService groupService && displayedGroup is Group group)
        {
            using var dialog = new GroupEditDialog();
            dialog.EditMember(this, member, (name, activity, message) =>
                groupService.SaveMember(group.Id, member?.Id, name, activity, message));
        }
    }

    private void MemberRemoveButton_Click(object? sender, EventArgs e)
    {
        if (service is not null && displayedGroup is Group group && SelectedMember() is GroupMember member &&
            ConfirmRemoval($"테스트 구성원 ‘{member.Name}’을(를) 삭제하시겠습니까?"))
        {
            ShowError(service.RemoveMember(group.Id, member.Id));
        }
    }

    private bool ConfirmRemoval(string question)
    {
        return MessageBox.Show(this, question, "삭제 확인", MessageBoxButtons.YesNo,
            MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) == DialogResult.Yes;
    }

    private void ShowError(string? error)
    {
        if (error is not null)
        {
            MessageBox.Show(this, error, "로컬 그룹", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    private void MembersList_SelectedIndexChanged(object? sender, EventArgs e)
    {
        if (!refreshing)
        {
            UpdateButtons();
        }
    }

    private void MembersList_Resize(object? sender, EventArgs e)
    {
        ResizeColumns();
    }

    private void ResizeColumns()
    {
        int width = Math.Max(0, membersList.ClientSize.Width - SystemInformation.VerticalScrollBarWidth);
        nameColumn.Width = width * 19 / 100;
        kindColumn.Width = width * 15 / 100;
        activityColumn.Width = width * 26 / 100;
        messageColumn.Width = width - nameColumn.Width - kindColumn.Width - activityColumn.Width;
    }
}
