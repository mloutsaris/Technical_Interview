using Microsoft.EntityFrameworkCore;
using Shared.Models.Blog;

namespace Shared.DataAccess.Interfaces;

public interface IDbContext_Blog
{
    public DbSet<Category> Categories { get; set; }

    public DbSet<CategoryTranslation> CategoryTranslations { get; set; }

    public DbSet<Post> Posts { get; set; }

    public DbSet<PostCategory> PostCategories { get; set; }

    public DbSet<PostTranslation> PostTranslations { get; set; }

    public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
