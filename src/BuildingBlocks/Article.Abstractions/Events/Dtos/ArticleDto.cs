using Articles.Abstractions.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace Articles.Abstractions.Events.Dtos;

public record ArticleDto(int Id,
    string Title,
    string Scope,
    string? Doi,
    ArticleType Type,
    ArticleStage Stage,
    PersonDto SubmittedBy,
    DateTime SubmittedOn,

    JournalDto Journal,
    List<ActorDto> Actors,
    List<AssetDto> Assets);

