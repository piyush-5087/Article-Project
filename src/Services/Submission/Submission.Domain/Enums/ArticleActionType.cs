using System;
using System.Collections.Generic;
using System.Text;

namespace Submission.Domain.Enums;

public enum ArticleActionType
{
    Create,
    CreateAuthor,
    AssignAuthor,
    UploadAsset,
    Submit,
    Approve,
    Reject
}
