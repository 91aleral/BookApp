using BookAPI.Application.Interfaces;
using BookAPI.Application.Services;
using Microsoft.Extensions.DependencyInjection;

namespace BookAPI.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<IBookService, BookService>();

        return services;
    }
}