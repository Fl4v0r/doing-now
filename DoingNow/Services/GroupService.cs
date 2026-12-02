using DoingNow.Models;

namespace DoingNow.Services;

internal sealed class GroupService
{
    private readonly LocalStorageService storage;
    private GroupData data;

    public GroupService(LocalStorageService storage)
    {
        this.storage = storage;
        GroupData? saved = storage.Load<GroupData>();
        if (saved is null || !IsValid(saved))
        {
            saved = CreateSamples();
        }

        Guid? selected = saved.Groups.FirstOrDefault(group => group.Id == saved.SelectedGroupId)?.Id
            ?? saved.Groups.FirstOrDefault()?.Id;
        data = saved with { SelectedGroupId = selected };
    }

    public event EventHandler? Changed;

    public IReadOnlyList<Group> Groups => data.Groups;
    public Group? SelectedGroup => Groups.FirstOrDefault(group => group.Id == data.SelectedGroupId);

    public string? SelectGroup(Guid id)
    {
        if (!Groups.Any(group => group.Id == id))
        {
            return "그룹을 찾을 수 없습니다.";
        }

        return id == data.SelectedGroupId ? null : Save(data with { SelectedGroupId = id });
    }

    public string? AddGroup(string name)
    {
        name = name.Trim();
        string? error = CheckGroupName(name);
        if (error is not null)
        {
            return error;
        }

        var group = new Group(Guid.NewGuid(), name, Array.Empty<GroupMember>());
        return Save(new GroupData(Groups.Append(group).ToArray(), group.Id));
    }

    public string? RenameGroup(Guid id, string name)
    {
        Group? group = Groups.FirstOrDefault(item => item.Id == id);
        if (group is null)
        {
            return "그룹을 찾을 수 없습니다.";
        }

        name = name.Trim();
        string? error = CheckGroupName(name, id);
        return error ?? ReplaceGroup(group with { Name = name });
    }

    public string? RemoveGroup(Guid id)
    {
        Group[] groups = Groups.Where(group => group.Id != id).ToArray();
        if (groups.Length == Groups.Count)
        {
            return "그룹을 찾을 수 없습니다.";
        }

        Guid? selected = data.SelectedGroupId == id ? groups.FirstOrDefault()?.Id : data.SelectedGroupId;
        return Save(new GroupData(groups, selected));
    }

    public string? SaveMember(Guid groupId, Guid? memberId, string name, string activity, string message)
    {
        Group? group = Groups.FirstOrDefault(item => item.Id == groupId);
        if (group is null || (memberId.HasValue && !group.Members.Any(member => member.Id == memberId)))
        {
            return "그룹 또는 구성원을 찾을 수 없습니다.";
        }

        name = name.Trim();
        message = message.Trim();
        if (name.Length == 0)
        {
            return "테스트 구성원의 이름을 입력하세요.";
        }

        if (!ActivityState.IsValidMessage(message))
        {
            return "한마디는 최대 60자까지 저장할 수 있습니다.";
        }

        var member = new GroupMember(memberId ?? Guid.NewGuid(), name, activity.Trim(), message);
        GroupMember[] members = memberId.HasValue
            ? group.Members.Select(item => item.Id == memberId ? member : item).ToArray()
            : group.Members.Append(member).ToArray();
        return ReplaceGroup(group with { Members = members });
    }

    public string? RemoveMember(Guid groupId, Guid memberId)
    {
        Group? group = Groups.FirstOrDefault(item => item.Id == groupId);
        if (group is null || !group.Members.Any(member => member.Id == memberId))
        {
            return "그룹 또는 구성원을 찾을 수 없습니다.";
        }

        return ReplaceGroup(group with { Members = group.Members.Where(member => member.Id != memberId).ToArray() });
    }

    private string? CheckGroupName(string name, Guid? exceptId = null)
    {
        if (name.Length == 0)
        {
            return "그룹 이름을 입력하세요.";
        }

        return Groups.Any(group => group.Id != exceptId && string.Equals(group.Name, name, StringComparison.OrdinalIgnoreCase))
            ? "이미 같은 이름의 그룹이 있습니다."
            : null;
    }

    private string? ReplaceGroup(Group replacement)
    {
        return Save(data with { Groups = Groups.Select(group => group.Id == replacement.Id ? replacement : group).ToArray() });
    }

    private string? Save(GroupData next)
    {
        if (!storage.TrySave(next))
        {
            return "그룹 데이터를 저장하지 못했습니다. 다시 시도하세요.";
        }

        data = next;
        Changed?.Invoke(this, EventArgs.Empty);
        return null;
    }

    private static bool IsValid(GroupData saved)
    {
        if (saved.Groups is null)
        {
            return false;
        }

        var groupIds = new HashSet<Guid>();
        foreach (Group group in saved.Groups)
        {
            if (group is null || group.Id == Guid.Empty || !groupIds.Add(group.Id) ||
                string.IsNullOrWhiteSpace(group.Name) || group.Members is null)
            {
                return false;
            }

            var memberIds = new HashSet<Guid>();
            if (group.Members.Any(member => member is null || member.Id == Guid.Empty || !memberIds.Add(member.Id) ||
                string.IsNullOrWhiteSpace(member.Name) || member.Activity is null || member.Message is null ||
                !ActivityState.IsValidMessage(member.Message)))
            {
                return false;
            }
        }

        return true;
    }

    private static GroupData CreateSamples()
    {
        var study = new Group(Guid.NewGuid(), "과제 모임 (예시)", new[]
        {
            new GroupMember(Guid.NewGuid(), "민지", "Visual Studio", "과제 코드 정리 중"),
            new GroupMember(Guid.NewGuid(), "현우", "메모장", "발표 내용 메모 중")
        });
        var friends = new Group(Guid.NewGuid(), "친구 모임 (예시)", new[]
        {
            new GroupMember(Guid.NewGuid(), "지우", "자리 비움", "잠시 쉬는 중")
        });
        return new GroupData(new[] { study, friends }, study.Id);
    }
}
