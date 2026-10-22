using Blocks.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Blocks.EntityFrameworkCore.EntityConfigurations;

public abstract class EnumEntityConfiguration<T, TEnum>:EntityConfiguration<T>
    where T:EnumEntity<TEnum>
{
}
