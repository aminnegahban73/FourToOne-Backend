using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FourToOne.Domain.Entities
{
    internal class Transaction
    {
        public string Code { get; set; }
        public Guid OwnerUserId { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
