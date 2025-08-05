using System;
using System.Collections.Generic;

// Code scaffolded by EF Core assumes nullable reference types (NRTs) are not used or disabled.
// If you have enabled NRTs for your project, then un-comment the following line:
// #nullable disable

namespace BloodBankPR.Models
{
    public partial class BloodType
    {
        public BloodType()
        {
            BloodUnits = new HashSet<BloodUnits>();
            BloodUnitsRequests = new HashSet<BloodUnitsRequests>();
            DonationRequest = new HashSet<DonationRequest>();
            User = new HashSet<User>();
        }

        public int BloodTypeId { get; set; }
        public string Name { get; set; }

        public virtual ICollection<BloodUnits> BloodUnits { get; set; }
        public virtual ICollection<BloodUnitsRequests> BloodUnitsRequests { get; set; }
        public virtual ICollection<DonationRequest> DonationRequest { get; set; }
        public virtual ICollection<User> User { get; set; }
    }
}
