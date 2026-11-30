using FluentValidation;
using ZenBlog.Application.Features.TeamMembers.Commands;

namespace ZenBlog.Application.Features.TeamMembers.Validators;

public class CreateTeamMemberValidator : AbstractValidator<CreateTeamMemberCommand>
{
    public CreateTeamMemberValidator()
    {
        RuleFor(x => x.FullName)
            .NotEmpty().WithMessage("Full name is required.")
            .MaximumLength(100).WithMessage("Full name must not exceed 100 characters");
        RuleFor(x => x.Position)
            .NotEmpty().WithMessage("Position is required.")
            .MaximumLength(100).WithMessage("Position must not exceed 100 characters");
        RuleFor(x => x.ImageUrl)
            .NotEmpty().WithMessage("Image URL is required.");
        RuleFor(x => x.Description)
            .MaximumLength(500).WithMessage("Description must not exceed 500 characters");
    }
}
