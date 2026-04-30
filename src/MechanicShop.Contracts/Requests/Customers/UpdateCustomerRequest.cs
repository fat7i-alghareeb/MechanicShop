using System.ComponentModel.DataAnnotations;
using MechanicShop.Contracts.Common;

namespace MechanicShop.Contracts.Requests.Customers;

public class UpdateCustomerRequest
{
    [Required(ErrorMessage = LocalizationKeys.Validation.EnglishNameRequired)]
    public string NameEn { get; set; } = string.Empty;

    [Required(ErrorMessage = LocalizationKeys.Validation.ArabicNameRequired)]
    public string NameAr { get; set; } = string.Empty;

    [Required(ErrorMessage = LocalizationKeys.Validation.PhoneNumberRequired)]
    [RegularExpression(@"^\+?\d{7,15}$", ErrorMessage = LocalizationKeys.Validation.PhoneNumberFormat)]
    public string PhoneNumber { get; set; } = string.Empty;

    [Required(ErrorMessage = LocalizationKeys.Validation.EmailRequired)]
    [EmailAddress(ErrorMessage = LocalizationKeys.Validation.EmailInvalid)]
    public string Email { get; set; } = string.Empty;

    [ValidateComplexType]
    [MinLength(1, ErrorMessage = LocalizationKeys.Validation.AtLeastOneVehicle)]
    public List<UpdateVehicleRequest> Vehicles { get; set; } = [];
}