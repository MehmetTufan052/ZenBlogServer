using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ZenBlog.Application.Features.Users.Commands;

namespace ZenBlog.Application.Features.Users.Validators
{
    public class CreateUserValidator:AbstractValidator<CreateUserCommand>
    {
        public CreateUserValidator()
        {
              RuleFor(x => x.FirstName).NotEmpty().WithMessage("First name is required.");
              RuleFor(x => x.LastName).NotEmpty().WithMessage("Last name is required.");
              RuleFor(x => x.UserName).NotEmpty().WithMessage("Username is required.");
              RuleFor(x => x.Password).NotEmpty().WithMessage("Password is required.");
              RuleFor(x => x.Email).NotEmpty().WithMessage("Email is required.").EmailAddress().WithMessage("Invalid email format.");
        }

    }
}
