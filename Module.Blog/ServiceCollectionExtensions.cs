using Blog.Interfaces;
using Blog.Services;
using Microsoft.Extensions.DependencyInjection;

namespace Blog;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddBlogModule(this IServiceCollection services)
    {
        services.AddScoped<IBlogModuleManager, BlogModuleManager>();

        services.AddScoped<BlogService>();

        return services;
    }
}
