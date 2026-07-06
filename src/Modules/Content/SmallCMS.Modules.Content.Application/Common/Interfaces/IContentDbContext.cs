using Microsoft.EntityFrameworkCore;
using SmallCMS.Modules.Content.Domain.Pages;

namespace SmallCMS.Modules.Content.Application.Common.Interfaces;

public interface IContentDbContext
{
    DbSet<Page> Pages { get; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
