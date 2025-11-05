using Shared.Models.Blog;

namespace Blog.Interfaces;

public interface IBlogModuleManager
{
    Task<IEnumerable<Post>> GetPublishedPostsAsync();
    Task<IEnumerable<Category>> GetCategoriesAsync();
    Task<IEnumerable<Post>> GetPostsAsync(string status, string category = null);
    Task<IEnumerable<CategoryTranslation>> GetCategoryTranslationsAsync(string language, string categoryIds);
    Task<IEnumerable<PostTranslation>> GetPostTranslationsAsync(string language, string postIds);
    Task<Post> GetPostBySlugAsync(string slug);
    Task<PostTranslation> GetPostTranslationAsync(Guid postId, string language);
}
