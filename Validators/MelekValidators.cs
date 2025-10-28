using FluentValidation;
using MelekProject.API.Dtos;

namespace MelekProject.API.Validators
{
    public class CreateMelekDtoValidator : AbstractValidator<CreateMelekDto>
    {
        public CreateMelekDtoValidator()
        {
            RuleFor(x => x.FullName)
                .NotNull().WithMessage("FullName is required")
                .NotEmpty().WithMessage("FullName cannot be empty")
                .MaximumLength(150).WithMessage("FullName max length is 150");
        }
    }

    public class UpdateMelekDtoValidator : AbstractValidator<UpdateMelekDto>
    {
        public UpdateMelekDtoValidator()
        {
            RuleFor(x => x.FullName)
                .MaximumLength(150)
                .When(x => x.FullName != null)
                .WithMessage("FullName max length is 150");
        }
    }
}