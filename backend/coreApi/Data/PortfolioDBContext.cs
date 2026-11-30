using CoreApi.Domain;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace CoreApi.Data;

public class PortfolioDBContext : IdentityDbContext<User>
{
    public PortfolioDBContext(DbContextOptions<PortfolioDBContext> options) : base(options)
    {
    }

    public DbSet<Blogpost> Blogposts { get; set; }
    public DbSet<Project> Projects { get; set; }
}
