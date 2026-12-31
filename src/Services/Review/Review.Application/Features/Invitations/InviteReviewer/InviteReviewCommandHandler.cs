

using Auth.Grpc;
using EmailService.Contracts;
using Flurl;
using MediatR;
using Microsoft.Extensions.Options;
using Review.Application.Options;
using Review.Domain.Invitations;

namespace Review.Application.Features.Invitations.InviteReviewer;

public class InviteReviewCommandHandler(
    ReviewDbContext _reviewDbContext,
    ArticleRepository _articleRepository,
    ReviewerRepository _reviewerRepository,
    IPersonService _personClient,
    IOptions<AppUrlsOptions> _appUrlsOptions,
    IOptions<EmailOptions> _emailOptions,
    IEmailService _emailService)
    : IRequestHandler<InviteReviewerCommand, InviteReviewerResponse>
{
    public async Task<InviteReviewerResponse> Handle(InviteReviewerCommand command, CancellationToken ct)
    {
        var article = await _articleRepository.GetByIdOrThrowAsync(command.ArticleId);
        ReviewInvitation invitation = default!;
        if (command.UserId is not null)
        {
            var reviewer = await _reviewerRepository.GetByUserIdAsync(command.UserId.Value);
            if (reviewer is not null)
            {
                invitation = article.InviteReviewer(reviewer, command);
            }
            else
            {
                var response = await _personClient.GetPersonByUserIdAsync(
                    new GetPersonByUserIdRequest { UserId = command.UserId.Value });
                var personInfo = response.PersonInfo;
                invitation = article.InviteReviewer(personInfo.UserId, personInfo.Email, personInfo.FirstName, personInfo.LastName, command);
            }

        }
        else
        {
            invitation = article.InviteReviewer(command.UserId, command.Email, command.FirstName, command.LastName, command);
        }

        await _reviewDbContext.SaveChangesAsync(ct);

        var editor = await _reviewDbContext.Editors.SingleAsync(e => e.UserId == command.CreatedById, ct);
        await _emailService.SendEmailAsync(BuildEmailMessage(article, invitation, editor), ct);

        return new InviteReviewerResponse(article.Id, invitation.Id, invitation.Token.Value);
    }


    private EmailMessage BuildEmailMessage(Article article, ReviewInvitation invitation, Editor editor)
    {
        const string InvitationEmail =
            @"Dear Contributor,<br>
                You've been invited by {0} top review the following article: {1}.<br/>
                Please accept or deny, the invitation  will expire on {2}.<br/>
                If you don't have an account please create one using the following URL: {3}"
                ;

        var url =
            _appUrlsOptions.Value.ReviewUIBaseUrl
            .AppendPathSegment($"articles/{invitation.ArticleId}/invitations/{invitation.Token}");

        return new EmailMessage("Review Invitation",
            new Content(ContentType.Html, string.Format(InvitationEmail, editor.FirstName + " " + editor.LastName, article.Title, invitation.ExpiresOn, url)),
            new EmailAddress("articles", _emailOptions.Value.EmailFromAddress),
            new List<EmailAddress> { new EmailAddress(invitation.FullName, invitation.Email) }
        );
    }
}
