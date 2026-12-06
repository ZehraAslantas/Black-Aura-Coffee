using BlackAuraCoffee.Api.DTOs;
using FluentValidation;

namespace BlackAuraCoffee.Api.Validators;

public class CreateProductRequestValidator : AbstractValidator<CreateProductRequestDto>
{
    public CreateProductRequestValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Ürün adı boş olamaz.");

        RuleFor(x => x.CategoryId)
            .GreaterThan(0).WithMessage("Geçerli bir kategori seçiniz.");

        RuleFor(x => x.StockQuantity)
            .GreaterThanOrEqualTo(0).WithMessage("Stok negatif olamaz.")
            .When(x => x.StockQuantity.HasValue);

        RuleFor(x => x.Sizes)
            .NotEmpty().WithMessage("En az bir boyut girilmelidir.")
            .Must(s => s.Count <= 3).WithMessage("En fazla 3 boyut girilebilir.")
            .Must(s => s.Select(z => z.Name).Distinct().Count() == s.Count)
            .WithMessage("Aynı isimde iki boyut olamaz.");

        RuleForEach(x => x.Sizes).ChildRules(size =>
        {
            size.RuleFor(s => s.Name).NotEmpty().WithMessage("Boyut adı boş olamaz.");
            size.RuleFor(s => s.Price).GreaterThan(0).WithMessage("Fiyat sıfırdan büyük olmalı.");
        });

        RuleFor(x => x.OptionIds)
            .NotNull().WithMessage("Seçenek listesi gönderilmelidir.");
    }
}