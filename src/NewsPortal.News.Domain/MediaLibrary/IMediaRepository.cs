namespace NewsPortal.News.Domain.MediaLibrary;

public interface IMediaRepository
{
    Task<Media?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<bool> ExistsAsync(int id, CancellationToken cancellationToken = default);
    void Add(Media media);
    void Remove(Media media);
}
