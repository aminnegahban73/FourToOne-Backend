using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FourToOne.Domain.Entities
{
    internal class DailyWheelHistory
    {
        public Guid Id { get; set; }
        public Guid UserId { get; set; }

        public DateTime DateUtc { get; set; }
        public byte SpinNumber { get; set; }

        public int PrizeAmount { get; set; }
        public bool ViaAd { get; set; }

        public Guid? OperationId { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
