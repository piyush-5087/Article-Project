

using MediatR;

namespace Review.Application.Features.Invitations.InviteReviewer;

public class InviteReviewCommandHandler : IRequestHandler<InviteReviewerCommand, InviteReviewerResponse>
{
    public Task<InviteReviewerResponse> Handle(InviteReviewerCommand request, CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }
}
