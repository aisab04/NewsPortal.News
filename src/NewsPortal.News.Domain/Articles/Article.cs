using NewsPortal.News.Domain.Common;

namespace NewsPortal.News.Domain.Articles;

public class Article : SoftDeletableEntity
{
    public const int TitleMaxLength = 200;
    public const int SummaryMaxLength = 500;
    public const int AuthorNameMaxLength = 200;
    public const int MaxGalleryItems = 30;

    private readonly List<ArticleMedia> _gallery = [];

    public int Id { get; private set; }
    public string Title { get; private set; } = string.Empty;
    public Slug Slug { get; private set; } = null!;
    public string? Summary { get; private set; }
    public string Content { get; private set; } = string.Empty;
    public ArticleStatus Status { get; private set; }
    public DateTime? PublishedAt { get; private set; }
    public int CategoryId { get; private set; }
    public Guid AuthorId { get; private set; }
    public string AuthorName { get; private set; } = string.Empty;
    public int? CoverMediaId { get; private set; }

    public IReadOnlyList<ArticleMedia> Gallery => _gallery.AsReadOnly();

    private Article() { }

    public static Article CreateDraft(string title, int categoryId, Guid authorId, string authorName)
    {
        if (authorId == Guid.Empty)
            throw new DomainException("Autor vijesti je obavezan.");

        if (string.IsNullOrWhiteSpace(authorName) || authorName.Trim().Length > AuthorNameMaxLength)
            throw new DomainException($"Ime autora je obavezno i može imati najviše {AuthorNameMaxLength} znakova.");

        var article = new Article
        {
            Status = ArticleStatus.Draft,
            AuthorId = authorId,
            AuthorName = authorName.Trim()
        };
        article.ChangeTitle(title);
        article.ChangeCategory(categoryId);
        return article;
    }

    public void ChangeTitle(string title)
    {
        EnsureNotArchived();

        if (string.IsNullOrWhiteSpace(title))
            throw new DomainException("Naslov vijesti je obavezan.");

        if (title.Trim().Length > TitleMaxLength)
            throw new DomainException($"Naslov može imati najviše {TitleMaxLength} znakova.");

        Title = title.Trim();

        if (Status == ArticleStatus.Draft)
            Slug = Slug.FromTitle(Title);
    }

    public void ChangeSlug(Slug slug)
    {
        EnsureNotArchived();
        Slug = slug;
    }

    public void ChangeSummary(string? summary)
    {
        EnsureNotArchived();

        if (summary?.Trim().Length > SummaryMaxLength)
            throw new DomainException($"Sažetak može imati najviše {SummaryMaxLength} znakova.");

        if (Status == ArticleStatus.Published && string.IsNullOrWhiteSpace(summary))
            throw new DomainException("Objavljena vijest mora imati sažetak.");

        Summary = string.IsNullOrWhiteSpace(summary) ? null : summary.Trim();
    }

    public void ChangeContent(string? content)
    {
        EnsureNotArchived();

        if (Status == ArticleStatus.Published && string.IsNullOrWhiteSpace(content))
            throw new DomainException("Objavljena vijest mora imati sadržaj.");

        Content = content?.Trim() ?? string.Empty;
    }

    public void ChangeCategory(int categoryId)
    {
        EnsureNotArchived();

        if (categoryId <= 0)
            throw new DomainException("Rubrika je obavezna.");

        CategoryId = categoryId;
    }

    public void Publish(DateTime publishedAtUtc)
    {
        if (Status == ArticleStatus.Published)
            throw new DomainException("Vijest je već objavljena.");

        EnsureNotArchived();

        if (string.IsNullOrWhiteSpace(Summary))
            throw new DomainException("Vijest ne može biti objavljena bez sažetka.");

        if (string.IsNullOrWhiteSpace(Content))
            throw new DomainException("Vijest ne može biti objavljena bez sadržaja.");

        Status = ArticleStatus.Published;
        PublishedAt = publishedAtUtc;
    }

    public void Archive()
    {
        if (Status != ArticleStatus.Published)
            throw new DomainException("Samo objavljena vijest može biti arhivirana.");

        Status = ArticleStatus.Archived;
    }

    public void SetCover(int mediaId)
    {
        EnsureNotArchived();

        if (mediaId <= 0)
            throw new DomainException("Naslovna slika nije ispravna.");

        CoverMediaId = mediaId;
    }

    public void RemoveCover()
    {
        EnsureNotArchived();
        CoverMediaId = null;
    }

    public void AddToGallery(int mediaId, string? caption)
    {
        EnsureNotArchived();

        if (mediaId <= 0)
            throw new DomainException("Medij nije ispravan.");

        if (_gallery.Any(m => m.MediaId == mediaId))
            throw new DomainException("Ovaj medij je već u galeriji.");

        if (_gallery.Count >= MaxGalleryItems)
            throw new DomainException($"Galerija može imati najviše {MaxGalleryItems} stavki.");

        _gallery.Add(new ArticleMedia(mediaId, _gallery.Count + 1, caption));
    }

    public void RemoveFromGallery(int mediaId)
    {
        EnsureNotArchived();

        var galleryItem = _gallery.FirstOrDefault(m => m.MediaId == mediaId)
            ?? throw new DomainException("Ovaj medij nije u galeriji.");

        _gallery.Remove(galleryItem);

        for (var i = 0; i < _gallery.Count; i++)
            _gallery[i].ChangeDisplayOrder(i + 1);
    }

    private void EnsureNotArchived()
    {
        if (Status == ArticleStatus.Archived)
            throw new DomainException("Arhivirana vijest se ne može mijenjati.");
    }
}
