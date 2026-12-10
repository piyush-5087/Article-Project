using System;
using System.Collections.Generic;
using System.Text;

namespace Articles.IntegrationEvents.Contracts.Dtos;

public record JournalDto(
    int Id,
    string Abbreviation,
    string Name);
