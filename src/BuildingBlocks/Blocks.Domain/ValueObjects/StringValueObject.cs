using System;
using System.Collections.Generic;
using System.Text;

namespace Blocks.Domain.ValueObjects;

public abstract class StringValueObject:IEquatable<StringValueObject>, IEquatable<string>
{
    public string Value { get; protected set; } = default!;
    public override string ToString()
    {
        return Value.ToString();
    }

    public override int GetHashCode()
    {
        return Value.GetHashCode();
    }

    public bool Equals(StringValueObject? other) => Value.Equals(other?.Value);


    public bool Equals(string? other) => Value.Equals(other);

    public static implicit operator string(StringValueObject @object) => @object.Value;
    
}
