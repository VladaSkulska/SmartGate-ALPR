namespace SmartGate.Api.Services;

public class ImageStorage(IWebHostEnvironment env)
{
    public async Task<string> SaveAsync(Stream image, string extension, CancellationToken ct = default)
    {
        var now = DateTime.UtcNow;
        var relative = $"uploads/{now:yyyy}/{now:MM}/{now:dd}/{Guid.NewGuid():N}{extension}";
        var full = ToFullPath(relative);
        Directory.CreateDirectory(Path.GetDirectoryName(full)!);

        await using var file = File.Create(full);
        await image.CopyToAsync(file, ct);
        return relative;
    }

    public void Delete(string relative)
    {
        var full = ToFullPath(relative);
        if (File.Exists(full)) File.Delete(full);
    }

    public static string ToUrl(string relative) => "/" + relative;

    private string ToFullPath(string relative) =>
        Path.Combine(env.WebRootPath, relative.Replace('/', Path.DirectorySeparatorChar));
}
