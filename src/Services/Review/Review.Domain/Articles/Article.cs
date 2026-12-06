
using Articles.Abstractions.Enums;
using Blocks.Domain.Entities;
using Review.Domain._Shared;
using Review.Domain.Assets;
using Review.Domain.Invitations;
using Review.Domain.Shared;

namespace Review.Domain.Articles;

public partial class Article:AggregateRoot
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
    public Editor Editor =>(Editor) _actors.Single(a => a.Role == UserRoleType.REVED).Person;
    private readonly List<Asset> _assets = new List<Asset>();
    public IReadOnlyCollection<Asset> Assets => _assets.AsReadOnly();
    private readonly List<ReviewInvitation> _invitations = new List<ReviewInvitation>();
    public IReadOnlyCollection<ReviewInvitation> Invitations => _invitations.AsReadOnly();
}
