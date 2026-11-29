using BlackAuraCoffee.Api.DTOs;
using FluentValidation;

namespace BlackAuraCoffee.Api.Validators;

public class LoginRequestValidator : AbstractValidator<LoginRequestDto>
{
    public LoginRequestValidator()
    {
        RuleFor(x => x.Phone)
            .NotEmpty().WithMessage("Telefon Numarası girmek zorunludur.");
        RuleFor(x => x.Password)
            .NotEmpty().WithMessage("Geçerli bir şifre giriniz");
    }
}
