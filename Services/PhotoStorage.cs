using ClothesManager.Api.Validation;

namespace ClothesManager.Api.Services;

public sealed class PhotoStorage(IWebHostEnvironment environment)
{
    private readonly string _directory = Path.Combine(environment.ContentRootPath, "data", "photos");

    public async Task<PhotoCheck> CheckAsync(IFormFile? photo, CancellationToken ct)
    {
        if (photo is null) return new PhotoCheck(null, false);
        if (photo.Length > ApiValidation.PhotoMaxBytes) return new PhotoCheck(null, true);

        var extension = Path.GetExtension(photo.FileName).ToLowerInvariant();
        var expectedType = extension switch
        {
            ".jpg" or ".jpeg" => "image/jpeg",
            ".png" => "image/png",
            ".webp" => "image/webp",
            _ => null
        };
        if (expectedType is null || photo.ContentType != expectedType || photo.Length < 12)
            return new PhotoCheck(null, false, "JPEG、PNG、WebPの画像を指定してください。");

        var signature = new byte[12];
        await using var stream = photo.OpenReadStream();
        await stream.ReadExactlyAsync(signature, ct);
        var valid = expectedType switch
        {
            "image/jpeg" => signature[0] == 0xff && signature[1] == 0xd8 && signature[2] == 0xff,
            "image/png" => signature.AsSpan(0, 8).SequenceEqual(new byte[] { 137, 80, 78, 71, 13, 10, 26, 10 }),
            "image/webp" => signature.AsSpan(0, 4).SequenceEqual("RIFF"u8) &&
                            signature.AsSpan(8, 4).SequenceEqual("WEBP"u8),
            _ => false
        };
        return valid
            ? new PhotoCheck(expectedType, false)
            : new PhotoCheck(null, false, "画像の内容がファイル形式と一致しません。");
    }

    public async Task<string> SaveAsync(IFormFile photo, string contentType, CancellationToken ct)
    {
        Directory.CreateDirectory(_directory);
        var extension = contentType switch
        {
            "image/jpeg" => ".jpg",
            "image/png" => ".png",
            "image/webp" => ".webp",
            _ => throw new InvalidOperationException("Unsupported photo type")
        };
        var filename = $"{Guid.NewGuid():N}{extension}";
        var path = Path.Combine(_directory, filename);
        try
        {
            await using var output = new FileStream(path, FileMode.CreateNew, FileAccess.Write, FileShare.None);
            await photo.CopyToAsync(output, ct);
            return filename;
        }
        catch
        {
            File.Delete(path);
            throw;
        }
    }

    public string? GetPath(string filename)
    {
        if (filename != Path.GetFileName(filename)) return null;
        var extension = Path.GetExtension(filename);
        if (extension is not (".jpg" or ".png" or ".webp")) return null;
        return Path.Combine(_directory, filename);
    }

    public static string? GetContentType(string filename) => Path.GetExtension(filename) switch
    {
        ".jpg" => "image/jpeg",
        ".png" => "image/png",
        ".webp" => "image/webp",
        _ => null
    };

    public void Delete(string? filename)
    {
        if (filename is null) return;
        var path = GetPath(filename);
        if (path is not null) File.Delete(path);
    }
}

public sealed record PhotoCheck(string? ContentType, bool TooLarge, string? Error = null);
