using Blocks.Domain;
using Review.Domain.Invitations.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace Review.Domain.Invitations;

public partial class ReviewInvitation
{
    public void Accept()
    {
        if (Status != InvitationStatus.Open)
            throw new DomainException("Invitation is not open anymore.");
        if (ExpiresOn < DateTime.UtcNow)
            throw new DomainException("Invitation Expired.");
        // todo conider adding an Invitation accepted domain event
        Status = InvitationStatus.Accepted;
    }

    public void Decline()
    {
        if (Status != InvitationStatus.Open)
            throw new DomainException("Invitation is not open anymore.");

        // todo conider adding an Invitation declined domain event
        Status = InvitationStatus.Declined;
    }
}
