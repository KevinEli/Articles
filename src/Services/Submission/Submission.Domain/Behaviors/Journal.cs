using Articles.Abstractions.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Submission.Domain.Entities
{
    public partial class Journal
    {
        public Article CreateArticle(string title, ArticleType Type, string scope)
        {
            var article = new Article()
            {
                Title = title,
                Type = Type,
                Scope = scope,
                Journal = this,
                Stage = ArticleStage.Created
            };
            _articles.Add(article);
            return article;
        }
    }
}
