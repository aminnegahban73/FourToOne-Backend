using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FourToOne.Domain.Entities
{
    internal class AdWatchHistory
    {
        public Guid Id { get; set; }
        public Guid UserId { get; set; }

        public string AdNetwork { get; set; }
        public string AdId { get; set; }

        public bool Verified { get; set; }
        public bool Rewarded { get; set; }

        public DateTime CreatedAt { get; set; }
    }
}
