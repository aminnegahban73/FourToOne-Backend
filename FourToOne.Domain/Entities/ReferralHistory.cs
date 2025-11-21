using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FourToOne.Domain.Entities
{
    internal class ReferralHistory
    {
        public Guid Id { get; set; }
        public Guid ReferrerId { get; set; }
        public Guid ReferredId { get; set; }

        public int RewardReferrer { get; set; }
        public int RewardReferred { get; set; }

        public DateTime CreatedAt { get; set; }
    }
}
