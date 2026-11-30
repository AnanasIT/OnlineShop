using FluentValidation;
using Microsoft.AspNetCore.Identity.Data;
using OnlineShop.Models.Dtos.Auth;
using OnlineShop.Models.Dtos;


namespace OnlineShop.Validators.AuthValidator;

public class RegisterRequestValidator : AbstractValidator<Models.Dtos.Auth.RegisterRequest>
{
    public RegisterRequestValidator()
    {
        RuleFor(X => X.UserName)
            .NotEmpty()
            .Length(3, 32)
            .Matches("^[a-zA-Z0-9_.-]+$")
                .WithMessage("Username: только латиница, цифры, _ . -");
        
        RuleFor(x => x.Password)
            .NotEmpty()
            .MinimumLength(6)
            .MaximumLength(100);
        
        RuleFor(x => x.Email)
            .NotEmpty()
            .EmailAddress()
            .MaximumLength(256);
        

        RuleFor(x => x.FirstName).NotEmpty().MaximumLength(100);
        RuleFor(x => x.SurName).NotEmpty().MaximumLength(100);
        RuleFor(x => x.MiddleName).NotEmpty().MaximumLength(100);
    }
}



public class LoginRequestValidator : AbstractValidator<Models.Dtos.Auth.LoginRequest>
{
    public LoginRequestValidator()
    {    
        RuleFor(x => x.UserName).NotEmpty();
        RuleFor(x => x.Password).NotEmpty();
    }
}