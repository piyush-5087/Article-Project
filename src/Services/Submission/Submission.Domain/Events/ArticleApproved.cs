using Blocks.Domain;
using System;
using System.Collections.Generic;
using System.Text;

namespace Submission.Domain.Events;

public record ArticleApproved(Article Article):IDomainEvent
{
}
