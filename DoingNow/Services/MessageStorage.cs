namespace DoingNow.Services;

internal sealed class MessageStorage(string filePath)
{
    private readonly LocalStorageService storage = new(filePath);

    public string Load()
    {
        string message = storage.Load<string>()?.Trim() ?? string.Empty;
        return ActivityState.IsValidMessage(message) ? message : string.Empty;
    }

    public bool TrySave(string message)
    {
        return storage.TrySave(message);
    }
}
