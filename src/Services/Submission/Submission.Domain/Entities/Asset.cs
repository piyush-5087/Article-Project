using Articles.Abstractions.Enums;
using Blocks.Domain.Entities;
using Submission.Domain.ValueObjects;
using System;
using System.Collections.Generic;
using System.Text;

namespace Submission.Domain.Entities;

public partial class  Asset : Entity<int>
{
    public AssetName Name { get; private set; } = null!;
    public AssetType Type { get; private set; }
    public int ArticleId {  get; private set; }
    public Article Article { get; private set; } = null!;
    public File File { get; set; } = null!;
}
