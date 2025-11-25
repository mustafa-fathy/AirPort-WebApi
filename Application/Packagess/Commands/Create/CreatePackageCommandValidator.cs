using FluentValidation;

namespace Application.Packagess.Commands.Create
{
    public class CreatePackageCommandValidator : AbstractValidator<CreatePackageCommand>
    {
        public CreatePackageCommandValidator()
        {
            RuleFor(RuleFor => RuleFor.Name)
                .NotEmpty().WithMessage("Package name is required.");

            RuleFor(RuleFor => RuleFor.StartingDate)
                .NotEmpty().WithMessage("Starting date is required.");

            RuleFor(RuleFor => RuleFor.EndingDate)
                .NotEmpty().WithMessage("Ending date is required.");

            RuleFor(RuleFor => RuleFor.AdultPrice)
                .NotEmpty().WithMessage("Price Is required");

            RuleFor(RuleFor => RuleFor.FromCityId)
                .NotEmpty().WithMessage("From CityId is required");

            RuleFor(RuleFor => RuleFor.ToCityId)
                .NotEmpty().WithMessage("To CityId is required");

        }
    }
}
