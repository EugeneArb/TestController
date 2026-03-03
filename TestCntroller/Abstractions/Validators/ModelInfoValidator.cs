using FluentValidation;
using TestCntroller.Models;

namespace TestCntroller.Validators;
public class ModelInfoValidator : AbstractValidator<ModelInfo>
{
    public ModelInfoValidator()
    {
        RuleFor(x => x.Title)
            .NotEmpty().WithMessage("Ім'я собаки не може бути порожнім")
            .Length(2, 50).WithMessage("Ім'я має бути від 2 до 50 символів");

        RuleFor(x => x.Id)
            .Must(id => int.TryParse(id, out _))
            .When(x => !string.IsNullOrEmpty(x.Id))
            .WithMessage("ID має бути числом");

        RuleFor(x => x.Notes)
            .MaximumLength(200).WithMessage("Опис занадто довгий (макс. 200 символів)");
    }
}