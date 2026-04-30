using MechanicShop.Contracts.Common;
using MechanicShop.Domain.Common.Results;

namespace MechanicShop.Domain.Identity;

public static class RefreshTokenErrors
{
    public static readonly Error IdRequired =
        Error.Validation(LocalizationKeys.RefreshToken.IdRequired, "Refresh token ID is required.");

    public static readonly Error TokenRequired =
        Error.Validation(LocalizationKeys.RefreshToken.TokenRequired, "Token value is required.");

    public static readonly Error UserIdRequired =
        Error.Validation(LocalizationKeys.RefreshToken.UserIdRequired, "User ID is required.");

    public static readonly Error ExpiryInvalid =
        Error.Validation(LocalizationKeys.RefreshToken.ExpiryInvalid, "Expiry must be in the future.");
}