using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FourToOne.Domain.Entities
{
    internal class Level
    {
        public Guid Id { get; set; }
        public Guid? PackId { get; set; }

        public string Answer { get; set; }
        public string NormalizedAnswer { get; set; }
        public string Letters { get; set; }

        public byte Difficulty { get; set; }
        public int RewardCoins { get; set; }

        public int Version { get; set; }
        public bool IsActive { get; set; }

        public int OrderIndex { get; set; }

        public DateTime CreatedAt { get; set; }

        public List<LevelImage> Images { get; set; }
    }
}
