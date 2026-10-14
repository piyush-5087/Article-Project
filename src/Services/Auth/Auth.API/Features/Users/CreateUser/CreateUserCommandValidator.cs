
using Articles.Abstractions.Enums;
using FastEndpoints;
using FluentValidation;

namespace Auth.API.Features.Users.CreateUser
{
    public class CreateUserCommandValidator : Validator<CreateUserCommand>
    {
        public CreateUserCommandValidator()
        {
            RuleFor(c => c.FirstName).NotEmpty();
            RuleFor(c => c.LastName).NotEmpty();
            RuleFor(c => c.Email).NotEmpty()
                .EmailAddress();

            RuleFor(c => c.UserRoles).NotEmpty()
                .Must((c, roles) => AreUserRoleDatesValid(roles)).WithMessage("Invalid Roles.");
        }

        private static bool AreUserRoleDatesValid(IReadOnlyList<UserRoleDto> roles)
        {
            return roles.All(role =>
            // Start date must be today or in the future  otherwise we might have a security concern
            (!role.StartDate.HasValue || role.StartDate.Value.Date >= DateTime.UtcNow.Date) &&
            // Expiring date must be after Startdate (or today if StartDate is null)
            (!role.ExpiringDate.HasValue || (role.StartDate ?? DateTime.UtcNow).Date < role.ExpiringDate.Value.Date));
        }
    }
}
