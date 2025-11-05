using Blog.Interfaces;
using Blog.Services;
using Shared.Models.Blog;

namespace Blog;

public class BlogModuleManager : IBlogModuleManager
{
    private readonly BlogService _blogService;

    public BlogModuleManager(BlogService blogService)
    {
        _blogService = blogService;
    }

    public async Task<IEnumerable<Post>> GetPublishedPostsAsync()
        => await _blogService.GetPublishedPostsAsync();

    public async Task<IEnumerable<Category>> GetCategoriesAsync()
        => await _blogService.GetCategoriesAsync();

    public async Task<IEnumerable<Post>> GetPostsAsync(string status, string category = null)
        => await _blogService.GetPostsAsync(status, category);

    public async Task<IEnumerable<CategoryTranslation>> GetCategoryTranslationsAsync(string language, string categoryIds)
        => await _blogService.GetCategoryTranslationsAsync(language, categoryIds);

    public async Task<IEnumerable<PostTranslation>> GetPostTranslationsAsync(string language, string postIds)
        => await _blogService.GetPostTranslationsAsync(language, postIds);

    public async Task<Post> GetPostBySlugAsync(string slug)
        => await _blogService.GetPostBySlugAsync(slug);

    public async Task<PostTranslation> GetPostTranslationAsync(Guid postId, string language)
        => await _blogService.GetPostTranslationAsync(postId, language);
}
