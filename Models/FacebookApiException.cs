namespace BaiKT3.Api.Models;

public sealed class FacebookApiException : Exception
{
    public FacebookApiException(string message, int statusCode, string? responseBody)
        : base(message)
    {
        StatusCode = statusCode;
        ResponseBody = responseBody;
    }

    public int StatusCode { get; }

    public string? ResponseBody { get; }
}
