using CoreApi.Domain;
using CoreApi.Features.Blogposts;

namespace OP_1_PORTFOLIO_SITE.UnitTests.Fakes;

public class FakeBlogpostRepository : IBlogpostRepository
{
    public List<Blogpost> Items { get; } = new();
    public int AddCount { get; private set; }
    public int UpdateCount { get; private set; }
    public int DeleteCount { get; private set; }

    public Task<List<Blogpost>> GetAllAsync(CancellationToken cancellationToken)
    {
        return Task.FromResult(Items.ToList());
    }

    public Task<Blogpost?> GetByIdAsync(int id, CancellationToken cancellationToken)
    {
        return Task.FromResult(Items.FirstOrDefault(item => item.Id == id));
    }

    public Task AddAsync(Blogpost item, CancellationToken cancellationToken = default)
    {
        item.Id = Items.Count == 0 ? 1 : Items.Max(existing => existing.Id) + 1;
        Items.Add(item);
        AddCount++;
        return Task.CompletedTask;
    }

    public Task UpdateAsync(Blogpost item, CancellationToken cancellationToken)
    {
        UpdateCount++;
        return Task.CompletedTask;
    }

    public Task DeleteAsync(Blogpost item, CancellationToken cancellationToken)
    {
        Items.Remove(item);
        DeleteCount++;
        return Task.CompletedTask;
    }
}
