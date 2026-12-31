using System;
using System.Collections.Generic;
using System.Text;

namespace Submission.Domain.Enums;

public enum ArticleActionType
{
    Create,
    CreateAuthor,
    AssignAuthor,
    Upload,
    Submit,
    ApproveDraft,
    Reject,
    SubmitDraft
}
