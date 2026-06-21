using System;
using System.Collections.Generic;
using System.Text;

namespace Tanulo2.Dal.Model
{
    public class BillingAccount : BaseEntity
    {
        public ICollection<Payment> Payments { get; set; } = new List<Payment>();

        public int Balance { get; set; } = 0;
        public AddressInfo Address { get; set; } = new();
    }
}
