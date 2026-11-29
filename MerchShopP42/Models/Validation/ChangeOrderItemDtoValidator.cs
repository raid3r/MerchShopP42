using FluentValidation;
using MerchShopP42.Models.DTO;

namespace MerchShopP42.Models.Validation;

public class ChangeOrderItemDtoValidator : AbstractValidator<ChangeOrderItemDto>
{

    public ChangeOrderItemDtoValidator(MerchShopDb db)
    {
        RuleFor(x => x.ProductId)
            .NotEmpty().WithMessage("ProductId is required.")
            .GreaterThan(0).WithMessage("ProductId must be greater than 0.")
            .MustAsync(async (productId, cancellation) =>
            {
                var product = await db.Products.FindAsync(new object[] { productId }, cancellation);
                return product != null && product.IsAvailable;
            })
            .WithMessage("ProductId must exist and be available.");

        RuleFor(x => x.Quantity)
            .NotEqual(0).WithMessage("Quantity must not be equal to 0.");
    }

}
