using Blog.Interfaces;
using Shared.Models.Blog;
using Shared.Models;

namespace Technical_Interview.Mediators;

public class OdyxMobileApplicationMediator
{
    private readonly IBlogModuleManager _blogModuleManager;
    private readonly ILogger<OdyxMobileApplicationMediator> _logger;

    public OdyxMobileApplicationMediator(IBlogModuleManager blogModuleManager, ILogger<OdyxMobileApplicationMediator> logger)
    {
        _logger = logger;
        _blogModuleManager = blogModuleManager;
    }

    public async Task<ServiceResult<IEnumerable<Post>>> GetPosts(string status = "Published", string category = null)
    {
        try
        {
            var result = await _blogModuleManager.GetPostsAsync(status, category);
            return ServiceResult<IEnumerable<Post>>.SuccessResult(result);
        }
        catch (Exception ex)
        {
            return ServiceResult<IEnumerable<Post>>.FailureResult("Failed to retrieve posts", exception: ex, statusCode: 500);
        }
    }

    public async Task<ServiceResult<IEnumerable<Post>>> GetPublishedPosts()
    {
        try
        {
            var result = await _blogModuleManager.GetPublishedPostsAsync();
            return ServiceResult<IEnumerable<Post>>.SuccessResult(result);
        }
        catch (Exception ex)
        {
            return ServiceResult<IEnumerable<Post>>.FailureResult("Failed to retrieve published posts", exception: ex, statusCode: 500);
        }
    }

    public async Task<ServiceResult<IEnumerable<Category>>> GetCategories()
    {
        try
        {
            var result = await _blogModuleManager.GetCategoriesAsync();
            return ServiceResult<IEnumerable<Category>>.SuccessResult(result);
        }
        catch (Exception ex)
        {
            return ServiceResult<IEnumerable<Category>>.FailureResult("Failed to retrieve categories", exception: ex, statusCode: 500);
        }
    }

    public async Task<ServiceResult<IEnumerable<CategoryTranslation>>> GetCategoryTranslations(string language, string categoryIds)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(language) || string.IsNullOrWhiteSpace(categoryIds))
            {
                return ServiceResult<IEnumerable<CategoryTranslation>>.FailureResult("Please provide both language and categoryIds.", statusCode: 400);
            }

            var result = await _blogModuleManager.GetCategoryTranslationsAsync(language, categoryIds);

            if (!result.Any())
            {
                return ServiceResult<IEnumerable<CategoryTranslation>>.FailureResult("No valid category IDs provided.", statusCode: 400);
            }

            return ServiceResult<IEnumerable<CategoryTranslation>>.SuccessResult(result);
        }
        catch (Exception ex)
        {
            return ServiceResult<IEnumerable<CategoryTranslation>>.FailureResult("Failed to retrieve category translations", exception: ex, statusCode: 500);
        }
    }

    public async Task<ServiceResult<IEnumerable<PostTranslation>>> GetPostTranslations(string language, string postIds)
    {
        try
        {
            var result = await _blogModuleManager.GetPostTranslationsAsync(language, postIds);
            return ServiceResult<IEnumerable<PostTranslation>>.SuccessResult(result);
        }
        catch (Exception ex)
        {
            return ServiceResult<IEnumerable<PostTranslation>>.FailureResult("Failed to retrieve post translations", exception: ex, statusCode: 500);
        }
    }

    public async Task<ServiceResult<Post>> GetPostBySlug(string slug)
    {
        try
        {
            var result = await _blogModuleManager.GetPostBySlugAsync(slug);

            if (result == null)
            {
                return ServiceResult<Post>.FailureResult("Post not found", statusCode: 404);
            }

            return ServiceResult<Post>.SuccessResult(result);
        }
        catch (Exception ex)
        {
            return ServiceResult<Post>.FailureResult("Failed to retrieve post", exception: ex, statusCode: 500);
        }
    }

    public async Task<ServiceResult<PostTranslation>> GetPostTranslation(Guid postId, string language)
    {
        try
        {
            var result = await _blogModuleManager.GetPostTranslationAsync(postId, language);

            if (result == null)
            {
                return ServiceResult<PostTranslation>.FailureResult("Post translation not found", statusCode: 404);
            }

            return ServiceResult<PostTranslation>.SuccessResult(result);
        }
        catch (Exception ex)
        {
            return ServiceResult<PostTranslation>.FailureResult("Failed to retrieve post translation", exception: ex, statusCode: 500);
        }
    }
}
