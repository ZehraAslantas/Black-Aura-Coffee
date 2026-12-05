using BlackAuraCoffee.Api.DTOs;
using FluentValidation;

namespace BlackAuraCoffee.Api.Validators
{
    public class UpdateStockRequestValidator : AbstractValidator<UpdateStockRequestDto>
    {
        public UpdateStockRequestValidator()
        {
            RuleFor(x => x.StockQuantity)
                .GreaterThanOrEqualTo(0).WithMessage("Stok sayısı negatif olamaz!");
        }
    }
}
