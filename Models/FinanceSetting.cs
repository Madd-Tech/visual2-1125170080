using System;
using System.Collections.Generic;
using System.Text;

namespace visual2_1125170080.Models
{
    public class FinanceSetting : BaseEntity
    {
        public double AdminFee { get; set; }
        public double InhouseFee { get; set; }
        public double AcrossFee { get; set; }
        public double MinimumTransferAmount { get; set; }
        public double MaximumTransferAmount { get; set; }
        public double MaximumTransferLimit { get; set; }
        public double MaximumTransferCount { get; set; }
        public string CoopCode { get; set; } = string.Empty;
        public string CoopName { get; set; } = string.Empty;
        public Guid UserId { get; set; }
        public User User { get; set; } = null!;

    }
}
