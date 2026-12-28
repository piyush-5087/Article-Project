using Articles.Abstractions;
using Blocks.Exceptions;
using MediatR;
using Submission.Domain.Entities;
using Submission.Persistence.Repositories;
using Blocks.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Articles.Abstractions.Enums;
using Articles.Grpc.Contracts.Journals;

namespace Submission.Application.Features.CreateArticle;

internal class CreateArticleCommandHandler(Repository<Journal> _journalRepository, IJournalService _journalClient) : IRequestHandler<CreateArticleCommand, IdResponse>
{
  
    public async Task<IdResponse> Handle(CreateArticleCommand command, CancellationToken cancellationToken)
    {
        var journal = await _journalRepository.FindByIdAsync(command.JournalId);
        if (journal is null)
            journal = await CreateJournal(command);
        var article = journal.CreateArticle(command.Title, command.ArticleType, command.Scope);
        await AssignCurrentUserAsAuthor(article, command);
        await _journalRepository.SaveChangesAsync(cancellationToken);
        return new IdResponse(article.Id);
    }

    private async Task<Journal> CreateJournal(CreateArticleCommand command)
    {
        var response = await _journalClient.GetJournalByIdAsync(
            new GetJournalByIdRequest { JournalId = command.JournalId }
            );

        var journal = Journal.Create(response.Journal, command);
        await _journalRepository.AddAsync(journal);

        return journal;
    }

    private async Task AssignCurrentUserAsAuthor(Article article, CreateArticleCommand command)
    {
        var author = await _journalRepository.Context.Authors.SingleOrDefaultAsync(t => t.UserId== command.CreatedById);
        if(author is not null)
            article.AssignAuthor(author, [ContributionArea.OriginalDraft], isCorrespondingAuthor: true);

    }


}
