using Blocks.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;


namespace Submission.Persistence;

public sealed class SubmissionDbContextDesignTimeFactory
    : DesignTimeFactoryBase<SubmissionDbContext>
{
    protected override void ConfigureProvider(DbContextOptionsBuilder<SubmissionDbContext> b, string cs)
        => b.UseSqlServer(cs);
}
