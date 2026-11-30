using FluentValidation;
using Microsoft.EntityFrameworkCore;
using OnlineShop.Models.Dtos;
using OnlineShop.Models.Dtos.Categories;

namespace OnlineShop.Validators.CategoryValidator;

public class CreateCategoryValidator : AbstractValidator<CreateCategoryRequest>
{
    public CreateCategoryValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty()
            .MaximumLength(100);
        
        RuleFor(x => x.Slug)
            .NotEmpty()
            .MaximumLength(100)
            .Matches("^[a-z0-9-]+$")
                .WithMessage("Slug: только строчная латиница, цифры и дефис");

        RuleFor(x => x.ParrentId)
            .GreaterThan(0)
            .When(x => x.ParrentId is not null);
    }
}


public class UpdateCategoryValidator : AbstractValidator<UpdateCategoryRequest>
{
    public UpdateCategoryValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty()
            .MaximumLength(100);
        
        RuleFor(x => x.Slug)
            .NotEmpty()
            .MaximumLength(100)
            .Matches("^[a-z0-9-]+$")
                .WithMessage("Slug: только строчная латиница, цифры и дефис");

        RuleFor(x => x.ParrentId)
            .GreaterThan(0)
            .When(x => x.ParrentId is not null);
    }
}