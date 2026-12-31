

using Articles.Grpc.Contracts.Journals;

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

        public static Journal Create(JournalInfo journalInfo, IArticleAction action)
        {
            var journal = new Journal
            {
                Id = journalInfo.Id,
                Abbreviation = journalInfo.Abbreviation,
                Name = journalInfo.Name,
            };

            return journal;
        }
    }
}
