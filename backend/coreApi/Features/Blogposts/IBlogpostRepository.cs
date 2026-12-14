using CoreApi.Domain;

namespace CoreApi.Features.Blogposts;

public interface IBlogpostRepository
{
    Task<List<Blogpost>> GetAllAsync(CancellationToken cancellationToken);
    Task<Blogpost?> GetByIdAsync(int id, CancellationToken cancellationToken);
    Task AddAsync(Blogpost item, CancellationToken cancellationToken = default);
    Task UpdateAsync(Blogpost item, CancellationToken cancellationToken);
    Task DeleteAsync(Blogpost item, CancellationToken cancellationToken);
}
