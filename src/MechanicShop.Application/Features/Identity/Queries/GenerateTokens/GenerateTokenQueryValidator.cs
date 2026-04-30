using FluentValidation;
using MechanicShop.Contracts.Common;

namespace MechanicShop.Application.Features.Identity.Queries.GenerateTokens;

public sealed class GenerateTokenQueryValidator : AbstractValidator<GenerateTokenQuery>
{
    public GenerateTokenQueryValidator()
    {
        RuleFor(request => request.Email)
            .NotEmpty()
            .WithMessage(LocalizationKeys.Validation.EmailRequired);

        RuleFor(request => request.Password)
            .NotEmpty()
            .WithMessage(LocalizationKeys.Validation.PasswordRequired);
    }
}