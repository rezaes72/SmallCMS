using SmallCMS.SharedKernel;

namespace SmallCMS.Modules.Content.Domain.Pages;

public sealed class Page : AggregateRoot
{
    public string Title { get; private set; } = string.Empty;
    public string Slug { get; private set; } = string.Empty;
    public string Body { get; private set; } = string.Empty;
    public PageStatus Status { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime? PublishedAt { get; private set; }

    private Page(Guid id, string title, string slug, string body) : base(id)
    {
        Title = title;
        Slug = slug;
        Body = body;
        Status = PageStatus.Draft;
        CreatedAt = DateTime.UtcNow;
    }

    public static Page Create(string title, string slug, string body)
    {
        if (string.IsNullOrWhiteSpace(title))
            throw new ArgumentException("Title is required.", nameof(title));

        if (string.IsNullOrWhiteSpace(slug))
            throw new ArgumentException("Slug is required.", nameof(slug));

        return new Page(Guid.NewGuid(), title.Trim(), slug.Trim().ToLowerInvariant(), body);
    }

    public void Publish()
    {
        if (Status == PageStatus.Published)
            return;

        Status = PageStatus.Published;
        PublishedAt = DateTime.UtcNow;
    }
}
