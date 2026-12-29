using NewsPortal.News.Domain.Common;

namespace NewsPortal.News.Domain.Articles;

public class ArticleMedia
{
    public const int CaptionMaxLength = 300;

    public int ArticleId { get; private set; }
    public int MediaId { get; private set; }
    public int DisplayOrder { get; private set; }
    public string? Caption { get; private set; }

    private ArticleMedia() { }

    internal ArticleMedia(int mediaId, int displayOrder, string? caption)
    {
        MediaId = mediaId;
        ChangeDisplayOrder(displayOrder);
        ChangeCaption(caption);
    }

    internal void ChangeDisplayOrder(int displayOrder)
    {
        if (displayOrder < 1)
            throw new DomainException("Redoslijed u galeriji počinje od 1.");

        DisplayOrder = displayOrder;
    }

    internal void ChangeCaption(string? caption)
    {
        if (caption?.Trim().Length > CaptionMaxLength)
            throw new DomainException($"Opis u galeriji može imati najviše {CaptionMaxLength} znakova.");

        Caption = string.IsNullOrWhiteSpace(caption) ? null : caption.Trim();
    }
}
