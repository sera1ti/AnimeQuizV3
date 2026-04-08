using AnimeQuizMAUI.Models;

namespace AnimeQuizMAUI.Services;

public class CharacterImageCacheService
{
    private static readonly HttpClient HttpClient = new()
    {
        Timeout = TimeSpan.FromSeconds(15)
    };

    private readonly string _cacheDir;

    public CharacterImageCacheService()
    {
        _cacheDir = Path.Combine(FileSystem.CacheDirectory, "character-images");
        Directory.CreateDirectory(_cacheDir);
    }

    public async Task PrefetchAsync(IEnumerable<Character> characters)
    {
        var tasks = characters.Select(EnsureCachedAsync);
        await Task.WhenAll(tasks);
    }

    public async Task<ImageSource> GetImageSourceAsync(Character character)
    {
        // Local packaged image: instant and offline.
        if (!Uri.TryCreate(character.ImageUrl, UriKind.Absolute, out var absoluteUri) ||
            (absoluteUri.Scheme != Uri.UriSchemeHttp && absoluteUri.Scheme != Uri.UriSchemeHttps))
        {
            return ImageSource.FromFile(character.ImageUrl);
        }

        var path = GetCachePath(character);
        if (File.Exists(path))
            return ImageSource.FromFile(path);

        await EnsureCachedAsync(character);
        if (File.Exists(path))
            return ImageSource.FromFile(path);

        return new UriImageSource
        {
            Uri = absoluteUri,
            CachingEnabled = true,
            CacheValidity = TimeSpan.FromDays(30)
        };
    }

    private async Task EnsureCachedAsync(Character character)
    {
        if (!Uri.TryCreate(character.ImageUrl, UriKind.Absolute, out var uri) ||
            (uri.Scheme != Uri.UriSchemeHttp && uri.Scheme != Uri.UriSchemeHttps))
            return;

        var path = GetCachePath(character);
        if (File.Exists(path))
            return;

        try
        {
            await using var remoteStream = await HttpClient.GetStreamAsync(uri);
            await using var localStream = File.Create(path);
            await remoteStream.CopyToAsync(localStream);
        }
        catch
        {
            // Keep UI responsive even if network is unavailable.
        }
    }

    private string GetCachePath(Character character)
    {
        var ext = Path.GetExtension(character.ImageUrl);
        if (string.IsNullOrWhiteSpace(ext) || ext.Length > 5)
            ext = ".jpg";

        return Path.Combine(_cacheDir, $"{character.Id}{ext}");
    }
}
