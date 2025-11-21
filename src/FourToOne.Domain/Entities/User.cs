using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FourToOne.Domain.Entities
{
    public class User
    {
        public Guid Id { get; set; }
        public string Email { get; set; }
        public string GoogleId { get; set; }
        public string Username { get; set; }
        public string AvatarUrl { get; set; }

        public int Coins { get; set; }
        public int XP { get; set; }
        public int LevelNumberReached { get; set; }

        public DateTime CreatedAt { get; set; }
        public DateTime? LastSeen { get; set; }

        public Guid? InvitedByUserId { get; set; }

        public DateTime? DailyWheelLastSpin { get; set; }
        public int DailyWheelSpinCount { get; set; }

        public int TotalAdsWatched { get; set; }
        public int PurchasedPacksCount { get; set; }

        public bool IsEmailVerified { get; set; }
        public string DeviceFingerprint { get; set; }
    }

}
