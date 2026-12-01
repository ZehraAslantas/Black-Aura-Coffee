using BlackAuraCoffee.Api.DTOs;
using FluentValidation;

namespace BlackAuraCoffee.Api.Validators
{
    public class AddCartItemRequestValidator : AbstractValidator<AddCartItemRequestDto>
    {
        public AddCartItemRequestValidator()
        {
            RuleFor(x => x.ProductSizeId)
                .GreaterThan(0).WithMessage("Geçerli bir ürün boyutu seçiniz.");
            RuleFor(x => x.OptionIds)
                .NotNull().WithMessage("Seçenek listesi gönderilmelidir.");
            RuleFor(x => x.Quantity)
               .InclusiveBetween(1, 10).WithMessage("Sepete 1 ile 10 arası ürün ekleyebilirsiniz.");
        }
    }
}
