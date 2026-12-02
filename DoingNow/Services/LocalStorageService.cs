using System.Text.Json;

namespace DoingNow.Services;

internal sealed class LocalStorageService(string filePath)
{
    public T? Load<T>() where T : class
    {
        try
        {
            return JsonSerializer.Deserialize<T>(File.ReadAllText(filePath));
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or JsonException)
        {
            return null;
        }
    }

    public bool TrySave<T>(T value)
    {
        string pendingFile = filePath + "." + Guid.NewGuid().ToString("N") + ".tmp";
        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(filePath)!);
            File.WriteAllText(pendingFile, JsonSerializer.Serialize(value));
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
