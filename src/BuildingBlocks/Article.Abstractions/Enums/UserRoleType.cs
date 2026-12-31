using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Text;

namespace Articles.Abstractions.Enums;

public enum UserRoleType
{
    // Cross-domain: 1-9
    [Description("Editorial Office")]
    EOF = 1,

    // Submission : 11-19
    [Description("Author")]
    AUT = 11,
    [Description("Corresponding Author")]
    CORAUT = 12,

    [Description("Review Editor")]
    REVED = 21,
    [Description("Reviewer")]
    REV = 22,

    [Description("User admin")]
    USERADMIN=4

}

