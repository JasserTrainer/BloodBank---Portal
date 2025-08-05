using System;
using System.Collections.Generic;

// Code scaffolded by EF Core assumes nullable reference types (NRTs) are not used or disabled.
// If you have enabled NRTs for your project, then un-comment the following line:
// #nullable disable

namespace BloodBankPR.Models
{
    public partial class BloodUnitsRequests
    {
        public int BloodUnitsRequestsId { get; set; }
        public int? BloodTypeId { get; set; }
        public int? Qtn { get; set; }
        public int? UserId { get; set; }
        public DateTime? DonationRequiredAt { get; set; }
        public int? TheNereastBloodBankId { get; set; }
        public bool? IsApproved { get; set; }
        public DateTime? ApprovedAt { get; set; }
        public DateTime? DateTime { get; set; }
        public string DoctorNote { get; set; }
        public bool? DeliveryStatus { get; set; }

        public virtual BloodType BloodType { get; set; }
        public virtual BloodBankLoactions TheNereastBloodBank { get; set; }
        public virtual User User { get; set; }
    }
}
