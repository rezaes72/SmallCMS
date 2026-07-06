using MediatR;

namespace SmallCMS.Modules.Content.Application.Features.Pages.GetPages;

public sealed record GetPagesQuery : IRequest<IReadOnlyList<PageListItemDto>>;

public sealed record PageListItemDto(
    Guid Id,
    string Title,
    string Slug,
    string Status,
    DateTime CreatedAt,
    DateTime? PublishedAt);
