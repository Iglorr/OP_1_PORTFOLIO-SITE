using System.ComponentModel.DataAnnotations;

namespace CoreApi.Features.Auth.Login;

public sealed record class LoginRequest
{
    [Required, EmailAddress]
    public string Email { get; set; } = string.Empty;
    [Required]
    public string Password { get; set; } = string.Empty;
}
