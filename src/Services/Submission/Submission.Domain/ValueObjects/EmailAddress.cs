using Blocks.Core;
using Blocks.Domain.ValueObjects;
using System.Text.RegularExpressions;

namespace Submission.Domain.ValueObjects;

public class EmailAddress : StringValueObject
{
    private EmailAddress(string value) => this.Value = value;

    public static EmailAddress Create(string value)
    {
        Guard.ThrowIfNullOrWhiteSpace(value);
        if (!IsValidEmail(value))
            throw new ArgumentException("Invalid Email format.");


        return new EmailAddress(value);
    }


    private static bool IsValidEmail(string email)
    {
        const string emailRegex = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";
        return Regex.IsMatch(emailRegex, email, RegexOptions.IgnoreCase);
    }
}
