using System;
using System.Collections.Generic;

// Code scaffolded by EF Core assumes nullable reference types (NRTs) are not used or disabled.
// If you have enabled NRTs for your project, then un-comment the following line:
// #nullable disable

namespace BloodBankPR.Models
{
    public partial class DonationRequest
    {
        public DonationRequest()
        {
            Donation = new HashSet<Donation>();
        }

        public int DonationRequestId { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public int? RequiredUnit { get; set; }
        public int? RequiredBloodTypeId { get; set; }
        public int? UserId { get; set; }
        public DateTime? DonationStartAt { get; set; }
        public DateTime? DontationEndAt { get; set; }
        public DateTime? DateTime { get; set; }
        public bool? IsApproved { get; set; }

        public virtual BloodType RequiredBloodType { get; set; }
        public virtual User User { get; set; }
        public virtual ICollection<Donation> Donation { get; set; }
    }
}
