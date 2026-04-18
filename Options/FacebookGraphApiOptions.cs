namespace BaiKT3.Api.Options;

public sealed class FacebookGraphApiOptions
{
    public const string SectionName = "FacebookGraphApi";

    public string BaseUrl { get; set; } = "https://graph.facebook.com";

    public string Version { get; set; } = "v24.0";

    public string PageAccessToken { get; set; } = string.Empty;

    public string DefaultInsightMetrics { get; set; }
        = "page_impressions,page_engaged_users,page_post_engagements,page_follows";
}
