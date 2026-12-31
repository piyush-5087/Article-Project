using Articles.Abstractions;
using Articles.Abstractions.Enums;
using Articles.Grpc.Contracts.Journals;
using Auth.Grpc;
using Blocks.EntityFrameworkCore;
using Blocks.Exceptions;
using Grpc.Core;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Submission.Domain.Entities;
using Submission.Domain.ValueObjects;
using Submission.Persistence.Repositories;

namespace Submission.Application.Features.CreateArticle;

internal class CreateArticleCommandHandler(
    Repository<Journal> _journalRepository, 
    IJournalService _journalClient,
    IPersonService _personClient) : IRequestHandler<CreateArticleCommand, IdResponse>
{
  
    public async Task<IdResponse> Handle(CreateArticleCommand command, CancellationToken cancellationToken)
    {
        var journal = await _journalRepository.FindByIdAsync(command.JournalId);
        if (journal is null)
            journal = await CreateJournal(command);
        var article = journal.CreateArticle(command.Title, command.ArticleType, command.Scope);
        await AssignCurrentUserAsAuthor(article, command, cancellationToken);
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

    private async Task AssignCurrentUserAsAuthor(Article article, CreateArticleCommand command, CancellationToken ct)
    {
        var author = await _journalRepository.Context.Authors.SingleOrDefaultAsync(t => t.UserId== command.CreatedById);
        if(author is null)
        {
            var response = await _personClient.GetPersonByUserIdAsync(
                new GetPersonByUserIdRequest { UserId = command.CreatedById },
                new CallOptions(cancellationToken:ct));

            var info = response.PersonInfo;
            author = new Author
            {
                UserId = command.CreatedById,
                Email = EmailAddress.Create(info.Email),
                FirstName = info.FirstName,
                LastName = info.LastName,
                Title = info.Honorific,
                Affiliation = info.ProfessionalProfile!.Affiliation
            };

            await _journalRepository.Context.Authors.AddAsync(author, ct);
        }
            article.AssignAuthor(author, [ContributionArea.OriginalDraft], isCorrespondingAuthor: true);

    }


}
