using Microsoft.EntityFrameworkCore;
using Shared.DataAccess.Interfaces;
using Shared.Models.Blog;

namespace Shared.DataAccess.DbContexts;

public partial class TechnicalInterviewDbContext : DbContext, IDbContext_Blog
{
    public TechnicalInterviewDbContext(DbContextOptions<TechnicalInterviewDbContext> options) : base(options)
    {
    }

    public DbSet<Category> Categories { get; set; }
    public DbSet<CategoryTranslation> CategoryTranslations { get; set; }
    public DbSet<Post> Posts { get; set; }
    public DbSet<PostCategory> PostCategories { get; set; }
    public DbSet<PostTranslation> PostTranslations { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Category>(entity => {});

        modelBuilder.Entity<CategoryTranslation>(entity => {});

        modelBuilder.Entity<Post>(entity => {});

        modelBuilder.Entity<PostCategory>(entity => {});

        modelBuilder.Entity<PostTranslation>(entity => {});
    }
}
