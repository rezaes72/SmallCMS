using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using SmallCMS.Modules.Content.Application;
using SmallCMS.Modules.Content.Application.Common.Interfaces;
using SmallCMS.Modules.Content.Infrastructure.Persistence;

namespace SmallCMS.Modules.Content.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddContentModule(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddContentApplication();

        var connectionString = configuration.GetConnectionString("ContentDb")
            ?? "Data Source=content.db";

        services.AddDbContext<ContentDbContext>(options =>
            options.UseSqlite(connectionString));

        services.AddScoped<IContentDbContext>(provider =>
            provider.GetRequiredService<ContentDbContext>());

        return services;
    }

    public static async Task InitializeContentModuleAsync(this IServiceProvider services)
    {
        await using var scope = services.CreateAsyncScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<ContentDbContext>();
        await dbContext.Database.EnsureCreatedAsync();
    }
}
