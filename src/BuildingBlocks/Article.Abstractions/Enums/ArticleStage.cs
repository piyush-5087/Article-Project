using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;

namespace Articles.Abstractions.Enums;

public enum ArticleStage
{
    //Submission
    [Description("The Author created the Article")]
    Created = 101,
    [Description("Author uploaded the Manuscript file")]
    ManuscriptUploaded = 102,
    [Description("The Manuscript was submitted by the author for editorial checks")]
    Submitted = 103,
    [Description("The Manuscript didn't pass the initial checks")]
    InitialRejected = 104,
    [Description("The Manuscript passed the initial editorial checks")]
    InitialApproved = 105,
}
