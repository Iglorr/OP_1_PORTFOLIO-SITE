using CoreApi.Domain;

namespace CoreApi.Features.Projects;

public interface IProjectRepository
{
    Task<List<Project>> GetAllAsync(CancellationToken cancellationToken);
    Task<Project?> GetByIdAsync(int id, CancellationToken cancellationToken);
    Task AddAsync(Project item, CancellationToken cancellationToken = default);
    Task UpdateAsync(Project item, CancellationToken cancellationToken);
    Task DeleteAsync(Project item, CancellationToken cancellationToken);
}
