

using EmailService.Contracts;
using MimeKit;
using System.Reflection.Metadata.Ecma335;

namespace EmailService.Smtp;

internal static class Extensions
{
    public static MailboxAddress ToMailboxAddress(this EmailAddress address)
        => new MailboxAddress(address.Name, address.Address); 
    public static MimeMessage ToMailKitMessage(this EmailMessage emailMessage)
    {
        var message = new MimeMessage();
        message.Subject = emailMessage.Subject;
        message.From.Add(emailMessage.From.ToMailboxAddress());
        message.To.AddRange(emailMessage.To.Select(x => x.ToMailboxAddress()).ToList());

        var bodyBuilder = new BodyBuilder
        {
            HtmlBody = emailMessage.Content.Value,
        };
        message.Body = bodyBuilder.ToMessageBody();

        return message;
    }
}
