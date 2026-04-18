using BaiKT3.Api.Models;
using BaiKT3.Api.Services;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json.Nodes;

namespace BaiKT3.Api.Controllers;

[ApiController]
[Route("api/page")]
public sealed class PageController : ControllerBase
{
    private readonly FacebookGraphApiService _facebookGraphApiService;

    public PageController(FacebookGraphApiService facebookGraphApiService)
    {
        _facebookGraphApiService = facebookGraphApiService;
    }

    [HttpGet("{pageId}")]
    public async Task<IActionResult> GetPage(string pageId, CancellationToken cancellationToken)
    {
        return await ExecuteAsync(
            () => _facebookGraphApiService.GetPageAsync(pageId, cancellationToken));
    }

    [HttpGet("{pageId}/posts")]
    public async Task<IActionResult> GetPosts(string pageId, CancellationToken cancellationToken)
    {
        return await ExecuteAsync(
            () => _facebookGraphApiService.GetPostsAsync(pageId, cancellationToken));
    }

    [HttpPost("{pageId}/posts")]
    public async Task<IActionResult> CreatePost(
        string pageId,
        [FromBody] CreatePostRequest request,
        CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return ValidationProblem(ModelState);
        }

        return await ExecuteAsync(
            () => _facebookGraphApiService.CreatePostAsync(pageId, request, cancellationToken));
    }

    [HttpDelete("post/{postId}")]
    public async Task<IActionResult> DeletePost(string postId, CancellationToken cancellationToken)
    {
        return await ExecuteAsync(
            () => _facebookGraphApiService.DeletePostAsync(postId, cancellationToken));
    }

    [HttpGet("post/{postId}/comments")]
    public async Task<IActionResult> GetComments(string postId, CancellationToken cancellationToken)
    {
        return await ExecuteAsync(
            () => _facebookGraphApiService.GetCommentsAsync(postId, cancellationToken));
    }

    [HttpGet("post/{postId}/likes")]
    public async Task<IActionResult> GetLikes(string postId, CancellationToken cancellationToken)
    {
        return await ExecuteAsync(
            () => _facebookGraphApiService.GetLikesAsync(postId, cancellationToken));
    }

    [HttpGet("{pageId}/insights")]
    public async Task<IActionResult> GetInsights(
        string pageId,
        [FromQuery] string? metrics,
        CancellationToken cancellationToken)
    {
        return await ExecuteAsync(
            () => _facebookGraphApiService.GetInsightsAsync(pageId, metrics, cancellationToken));
    }

    private async Task<IActionResult> ExecuteAsync(Func<Task<JsonNode?>> action)
    {
        try
        {
            var result = await action();
            return Ok(result);
        }
        catch (InvalidOperationException exception)
        {
            return BadRequest(new
            {
                error = exception.Message
            });
        }
        catch (FacebookApiException exception)
        {
            return StatusCode(exception.StatusCode, new
            {
                error = exception.Message,
                facebookResponse = exception.ResponseBody
            });
        }
    }
}
