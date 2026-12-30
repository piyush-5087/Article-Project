using ArticleHub.Domain.Articles;
using ArticleHub.Persistence;
using Articles.IntegrationEvents.Contracts;
using Articles.IntegrationEvents.Contracts.Dtos;
using Blocks.Exceptions;
using Blocks.Mapster;
using Mapster;
using MassTransit;
using Microsoft.EntityFrameworkCore;

namespace ArticleHub.API.Articles.Consumers;

public class ArticleApprovedForReviewConsumer(ArticleHubDbContext _dbContext)
    : IConsumer<ArticleApprovedForReviewEvent>
{
    public async Task Consume(ConsumeContext<ArticleApprovedForReviewEvent> context)
    {
        var articleDto = context.Message.Article;
        if (await _dbContext.Articles.AnyAsync(a => a.Id == articleDto.Id))
        {
            throw new BadRequestException("Article was already approved for review.");
        }

        var journal = await GetOrCreateJournalAsync(articleDto, context.CancellationToken);
        var submittedBy = await GetOrCreatePersonAsync(articleDto.SubmittedBy, context.CancellationToken);

        var article = articleDto.AdaptWith<Article>(article =>
        {
            article.Journal = journal;
            article.SubmittedBy = submittedBy;
            article.SubmittedById = submittedBy.Id;
            article.Actors.Clear();
        });

        await CreateActorsAsync(articleDto, article, context.CancellationToken);

        await _dbContext.Articles.AddAsync(article);
        await _dbContext.SaveChangesAsync(context.CancellationToken);
    }

    private async Task<Journal> GetOrCreateJournalAsync(ArticleDto articleDto, CancellationToken ct = default)
    {
        var journal = await _dbContext.Journals.SingleOrDefaultAsync(j => j.Id == articleDto.Journal.Id, ct);
        if (journal == null)
        {
            journal = articleDto.Journal.Adapt<Journal>();
            await _dbContext.Journals.AddAsync(journal, ct);
        }

        return journal;
    }

    private async Task<Person> GetOrCreatePersonAsync(PersonDto personDto, CancellationToken ct = default)
    {
        var person = _dbContext.Persons.Local.SingleOrDefault(p => p.Id == personDto.Id)
            ?? await _dbContext.Persons.SingleOrDefaultAsync(p => p.Id == personDto.Id, ct);
        if (person == null)
        {
            person = personDto.Adapt<Person>();
            _dbContext.Persons.Add(person);
        }

        return person;
    }

    private async Task CreateActorsAsync(ArticleDto articleDto, Article article, CancellationToken ct = default)
    {
        foreach (var actorDto in articleDto.Actors)
        {
            var person = await GetOrCreatePersonAsync(actorDto.Person, ct);

            article.Actors.Add(new ArticleActor
            {
                ArticleId = article.Id,
                Person = person,
                PersonId = person.Id,
                Role = actorDto.Role
            });
        }
    }
}
