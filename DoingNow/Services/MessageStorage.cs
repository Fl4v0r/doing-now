using System.Text.Json;

namespace DoingNow.Services;

internal sealed class MessageStorage(string filePath)
{
    public string Load()
    {
        try
        {
            string message = JsonSerializer.Deserialize<string>(File.ReadAllText(filePath))?.Trim() ?? string.Empty;
            return ActivityState.IsValidMessage(message) ? message : string.Empty;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or JsonException)
        {
            return string.Empty;
        }
    }

    public bool TrySave(string message)
    {
        string pendingFile = filePath + "." + Guid.NewGuid().ToString("N") + ".tmp";
        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(filePath)!);
            File.WriteAllText(pendingFile, JsonSerializer.Serialize(message));
            File.Move(pendingFile, filePath, overwrite: true);
            return true;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            try
            {
                File.Delete(pendingFile);
            }
            catch (Exception cleanupError) when (cleanupError is IOException or UnauthorizedAccessException)
            {
                // 임시 파일 정리 실패가 저장 오류 안내를 가리지 않게 한다.
            }
            return false;
        }
    }
}
