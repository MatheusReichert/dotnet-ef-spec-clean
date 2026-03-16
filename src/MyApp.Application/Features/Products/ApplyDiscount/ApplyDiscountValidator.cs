using FluentValidation;

namespace MyApp.Application.Features.Products.ApplyDiscount;

public class ApplyDiscountValidator : AbstractValidator<ApplyDiscountCommand>
{
    public ApplyDiscountValidator()
    {
        RuleFor(x => x.ProductId).NotEmpty();
        RuleFor(x => x.Percentual).InclusiveBetween(0.01m, 100m);
    }
}
