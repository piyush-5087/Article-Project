using Articles.Abstractions.Enums;
using Blocks.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using Submission.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Submission.Persistence.Repositories
{
    public class AssetTypeRepository(SubmissionDbContext dbContext, IMemoryCache cache)
    : CachedRepository<SubmissionDbContext, AssetTypeDefinition, AssetType>(dbContext, cache);
}
