using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FourToOne.Domain.Entities
{
    internal class ReferralCode
    {
        public Guid Id { get; set; }
        public Guid UserId { get; set; }

        public string Type { get; set; }  // Purchase, WheelPrize, AdReward, ...
        public int Amount { get; set; }

        public Guid? OperationId { get; set; }
        public string Metadata { get; set; }

        public DateTime CreatedAt { get; set; }
    }
}
