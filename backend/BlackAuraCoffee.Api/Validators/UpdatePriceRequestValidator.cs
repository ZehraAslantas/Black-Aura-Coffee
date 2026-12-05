using BlackAuraCoffee.Api.DTOs;
using FluentValidation;

namespace BlackAuraCoffee.Api.Validators;

public class UpdatePriceRequestValidator : AbstractValidator<UpdatePriceRequestDto>
{
    public UpdatePriceRequestValidator()
    {
        RuleFor(x => x.Price)
            .GreaterThan(0).WithMessage("Fiyat sıfırdan büyük olmalı.");
    }
}
