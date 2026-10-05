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
    AUT = 2,
    [Description("Corresponding Author")]
    CORAUT = 3,
    ADMIN=4

}

public static class Role
{
    public const string EOF = nameof(UserRoleType.EOF);
    public const string AUT = nameof(UserRoleType.AUT);
    public const string CORAUT = nameof(UserRoleType.CORAUT);
    public const string UserAdmin = nameof(UserRoleType.ADMIN);
}
