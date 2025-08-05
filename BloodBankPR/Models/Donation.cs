using System;
using System.Collections.Generic;

// Code scaffolded by EF Core assumes nullable reference types (NRTs) are not used or disabled.
// If you have enabled NRTs for your project, then un-comment the following line:
// #nullable disable

namespace BloodBankPR.Models
{
    public partial class Donation
    {
        public int DonationId { get; set; }
        public int? DonationRequestId { get; set; }
        public int? UserId { get; set; }
        public int? UnitProvided { get; set; }
        public bool? IsApproved { get; set; }
        public DateTime? Date { get; set; }
        public int? ApprovedBy { get; set; }

        public virtual User ApprovedByNavigation { get; set; }
        public virtual DonationRequest DonationRequest { get; set; }
        public virtual User User { get; set; }
    }
}
