using System.Text.RegularExpressions;

namespace MomentTrace.Core;

public static class PreviewCache
{
    private static readonly Regex Capture = new(
        @"\A[0-9]{8}-[0-9]{6}-[0-9]{3}-[a-fA-F0-9]{32}\.(png|jpg)\z");
    private static readonly Regex Thumbnail = new(@"\A[A-F0-9]{64}\.jpg\z");

    public static (long Bytes, int Count, int Failures) Trim(
        string root, long maxBytes, DateTime cutoffUtc)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(maxBytes);
        var files = new List<(FileInfo File, DateTime Modified, long Bytes)>();
        int failures = 0;
        if (Directory.Exists(root) && !IsLink(new DirectoryInfo(root)))
        {
            Scan("screenshots", Capture);
            Scan("thumbnails", Thumbnail);
        }

        long bytes = files.Sum(item => item.Bytes);
        int count = files.Count;
        foreach (var item in files.OrderBy(item => item.Modified))
        {
            if (item.Modified >= cutoffUtc && bytes <= maxBytes)
                break;
            try
            {
                item.File.Delete();
                bytes -= item.Bytes;
                count--;
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                failures++;
            }
        }
        return (bytes, count, failures);

        void Scan(string name, Regex pattern)
        {
            var folder = new DirectoryInfo(Path.Combine(root, name));
            try
            {
                if (!folder.Exists || IsLink(folder)) return;
                foreach (var file in folder.EnumerateFiles())
                {
                    if (pattern.IsMatch(file.Name) && !IsLink(file))
                        files.Add((file, file.LastWriteTimeUtc, file.Length));
                }
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                failures++;
            }
        }
    }

    private static bool IsLink(FileSystemInfo entry) =>
        (entry.Attributes & FileAttributes.ReparsePoint) != 0;
}
