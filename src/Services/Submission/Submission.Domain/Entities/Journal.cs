using Blocks.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Submission.Domain.Entities
{
    public partial class Journal : IEntity
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Abreviation { get; set; }

        public readonly List<Article> _articles = new List<Article>();
        public IReadOnlyList<Article> Articles => _articles.AsReadOnly();

    }
}
