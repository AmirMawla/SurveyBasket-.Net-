using FluentValidation;

namespace SurveyBasket.BLL.Dtos.RoleDtos ;

    public class RoleRequestValidator : AbstractValidator<RoleRequest>
{
    public RoleRequestValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty()
            .WithMessage("Role name is required.")
            .Length( 3, 256)
            .WithMessage("Role name must not exceed 256 characters.");

        RuleFor(x => x.Permissions)
            .NotNull()
            .NotEmpty()
            .WithMessage("Permissions are required.");
    }
}
