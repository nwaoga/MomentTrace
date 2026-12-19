using MomentTrace.Core;

namespace MomentTrace.Tests;

public class PreviewCacheTests
{
    [Theory]
    [InlineData(100, 2)]
    [InlineData(10, 1)]
    [InlineData(20, 2)]
    public void TrimsByAgeThenCombinedSizeAndPreservesOtherFiles(long budget, int remaining)
    {
        var root = Directory.CreateTempSubdirectory();
        try
        {
            var shots = root.CreateSubdirectory("screenshots");
            var thumbs = root.CreateSubdirectory("thumbnails");
            var now = DateTime.UtcNow;
            string Add(DirectoryInfo folder, string name, int age)
            {
                var path = Path.Combine(folder.FullName, name);
                File.WriteAllBytes(path, new byte[10]);
                File.SetLastWriteTimeUtc(path, now.AddDays(-age));
                return path;
            }
            var old = Add(shots, $"20260101-120000-000-{Guid.NewGuid():N}.png", 31);
            var latest = Add(shots, $"20260101-120001-000-{Guid.NewGuid():N}.jpg", 1);
            var thumb = Add(thumbs, new string('A', 64) + ".jpg", 2);
            var other = Add(shots, "personal.png", 90);
            var db = Add(root, "timeline.db", 90);

            var result = PreviewCache.Trim(root.FullName, budget, now.AddDays(-30));

            Assert.Equal((remaining * 10L, remaining, 0), result);
            Assert.False(File.Exists(old));
            Assert.Equal(remaining == 2, File.Exists(thumb));
            Assert.True(File.Exists(latest));
            Assert.True(File.Exists(other));
            Assert.True(File.Exists(db));
        }
        finally
        {
            root.Delete(true);
        }
    }
}
