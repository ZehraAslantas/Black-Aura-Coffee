using BlackAuraCoffee.Api.DTOs;
using FluentValidation;

namespace BlackAuraCoffee.Api.Validators;

public class ResetPasswordRequestValidator : AbstractValidator<ResetPasswordRequestDto>
{
    public ResetPasswordRequestValidator()
    {
        RuleFor(x => x.NewPassword)
          .NotEmpty().WithMessage("Şifre zorunludur.")
          .MinimumLength(6).WithMessage("Şifre en az 6 karakter olmalıdır.")
          .Matches("[A-Z]").WithMessage("Şifre en az bir büyük harf içermelidir.")
          .Matches(@"[^a-zA-Z0-9]").WithMessage("Şifre en az bir özel karakter içermelidir.");
    }
}
