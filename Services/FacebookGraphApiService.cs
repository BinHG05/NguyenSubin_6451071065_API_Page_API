using System.Text.Json;
using System.Text.Json.Nodes;
using BaiKT3.Api.Models;
using BaiKT3.Api.Options;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.Extensions.Options;

namespace BaiKT3.Api.Services;

public sealed class FacebookGraphApiService
{
    private readonly HttpClient _httpClient;
    private readonly FacebookGraphApiOptions _options;

    public FacebookGraphApiService(
        HttpClient httpClient,
        IOptions<FacebookGraphApiOptions> options)
    {
        _httpClient = httpClient;
        _options = options.Value;
    }

    public Task<JsonNode?> GetPageAsync(string pageId, CancellationToken cancellationToken)
    {
        var fields =
            "id,name,about,category,fan_count,followers_count,link,picture{url}";

        return GetAsync(pageId, new Dictionary<string, string?>
        {
            ["fields"] = fields
        }, cancellationToken);
    }

    public Task<JsonNode?> GetPostsAsync(string pageId, CancellationToken cancellationToken)
    {
        var fields =
            "id,message,created_time,permalink_url,full_picture,shares,comments.limit(0).summary(true),likes.limit(0).summary(true)";

        return GetAsync($"{pageId}/posts", new Dictionary<string, string?>
        {
            ["fields"] = fields
        }, cancellationToken);
    }

    public Task<JsonNode?> CreatePostAsync(
        string pageId,
        CreatePostRequest request,
        CancellationToken cancellationToken)
    {
        var formData = new Dictionary<string, string?>
        {
            ["message"] = request.Message,
            ["link"] = request.Link
        };

        return PostAsync($"{pageId}/feed", formData, cancellationToken);
    }

    public Task<JsonNode?> DeletePostAsync(string postId, CancellationToken cancellationToken)
    {
        return DeleteAsync(postId, cancellationToken);
    }

    public Task<JsonNode?> GetCommentsAsync(string postId, CancellationToken cancellationToken)
    {
        var fields = "id,message,created_time,from,like_count";

        return GetAsync($"{postId}/comments", new Dictionary<string, string?>
        {
            ["fields"] = fields
        }, cancellationToken);
    }

    public Task<JsonNode?> GetLikesAsync(string postId, CancellationToken cancellationToken)
    {
        return GetAsync($"{postId}/likes", new Dictionary<string, string?>
        {
            ["summary"] = "true"
        }, cancellationToken);
    }

    public Task<JsonNode?> GetInsightsAsync(
        string pageId,
        string? metrics,
        CancellationToken cancellationToken)
    {
        var metricList = string.IsNullOrWhiteSpace(metrics)
            ? _options.DefaultInsightMetrics
            : metrics;

        return GetAsync($"{pageId}/insights", new Dictionary<string, string?>
        {
            ["metric"] = metricList
        }, cancellationToken);
    }

    private Task<JsonNode?> GetAsync(
        string path,
        IDictionary<string, string?> query,
        CancellationToken cancellationToken)
    {
        var url = BuildUrl(path, query);
        return SendAsync(() => new HttpRequestMessage(HttpMethod.Get, url), cancellationToken);
    }

    private Task<JsonNode?> PostAsync(
        string path,
        IDictionary<string, string?> formData,
        CancellationToken cancellationToken)
    {
        var url = BuildUrl(path);
        return SendAsync(() =>
        {
            var request = new HttpRequestMessage(HttpMethod.Post, url)
            {
                Content = new FormUrlEncodedContent(
                    formData
                        .Where(item => !string.IsNullOrWhiteSpace(item.Value))
                        .ToDictionary(item => item.Key, item => item.Value!))
            };

            return request;
        }, cancellationToken);
    }

    private Task<JsonNode?> DeleteAsync(string path, CancellationToken cancellationToken)
    {
        var url = BuildUrl(path);
        return SendAsync(() => new HttpRequestMessage(HttpMethod.Delete, url), cancellationToken);
    }

    private async Task<JsonNode?> SendAsync(
        Func<HttpRequestMessage> requestFactory,
        CancellationToken cancellationToken)
    {
        using var request = requestFactory();
        using var response = await _httpClient.SendAsync(request, cancellationToken);
        var responseBody = await response.Content.ReadAsStringAsync(cancellationToken);

        if (!response.IsSuccessStatusCode)
        {
            throw new FacebookApiException(
                "Facebook Graph API request failed.",
                (int)response.StatusCode,
                responseBody);
        }

        if (string.IsNullOrWhiteSpace(responseBody))
        {
            return null;
        }

        return JsonNode.Parse(responseBody);
    }

    private string BuildUrl(string path, IDictionary<string, string?>? query = null)
    {
        EnsureTokenConfigured();

        var trimmedPath = path.TrimStart('/');
        var basePath = $"{_options.BaseUrl.TrimEnd('/')}/{_options.Version}/{trimmedPath}";

        var queryValues = new Dictionary<string, string?>(StringComparer.OrdinalIgnoreCase)
        {
            ["access_token"] = _options.PageAccessToken
        };

        if (query is not null)
        {
            foreach (var entry in query)
            {
                queryValues[entry.Key] = entry.Value;
            }
        }

        return QueryHelpers.AddQueryString(basePath, queryValues);
    }

    private void EnsureTokenConfigured()
    {
        if (string.IsNullOrWhiteSpace(_options.PageAccessToken))
        {
            throw new InvalidOperationException(
                "Facebook Page Access Token is missing. Update FacebookGraphApi:PageAccessToken in appsettings.json.");
        }
    }
}
