using NewsPortal.News.Domain.Common;

namespace NewsPortal.News.Domain.Articles;

public interface IArticleRepository
{
    Task<Article?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<bool> SlugExistsAsync(Slug slug, int? excludeArticleId = null, CancellationToken cancellationToken = default);
    Task<bool> AnyInCategoryAsync(int categoryId, CancellationToken cancellationToken = default);
    Task<bool> IsMediaInUseAsync(int mediaId, CancellationToken cancellationToken = default);
    void Add(Article article);
    void Remove(Article article);
}
