using System.ComponentModel.DataAnnotations;
using MechanicShop.Contracts.Common;

namespace MechanicShop.Contracts.Requests.WorkOrders;

public class LoginRequest
{
    [Required(ErrorMessage = LocalizationKeys.Validation.EmailRequired)]
    [EmailAddress(ErrorMessage = LocalizationKeys.Validation.EmailInvalid)]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = LocalizationKeys.Validation.PasswordRequired)]
    [StringLength(100, MinimumLength = 6, ErrorMessage = LocalizationKeys.Validation.PasswordMinLength)]
    public string Password { get; set; } = string.Empty;

    public bool RememberMe { get; set; }
}