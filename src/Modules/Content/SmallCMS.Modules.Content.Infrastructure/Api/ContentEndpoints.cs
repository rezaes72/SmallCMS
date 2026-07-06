using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using SmallCMS.Modules.Content.Application.Features.Pages.CreatePage;
using SmallCMS.Modules.Content.Application.Features.Pages.GetPages;

namespace SmallCMS.Modules.Content.Infrastructure.Api;

public static class ContentEndpoints
{
    public static IEndpointRouteBuilder MapContentEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/content/pages")
            .WithTags("Content - Pages");

        group.MapGet("/", async (ISender sender, CancellationToken cancellationToken) =>
        {
            var pages = await sender.Send(new GetPagesQuery(), cancellationToken);
            return Results.Ok(pages);
        })
        .WithName("GetPages");

        group.MapPost("/", async (CreatePageRequest request, ISender sender, CancellationToken cancellationToken) =>
        {
            var pageId = await sender.Send(
                new CreatePageCommand(request.Title, request.Slug, request.Body, request.PublishImmediately),
                cancellationToken);

            return Results.Created($"/api/content/pages/{pageId}", new { id = pageId });
        })
        .WithName("CreatePage");

        return app;
    }

    private sealed record CreatePageRequest(
        string Title,
        string Slug,
        string Body,
        bool PublishImmediately = false);
}
