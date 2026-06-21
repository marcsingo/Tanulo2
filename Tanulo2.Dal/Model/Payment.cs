using System;
using System.Collections.Generic;
using System.Text;

namespace Tanulo2.Dal.Model
{
    public class Payment : BaseEntity
    {
        public required int Amount { get; set; }
        public int BillingAccountId { get; set; }
        public BillingAccount BillingAccount { get; set; } = null!;
    }
}
