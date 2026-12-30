using NewsPortal.News.Domain.Common;

namespace NewsPortal.News.Domain.Categories;

public interface ICategoryRepository
{
    Task<Category?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<bool> ExistsAsync(int id, CancellationToken cancellationToken = default);
    Task<bool> SlugExistsAsync(Slug slug, int? excludeCategoryId = null, CancellationToken cancellationToken = default);
    void Add(Category category);
    void Remove(Category category);
}
