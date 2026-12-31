using Articles.Abstractions.Enums;
using Blocks.Core;
using Blocks.Domain.ValueObjects;

namespace Auth.Domain.Persons.ValueObjects;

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
