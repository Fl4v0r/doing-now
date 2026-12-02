namespace DoingNow.Models;

internal sealed record Group(Guid Id, string Name, IReadOnlyList<GroupMember> Members);

internal sealed record GroupMember(Guid Id, string Name, string Activity, string Message);

internal sealed record GroupData(IReadOnlyList<Group> Groups, Guid? SelectedGroupId);
