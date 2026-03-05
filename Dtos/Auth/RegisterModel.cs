using FluentValidation;
using System.ComponentModel.DataAnnotations;

namespace EmployeeAPI.Dtos.Auth
{
    public class RegisterModel
    {
        [Required]
        public string Phone { get; set; }
        [Required]
        public string Password { get; set; }
    }

    public class RegisterValidator : AbstractValidator<RegisterModel>
    {
        public RegisterValidator()
        {
            RuleFor(x => x.Phone).MinimumLength(10).WithMessage("Phone min length is 6");
            RuleFor(x => x.Password).MinimumLength(6).WithMessage("Password min length is 6");
        }
    }
}
