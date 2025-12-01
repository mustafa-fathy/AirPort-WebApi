using FluentValidation;

namespace Application.Packagess.Commands.Edit
{
    public class UpdatePackageValidator : AbstractValidator<UpdatePackageCommand>
    {
        public UpdatePackageValidator()
        {
            RuleFor(x => x.Id)
                .NotEmpty().WithMessage("Package Id is required");
        }
    }
}
