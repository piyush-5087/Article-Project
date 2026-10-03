using Blocks.Domain;
using System;
using System.Collections.Generic;
using System.Text;

namespace Articles.Abstractions;

public interface IArticleAction:IAuditableAction
{
    int ArticleId { get; }
}

public interface IArticleAction<TActionType> : IAuditableAction<TActionType>, IArticleAction
    where TActionType : Enum
{ }

