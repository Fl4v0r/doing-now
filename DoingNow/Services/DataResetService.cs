namespace DoingNow.Services;

internal static class DataResetService
{
    public static bool TryReset(string directory, out string? remainingDirectory)
    {
        remainingDirectory = null;
        string previous = directory + ".reset-" + Guid.NewGuid().ToString("N");
        try
        {
            FileAttributes attributes = File.GetAttributes(directory);
            if (!attributes.HasFlag(FileAttributes.Directory) || attributes.HasFlag(FileAttributes.ReparsePoint))
            {
                return false;
            }

            // 파일별로 지우기 전에 폴더를 옮겨 기존 데이터가 일부만 적용되는 것을 막는다.
            Directory.Move(directory, previous);
        }
        catch (Exception ex) when (ex is FileNotFoundException or DirectoryNotFoundException)
        {
            return true;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            return false;
        }

        try
        {
            Directory.Delete(previous, recursive: true);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            remainingDirectory = previous;
        }
        return true;
    }
}
