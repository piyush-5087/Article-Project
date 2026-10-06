using Articles.Abstractions.Enums;
using Blocks.Domain.Entities;
using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Text;

namespace Auth.Domain.Role;

public class Role:IdentityRole<int>, IEntity
{
    public required UserRoleType Type{  get; set; }
    public required string Description {  get; set; }
}
