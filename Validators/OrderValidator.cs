using FluentValidation;
using OnlineShop.Models;
using OnlineShop.Models.Dtos.Orders;
namespace OnlineShop.Validators.OrderValidator;

public class OrderValidator : AbstractValidator<CreateOrderRequest>
{
    public OrderValidator()
    {
        RuleFor(x => x.Items)
            .NotEmpty()
            .WithMessage("Заказ должен содеражить хотя бы один товар");
        
        RuleForEach(X => X.Items).ChildRules(item =>
        {
            item.RuleFor(i => i.ProductId).GreaterThan(0);
            item.RuleFor(i => i.Quantity).GreaterThan(0);
        });
    }
}