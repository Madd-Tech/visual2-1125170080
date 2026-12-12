using System;
using System.Collections.Generic;
using System.Text;

namespace visual2_1125170080.Models
{
    public class Account: BaseEntity
    {
        public string AccountNumber { get; set; } = string.Empty;
        public string AccountName { get; set; } = string.Empty;
        public string Purpose { get; set; } = string.Empty;
        public Guid UserId { get; set; }
        public User? User { get; set; }

        public ICollection<Balance> Balances { get; set; } = new HashSet<Balance>();
    }
}
