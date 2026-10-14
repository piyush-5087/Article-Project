
using Blocks.Core;
using Blocks.Domain.ValueObjects;
using System.Text.RegularExpressions;

namespace Auth.Domain.Persons.ValueObjects;

public class EmailAddress : StringValueObject
{
    private EmailAddress(string value)
    {
        this.Value = value;
        NormalizedEmail = value.ToUpperInvariant();
    }
    public string NormalizedEmail {  get; internal set; }
    public static EmailAddress Create(string value)
    {
        Guard.ThrowIfNullOrWhiteSpace(value);
        Guard.ThrowIfFalse(IsValidEmail(value), "Invalid Email format.");


        return new EmailAddress(value);
    }


    private static bool IsValidEmail(string email)
    {
        const string emailRegex = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";
        return Regex.IsMatch(emailRegex, email, RegexOptions.IgnoreCase);
    }

    public static implicit operator EmailAddress(string value)
        => Create(value);

    public static implicit operator string(EmailAddress email)
        => email.Value;
    public override int GetHashCode()
        => NormalizedEmail.GetHashCode();
}
