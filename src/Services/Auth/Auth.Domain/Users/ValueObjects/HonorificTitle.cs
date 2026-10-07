using Auth.Domain.User.Enums;
using Blocks.Core;
using Blocks.Domain.ValueObjects;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text;

namespace Auth.Domain.User.ValueObjects;

public class HonorificTitle:StringValueObject
{
    private HonorificTitle(string value) => Value = value;
   

    public static HonorificTitle FromString(string honrific)
    {
        Guard.ThrowIfNullOrWhiteSpace(honrific);
        return new HonorificTitle(honrific.Trim());
    }


    public static HonorificTitle? FromEnum(Honorific? honorific)
    {
        if(honorific.HasValue)
            return new HonorificTitle(honorific!.ToString());

        return null;
    }
}
