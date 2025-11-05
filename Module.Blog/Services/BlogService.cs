using Microsoft.EntityFrameworkCore;
using Shared.DataAccess.Interfaces;
using Shared.Models.Blog;

namespace Blog.Services;

public class BlogService
{
    private readonly IDbContext_Blog _context;

    public BlogService(IDbContext_Blog db)
    {
        _context = db;
    }

    public async Task<IEnumerable<Post>> GetPublishedPostsAsync()
        => await _context.Posts
                         .Include(p => p.PostCategories)
                           .ThenInclude(pc => pc.Category)
                         .Where(p => p.Status == "Published")
                         .OrderByDescending(p => p.DateCreated)
                         .ToListAsync();

    public async Task<IEnumerable<Category>> GetCategoriesAsync()
        => await _context.Categories
                         .Where(c =>
                            c.PostCategories
                             .Any(pc => pc.Post.Status == "Published"))
                         .ToListAsync();

    public async Task<IEnumerable<Post>> GetPostsAsync(string status = "Published", string category = null)
    {
        var query = _context.Posts
                        .Include(p => p.PostCategories)
                        .ThenInclude(pc => pc.Category)
                        .Where(p => p.Status == status)
                        .OrderByDescending(p => p.DateCreated)
                        .AsQueryable();

        if (!string.IsNullOrEmpty(category))
        {
            query = query.Where(p => p.PostCategories.Any(pc => pc.Category.Slug == category));
        }

        return await query.ToListAsync();
    }

    public async Task<IEnumerable<CategoryTranslation>> GetCategoryTranslationsAsync(string language, string categoryIds)
    {
        if (string.IsNullOrWhiteSpace(language) || string.IsNullOrWhiteSpace(categoryIds))
        {
            return Enumerable.Empty<CategoryTranslation>();
        }

        var categoryIdList = categoryIds.Split(',', StringSplitOptions.RemoveEmptyEntries)
                                        .Select(s => Guid.TryParse(s, out Guid id) ? id : Guid.Empty)
                                        .Where(id => id != Guid.Empty)
                                        .ToList();

        if (!categoryIdList.Any())
        {
            return Enumerable.Empty<CategoryTranslation>();
        }

        return await _context.CategoryTranslations
            .Where(ct => categoryIdList.Contains(ct.CategoryId.Value) && ct.LanguagesCode == language)
            .ToListAsync();
    }

    public async Task<IEnumerable<PostTranslation>> GetPostTranslationsAsync(string language, string postIds)
    {
        var postIdList = postIds
            .Split(',', StringSplitOptions.RemoveEmptyEntries)
            .Select(id => Guid.TryParse(id, out var guid) ? guid : Guid.Empty)
            .Where(guid => guid != Guid.Empty)
            .ToList();

        if (!postIdList.Any())
        {
            return Enumerable.Empty<PostTranslation>();
        }

        return await _context.PostTranslations
            .Where(pt => postIdList.Contains(pt.PostId!.Value) && pt.LanguagesCode == language)
            .ToListAsync();
    }

    public async Task<Post> GetPostBySlugAsync(string slug)
    {
        var post = await _context.Posts
            .Include(p => p.PostCategories)
                .ThenInclude(pc => pc.Category)
            .FirstOrDefaultAsync(p => p.Slug == slug);

        if (post != null)
        {
            // Increment views
            post.Views = (post.Views ?? 0) + 1;
            await _context.SaveChangesAsync();
        }

        return post;
    }

    public async Task<PostTranslation> GetPostTranslationAsync(Guid postId, string language)
    {
        return await _context.PostTranslations
            .FirstOrDefaultAsync(pt => pt.PostId == postId && pt.LanguagesCode == language);
    }
}
