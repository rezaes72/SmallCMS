using MediatR;

namespace SmallCMS.Modules.Content.Application.Features.Pages.CreatePage;

public sealed record CreatePageCommand(
    string Title,
    string Slug,
    string Body,
    bool PublishImmediately = false) : IRequest<Guid>;
