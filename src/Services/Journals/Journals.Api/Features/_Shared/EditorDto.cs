using Journals.Domain.Journals.Enums;

namespace Journals.Api.Features.Shared;

public record EditorDto(
    int Id,
    string FullName,
    string Affiliation,
    EditorRole Role = EditorRole.ChiefEditor);

