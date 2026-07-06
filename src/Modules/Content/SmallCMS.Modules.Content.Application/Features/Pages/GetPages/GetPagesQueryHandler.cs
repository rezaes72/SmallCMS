using MediatR;
using Microsoft.EntityFrameworkCore;
using SmallCMS.Modules.Content.Application.Common.Interfaces;

namespace SmallCMS.Modules.Content.Application.Features.Pages.GetPages;

public sealed class GetPagesQueryHandler(IContentDbContext dbContext)
    : IRequestHandler<GetPagesQuery, IReadOnlyList<PageListItemDto>>
{
    public async Task<IReadOnlyList<PageListItemDto>> Handle(
        GetPagesQuery request,
        CancellationToken cancellationToken)
    {
        return await dbContext.Pages
            .AsNoTracking()
            .OrderByDescending(page => page.CreatedAt)
            .Select(page => new PageListItemDto(
                page.Id,
                page.Title,
                page.Slug,
                page.Status.ToString(),
                page.CreatedAt,
                page.PublishedAt))
            .ToListAsync(cancellationToken);
    }
}
