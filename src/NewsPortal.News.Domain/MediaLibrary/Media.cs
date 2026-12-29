using NewsPortal.News.Domain.Common;

namespace NewsPortal.News.Domain.MediaLibrary;

public class Media : SoftDeletableEntity
{
    public const int UrlMaxLength = 1000;
    public const int FileNameMaxLength = 260;
    public const int ContentTypeMaxLength = 100;
    public const int AltTextMaxLength = 300;
    public const long MaxImageSizeBytes = 10L * 1024 * 1024;
    public const long MaxVideoSizeBytes = 500L * 1024 * 1024;

    public int Id { get; private set; }
    public MediaType Type { get; private set; }
    public string Url { get; private set; } = string.Empty;
    public string? ThumbnailUrl { get; private set; }
    public string FileName { get; private set; } = string.Empty;
    public string ContentType { get; private set; } = string.Empty;
    public long SizeBytes { get; private set; }
    public string? AltText { get; private set; }
    public int? DurationSeconds { get; private set; }

    private Media() { }

    public static Media CreateImage(string url, string fileName, string contentType, long sizeBytes, string? altText)
    {
        if (!contentType.StartsWith("image/", StringComparison.OrdinalIgnoreCase))
            throw new DomainException("Slika mora biti fajl tipa image/*.");

        if (sizeBytes > MaxImageSizeBytes)
            throw new DomainException("Slika može imati najviše 10 MB.");

        var media = new Media { Type = MediaType.Image };
        media.SetFile(url, fileName, contentType, sizeBytes);
        media.ChangeAltText(altText);
        return media;
    }

    public static Media CreateVideo(string url, string fileName, string contentType, long sizeBytes,
        int durationSeconds, string? thumbnailUrl)
    {
        if (!contentType.StartsWith("video/", StringComparison.OrdinalIgnoreCase))
            throw new DomainException("Video mora biti fajl tipa video/*.");

        if (sizeBytes > MaxVideoSizeBytes)
            throw new DomainException("Video može imati najviše 500 MB.");

        if (durationSeconds <= 0)
            throw new DomainException("Trajanje videa mora biti veće od nule.");

        if (thumbnailUrl?.Length > UrlMaxLength)
            throw new DomainException($"URL sličice može imati najviše {UrlMaxLength} znakova.");

        var media = new Media
        {
            Type = MediaType.Video,
            DurationSeconds = durationSeconds,
            ThumbnailUrl = thumbnailUrl
        };
        media.SetFile(url, fileName, contentType, sizeBytes);
        return media;
    }

    public void ChangeAltText(string? altText)
    {
        if (altText?.Length > AltTextMaxLength)
            throw new DomainException($"Opis slike može imati najviše {AltTextMaxLength} znakova.");

        AltText = string.IsNullOrWhiteSpace(altText) ? null : altText.Trim();
    }

    private void SetFile(string url, string fileName, string contentType, long sizeBytes)
    {
        if (string.IsNullOrWhiteSpace(url) || url.Length > UrlMaxLength)
            throw new DomainException($"URL fajla je obavezan i može imati najviše {UrlMaxLength} znakova.");

        if (string.IsNullOrWhiteSpace(fileName) || fileName.Length > FileNameMaxLength)
            throw new DomainException($"Ime fajla je obavezno i može imati najviše {FileNameMaxLength} znakova.");

        if (contentType.Length > ContentTypeMaxLength)
            throw new DomainException($"Content type može imati najviše {ContentTypeMaxLength} znakova.");

        if (sizeBytes <= 0)
            throw new DomainException("Fajl ne može biti prazan.");

        Url = url;
        FileName = fileName;
        ContentType = contentType;
        SizeBytes = sizeBytes;
    }
}
