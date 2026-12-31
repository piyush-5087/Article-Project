
using Microsoft.AspNetCore.Authorization;
using Articles.Security;
using FastEndpoints;
using Blocks.Redis;
using Journals.Domain.Journals;
using Blocks.Core.Extensions;
using Redis.OM;
using Mapster;
using Journals.Api.Features.Shared;

namespace Journals.Api.Features.Journals.Search;

[Authorize(Roles = $"{Role.EditorAdmin},{Role.Editor}")]
[HttpGet("journals")]
[Tags("Journals")]
public class SearchJournalsQueryHandler (Repository<Journal> _journalRepository, Repository<Editor> _editorRepository)
    : Endpoint<SearchJournalsQuery, SearchJournalsResponse>
{
    public override async Task HandleAsync(SearchJournalsQuery query, CancellationToken ct)
    {
        var collection = _journalRepository.Collection;
        if (!query.Search.IsNullOrEmpty())
        {
            var search = query.Search.Trim().ToLowerInvariant();
            var queryString =
                $"(@Abbreviation:{{{search}}}) | " +
                $"(@Name:*{search}* | @Description:*{search}*)";

            collection = _journalRepository.Collection.Raw(queryString);


        }

        var totalCount = collection.Count();
        var items = collection.Skip((query.Page-1) * query.PageSize).Take(query.PageSize).ToList();


        var response = new SearchJournalsResponse(query.Page, query.PageSize, totalCount,
            items.Select(i =>
            {
                var dto = i.Adapt<JournalDto>();
                dto.Editor = _editorRepository.GetById(i.ChiefEditorId).Adapt<EditorDto>();
                return dto;
            }));

        await Send.OkAsync(response, ct);
    }
}
