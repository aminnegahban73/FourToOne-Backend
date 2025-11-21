using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FourToOne.Domain.Entities
{
    internal class UserLevelProgress
    {
        public Guid Id { get; set; }
        public Guid UserId { get; set; }
        public Guid LevelId { get; set; }

        public bool IsCompleted { get; set; }

        public int HintsUsed { get; set; }
        public int Attempts { get; set; }

        public int? BestTimeSec { get; set; }
        public int CoinsEarned { get; set; }

        public DateTime? CompletedAt { get; set; }
    }
}
