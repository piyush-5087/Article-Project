using Blocks.EntityFrameworkCore;

namespace ArticleHub.Persistence;

public sealed class ArticleHubDbContextDesignTimeFactory
    : DesignTimeFactoryBase<ArticleHubDbContext>
{
    protected override void ConfigureProvider(DbContextOptionsBuilder<ArticleHubDbContext> b, string cs)
        => b.UseNpgsql(cs);
}