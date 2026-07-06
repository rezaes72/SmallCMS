using MediatR;
using SmallCMS.Modules.Content.Application.Common.Interfaces;
using SmallCMS.Modules.Content.Domain.Pages;

namespace SmallCMS.Modules.Content.Application.Features.Pages.CreatePage;

public sealed class CreatePageCommandHandler(IContentDbContext dbContext)
    : IRequestHandler<CreatePageCommand, Guid>
{
    public async Task<Guid> Handle(CreatePageCommand request, CancellationToken cancellationToken)
    {
        var page = Page.Create(request.Title, request.Slug, request.Body);

        if (request.PublishImmediately)
            page.Publish();

        dbContext.Pages.Add(page);
        await dbContext.SaveChangesAsync(cancellationToken);

        return page.Id;
    }
}
