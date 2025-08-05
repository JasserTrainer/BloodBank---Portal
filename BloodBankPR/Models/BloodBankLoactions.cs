using System;
using System.Collections.Generic;

// Code scaffolded by EF Core assumes nullable reference types (NRTs) are not used or disabled.
// If you have enabled NRTs for your project, then un-comment the following line:
// #nullable disable

namespace BloodBankPR.Models
{
    public partial class BloodBankLoactions
    {
        public BloodBankLoactions()
        {
            BloodUnitsRequests = new HashSet<BloodUnitsRequests>();
        }

        public int BloodBankLoactionsId { get; set; }
        public string Name { get; set; }
        public string Address { get; set; }
        public double? Lat { get; set; }
        public double? Long { get; set; }
        public int? ResponsableUserId { get; set; }

        public virtual User ResponsableUser { get; set; }
        public virtual ICollection<BloodUnitsRequests> BloodUnitsRequests { get; set; }
    }
}
