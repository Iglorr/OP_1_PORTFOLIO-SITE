using CoreApi.Data;
using CoreApi.Domain;
using Microsoft.EntityFrameworkCore;

namespace CoreApi.Features.Projects;

public class ProjectRepository : IProjectRepository
{
    private readonly PortfolioDBContext dbContext;

    public ProjectRepository(PortfolioDBContext dbContext)
    {
        this.dbContext = dbContext;
    }

    public Task<List<Project>> GetAllAsync(CancellationToken cancellationToken)
    {
        return dbContext.Projects.AsNoTracking().ToListAsync(cancellationToken);
    }

    public Task<Project?> GetByIdAsync(int id, CancellationToken cancellationToken)
    {
        return dbContext.Projects.FirstOrDefaultAsync(item => item.Id == id, cancellationToken);
    }

    public async Task AddAsync(Project item, CancellationToken cancellationToken = default)
    {
        dbContext.Projects.Add(item);
        await dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task UpdateAsync(Project item, CancellationToken cancellationToken)
    {
        dbContext.Projects.Update(item);
        await dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task DeleteAsync(Project item, CancellationToken cancellationToken)
    {
        dbContext.Projects.Remove(item);
        await dbContext.SaveChangesAsync(cancellationToken);
    }
}
