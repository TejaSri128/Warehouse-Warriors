using System.ComponentModel.DataAnnotations;

namespace RetailOrdering.Api.DTOs.Auth;

public class LoginRequestDto
{
    /// <summary>
    /// Registered email address.
    /// </summary>
    [Required]
    [EmailAddress]
    [MaxLength(200)]
    public string Email { get; set; } = string.Empty;

    /// <summary>
    /// User password.
    /// </summary>
    [Required]
    [MinLength(8)]
    [MaxLength(100)]
    public string Password { get; set; } = string.Empty;
}
