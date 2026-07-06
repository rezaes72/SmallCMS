using Microsoft.EntityFrameworkCore;
using SmallCMS.Modules.Content.Application.Common.Interfaces;
using SmallCMS.Modules.Content.Domain.Pages;

namespace SmallCMS.Modules.Content.Infrastructure.Persistence;

public sealed class ContentDbContext(DbContextOptions<ContentDbContext> options)
    : DbContext(options), IContentDbContext
{
    public DbSet<Page> Pages => Set<Page>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(ContentDbContext).Assembly);
        base.OnModelCreating(modelBuilder);
    }
}
