using System.ComponentModel.DataAnnotations;

namespace BaiKT3.Api.Models;

public sealed class CreatePostRequest
{
    [Required]
    public string Message { get; set; } = string.Empty;

    public string? Link { get; set; }
}
