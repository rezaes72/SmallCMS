using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SmallCMS.Modules.Content.Domain.Pages;

namespace SmallCMS.Modules.Content.Infrastructure.Persistence.Configurations;

public sealed class PageConfiguration : IEntityTypeConfiguration<Page>
{
    public void Configure(EntityTypeBuilder<Page> builder)
    {
        builder.ToTable("Pages");

        builder.HasKey(page => page.Id);

        builder.Property(page => page.Title)
            .HasMaxLength(200)
            .IsRequired();

        builder.Property(page => page.Slug)
            .HasMaxLength(200)
            .IsRequired();

        builder.HasIndex(page => page.Slug)
            .IsUnique();

        builder.Property(page => page.Body)
            .IsRequired();

        builder.Property(page => page.Status)
            .HasConversion<string>()
            .HasMaxLength(20)
            .IsRequired();

        builder.Property(page => page.CreatedAt)
            .IsRequired();

        builder.Property(page => page.PublishedAt);
    }
}
