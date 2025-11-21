using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FourToOne.Domain.Entities
{
    public class AppVersionPolicy
    {
        public int Id { get; set; }
        public string Platform { get; set; } // android, ios
        public string MinSupportedVersion { get; set; }
        public string LatestVersion { get; set; }
        public bool Force { get; set; }
        public string UpdateUrl { get; set; }
        public string Changelog { get; set; }
        public DateTime UpdatedAt { get; set; }
    }

}
