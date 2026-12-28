using Articles.Grpc.Contracts.Journals;
using Blocks.Redis;
using Journals.Domain.Journals;
using Mapster;
using ProtoBuf.Grpc;

namespace Journals.Api.Features.Journals;

public class JournalGrpcService (Repository<Journal> _journalRepository): IJournalService
{
    public async ValueTask<GetJournalResponse> GetJournalByIdAsync(GetJournalByIdRequest request, CallContext context)
    {
        var journal = await _journalRepository.GetByIdOrThrowAsync(request.JournalId);

        return new GetJournalResponse
        {
            Journal = journal.Adapt<JournalInfo>()
        };
    }

    public async ValueTask<IsEditorAssignedToJournalResponse> IsEditorAssignedToJournalAsync(IsEditorAssignedToJournalRequest request, CallContext context = default)
    {
        var journal =await _journalRepository.GetByIdOrThrowAsync(request.JournalId);


        return new IsEditorAssignedToJournalResponse
        {
            IsAssigned = journal.ChiefEditorId == request.UserId
        };
    }
}
