using Articles.Abstractions.Enums;
using System;
using System.Collections.Generic;
using System.Security.Cryptography.X509Certificates;
using System.Text;

namespace Submission.Domain.Entities
{
    public partial class Journal
    {
        public Article CreateArticle(string title,  ArticleType type, string scope)
        {
            var article = new Article()
            {
                Title = title,
                Type = type,
                Scope = scope,
                Journal = this,
                Stage = ArticleStage.Created
            };

            _articles.Add(article);
            // todo - add a domain event later
            return article;
        }
    }
}
