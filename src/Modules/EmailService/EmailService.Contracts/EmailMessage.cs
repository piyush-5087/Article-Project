using System;
using System.Collections.Generic;
using System.Text;

namespace EmailService.Contracts;

public enum ContentType
{
    Html,
    Text
}
public record EmailAddress(string Name, string Address);
public record Content(ContentType Type, string Value);
public record EmailMessage(string Subject, Content Content, EmailAddress From, List<EmailAddress> To);
