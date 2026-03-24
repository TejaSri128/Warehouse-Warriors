using System.ComponentModel.DataAnnotations;
using RetailOrdering.Api.Models.Enums;

namespace RetailOrdering.Api.DTOs.Auth;

public class RegisterRequestDto
{
    /// <summary>
    /// User first name.
    /// </summary>
    [Required]
    [StringLength(100, MinimumLength = 2)]
    public string FirstName { get; set; } = string.Empty;

    /// <summary>
    /// User last name.
    /// </summary>
    [Required]
    [StringLength(100, MinimumLength = 2)]
    public string LastName { get; set; } = string.Empty;

    /// <summary>
    /// User email address.
    /// </summary>
    [Required]
    [EmailAddress]
    [MaxLength(200)]
    public string Email { get; set; } = string.Empty;

    /// <summary>
    /// Password must have at least 8 characters, one uppercase letter, one lowercase letter, one number, and one special character.
    /// </summary>
    [Required]
    [MinLength(8)]
    [MaxLength(100)]
    [RegularExpression(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[^A-Za-z\d]).{8,}$", ErrorMessage = "Password must contain uppercase, lowercase, number, and special character.")]
    public string Password { get; set; } = string.Empty;

    /// <summary>
    /// Registration role. Public registration is restricted to Customer.
    /// </summary>
    public UserRole Role { get; set; } = UserRole.Customer;
}
