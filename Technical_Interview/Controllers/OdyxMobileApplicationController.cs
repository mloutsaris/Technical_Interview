using Microsoft.AspNetCore.Mvc;
using System.Text.Json.Serialization;
using System.Text.Json;
using Technical_Interview.Mediators;

namespace Technical_Interview.Controllers;

[ApiController]
[Route("[controller]")]
public class OdyxMobileApplicationController : ControllerBase
{
    private readonly OdyxMobileApplicationMediator _mobileAppMediator;

    public OdyxMobileApplicationController(OdyxMobileApplicationMediator mobileAppMediator)
    {
        _mobileAppMediator = mobileAppMediator;
    }

    [HttpGet("GetPublishedPosts")]
    public async Task<IActionResult> GetPublishedPosts()
    {
        var result = await _mobileAppMediator.GetPublishedPosts();

        if (result.Success)
        {
            var options = new JsonSerializerOptions
            {
                ReferenceHandler = ReferenceHandler.Preserve,
                WriteIndented = true
            };

            var json = JsonSerializer.Serialize(result.Data, options);
            return Content(json, "application/json");
        }

        return StatusCode(result.StatusCode, new { message = result.Message, errorCode = result.ErrorCode });
    }

    [HttpGet("GetCategories")]
    public async Task<IActionResult> GetCategories()
    {
        var result = await _mobileAppMediator.GetCategories();

        if (result.Success)
            return Ok(result.Data);

        return StatusCode(result.StatusCode, new { message = result.Message, errorCode = result.ErrorCode });
    }

    [HttpGet("GetCategoryTranslations")]
    public async Task<IActionResult> GetCategoryTranslations([FromQuery] string language, [FromQuery] string categoryIds)
    {
        var result = await _mobileAppMediator.GetCategoryTranslations(language, categoryIds);

        if (result.Success)
        {
            var options = new JsonSerializerOptions
            {
                ReferenceHandler = ReferenceHandler.Preserve,
                WriteIndented = true
            };

            var json = JsonSerializer.Serialize(result.Data, options);
            return Content(json, "application/json");
        }

        return StatusCode(result.StatusCode, new { message = result.Message, errorCode = result.ErrorCode });
    }

    [HttpGet("GetPostTranslations")]
    public async Task<IActionResult> GetPostTranslations([FromQuery] string language, [FromQuery] string postIdsString)
    {
        var result = await _mobileAppMediator.GetPostTranslations(language, postIdsString);

        if (result.Success)
        {
            var options = new JsonSerializerOptions
            {
                ReferenceHandler = ReferenceHandler.Preserve,
                WriteIndented = true
            };

            var json = JsonSerializer.Serialize(result.Data, options);
            return Content(json, "application/json");
        }

        return StatusCode(result.StatusCode, new { message = result.Message, errorCode = result.ErrorCode });
    }

    [HttpGet("GetPostBySlug")]
    public async Task<IActionResult> GetPostBySlug([FromQuery] string slug)
    {
        var result = await _mobileAppMediator.GetPostBySlug(slug);

        if (result.Success)
        {
            var json = JsonSerializer.Serialize(result.Data, new JsonSerializerOptions
            {
                ReferenceHandler = ReferenceHandler.Preserve,
                WriteIndented = true
            });

            return Content(json, "application/json");
        }

        return StatusCode(result.StatusCode, new { message = result.Message, errorCode = result.ErrorCode });
    }

    [HttpGet("GetPostTranslation")]
    public async Task<IActionResult> GetPostTranslation([FromQuery] Guid postId, [FromQuery] string language)
    {
        var result = await _mobileAppMediator.GetPostTranslation(postId, language);

        if (result.Success)
        {
            var json = JsonSerializer.Serialize(result.Data, new JsonSerializerOptions
            {
                ReferenceHandler = ReferenceHandler.Preserve,
                WriteIndented = true
            });

            return Content(json, "application/json");
        }

        return StatusCode(result.StatusCode, new { message = result.Message, errorCode = result.ErrorCode });
    }
}
