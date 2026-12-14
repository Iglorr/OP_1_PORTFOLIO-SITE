using CoreApi.Data;
using CoreApi.Domain;
using Microsoft.EntityFrameworkCore;

namespace CoreApi.Features.Blogposts;

public class BlogpostRepository : IBlogpostRepository
{
    private readonly PortfolioDBContext dbContext;

    public BlogpostRepository(PortfolioDBContext dbContext)
    {
        this.dbContext = dbContext;
    }

    public Task<List<Blogpost>> GetAllAsync(CancellationToken cancellationToken)
    {
        return dbContext.Blogposts.AsNoTracking().ToListAsync(cancellationToken);
    }

    public Task<Blogpost?> GetByIdAsync(int id, CancellationToken cancellationToken)
    {
        return dbContext.Blogposts.FirstOrDefaultAsync(item => item.Id == id, cancellationToken);
    }

    public async Task AddAsync(Blogpost item, CancellationToken cancellationToken = default)
    {
        dbContext.Blogposts.Add(item);
        await dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task UpdateAsync(Blogpost item, CancellationToken cancellationToken)
    {
        dbContext.Blogposts.Update(item);
        await dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task DeleteAsync(Blogpost item, CancellationToken cancellationToken)
    {
        dbContext.Blogposts.Remove(item);
        await dbContext.SaveChangesAsync(cancellationToken);
    }
}
