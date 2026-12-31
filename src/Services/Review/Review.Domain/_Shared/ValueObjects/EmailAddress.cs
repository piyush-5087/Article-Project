using Blocks.Core;
using Blocks.Domain.ValueObjects;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;

namespace Review.Domain._Shared.ValueObjects;

public class EmailAddress:StringValueObject
{
    internal EmailAddress(string value) => this.Value = value;

    public static EmailAddress Create(string value)
    {
        Guard.ThrowIfNullOrWhiteSpace(value);

        IsValidEmail(value).ThrowIfFalse("Invalid email format.");

        return new EmailAddress(value.ToLower());
    }


    private static bool IsValidEmail(string email)
    {
        const string emailRegex = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";
        return Regex.IsMatch(email, emailRegex, RegexOptions.IgnoreCase);
    }

    public static implicit operator EmailAddress(string value) => Create(value);

    public static implicit operator string(EmailAddress email) => email.Value;
    public static bool operator ==(EmailAddress a, string b)
    {
        if(ReferenceEquals(a, null) && b==null) return true;
        if(ReferenceEquals(a, null) || b==null) return false;

        return string.Equals(a.Value, b, StringComparison.OrdinalIgnoreCase);

    } 


    public static bool operator !=(EmailAddress a, string b)=> !(a == b);


    public override int GetHashCode()
    {
        return StringComparer.OrdinalIgnoreCase.GetHashCode(Value);
    }
}
