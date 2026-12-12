using System;
using System.Collections.Generic;
using System.Text;

namespace visual2_1125170080.Models
{
    public class BalanceHistory : BaseEntity
    {
        public Guid BalanceId { get; set; }
        public Balance Balance { get; set; } = null!;
        public double LastAmount { get; set; }
        public double AmountDiff { get; set; }
        public double CurrentAmount { get; set; }
        public string TransactionName { get; set; } = string.Empty;
        public bool IsOutgoing { get; set; }
        public string Note { get; set; } = string.Empty;
    }
}
