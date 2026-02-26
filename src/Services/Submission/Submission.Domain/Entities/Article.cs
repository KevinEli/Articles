using Articles.Abstractions.Enums;
using Blocks.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Submission.Domain.Entities
{
    public class Article : IEntity
    {
        public int Id { get; set; }
        public required string Title { get; set; }
        public required string Scope { get; set; }
        public required ArticleType Type { get; set; }
        public ArticleStage Stage { get; internal set; }
        public int JournalId { get; init; }
        public required Journal Journal { get; init; }

    }
}
