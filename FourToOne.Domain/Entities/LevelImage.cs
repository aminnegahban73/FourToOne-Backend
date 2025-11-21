using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FourToOne.Domain.Entities
{
    internal class LevelImage
    {
        public Guid Id { get; set; }
        public Guid LevelId { get; set; }

        public string Url { get; set; }
        public byte OrderIndex { get; set; }
    }
}
