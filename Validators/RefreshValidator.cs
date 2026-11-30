using FluentValidation;
using Microsoft.AspNetCore.Identity.Data;

namespace OnlineShop.Validators.RefreshValidator;

public class RefreshRequestValidator : AbstractValidator<RefreshRequest>
{
    public RefreshRequestValidator()
    {
        RuleFor(x => x.RefreshToken).NotEmpty();
    }
}