namespace Auth.API.Features.Users.SetPassword
{
    public class SetPasswordCommandValidator : AbstractValidator<SetPasswordCommand>
    {
        public SetPasswordCommandValidator()
        {
            RuleFor(c => c.Email).NotEmpty().EmailAddress();
            RuleFor(c => c.NewPassword).NotEmpty();
            RuleFor(c => c.ConfirmPassword).NotEmpty();
            RuleFor(c=> c.Token).NotEmpty();
            RuleFor(c => c.NewPassword).Must(
                (command, value) => command.NewPassword == command.ConfirmPassword)
                .WithMessage("Passwords doesn't match");
        }
    }
}
