using Articles.Abstractions.Events.Dtos;
using System;
using System.Collections.Generic;
using System.Text;

namespace Articles.Abstractions.Events;

public record ArticleApprovedForReviewEvent(ArticleDto Article);
