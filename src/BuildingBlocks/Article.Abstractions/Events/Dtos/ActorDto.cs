using Articles.Abstractions.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace Articles.Abstractions.Events.Dtos;

public record ActorDto(
    UserRoleType Role,
    HashSet<ContributionArea> ContributionAreas,
    PersonDto Person
     );
