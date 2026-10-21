
using Articles.Abstractions.Enums;
using Blocks.Domain.Entities;
using Review.Domain.Assets;
using Review.Domain.Shared;
using System.Runtime.CompilerServices;

namespace Review.Domain.Articles;

public class Article:AggregateEntity
{
    public required string Title {  get; init; }
    public ArticleType Type { get; init; }
    public string Scope { get; init; } = default!;
    public DateTime? SubmittedOn {  get; init; }
    public int? SubmittedById {  get; init; }
    public Person? SubmittedBy { get; init; }
    public ArticleStage Stage { get; init; }
    public required int JournalId {  get; init; }
    public Journal Journal { get; init; } = null!;
    private readonly List<ArticleActor> _actors = new List<ArticleActor>();
    public IReadOnlyCollection<ArticleActor> Actors => _actors.AsReadOnly();
    private readonly List<Asset> _assets = new List<Asset>();
    public IReadOnlyCollection<Asset> Assets => _assets.AsReadOnly();

}
