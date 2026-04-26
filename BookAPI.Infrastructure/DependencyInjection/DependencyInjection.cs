using BookAPI.Domain.IRepositories;
using BookAPI.Domain.Providers;
using BookAPI.Infrastructure.Caching;
using BookAPI.Infrastructure.Persistence;
using BookAPI.Infrastructure.Providers;
using BookAPI.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace BookAPI.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("DefaultConnection") ?? "Data Source=bookapi.db";

        services.AddDbContext<AppDbContext>(options => options.UseSqlite(connectionString));
        services.AddMemoryCache();
        services.AddScoped<BookRepository>();
        services.Configure<CacheOptions>(configuration.GetSection("Cache"));
        services.AddScoped<IBookRepository>(provider =>
        {
            var bookRepository = provider.GetRequiredService<BookRepository>();
            var memoryCache = provider.GetRequiredService<IMemoryCache>();
            var cacheOptions = provider.GetRequiredService<IOptions<CacheOptions>>();

            return new CachedBookRepository(bookRepository, memoryCache, cacheOptions);
        });

        services.AddSingleton<IDateTimeProvider, DateTimeProvider>();

        return services;
    }
}