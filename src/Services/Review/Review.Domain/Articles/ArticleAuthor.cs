using Articles.Abstractions.Enums;

namespace Review.Domain.Articles;

public class ArticleAuthor:ArticleActor
{
    internal HashSet<ContributionArea> _contributionAreas = new();
    public HashSet<ContributionArea> ContributionAreas => _contributionAreas;
}
