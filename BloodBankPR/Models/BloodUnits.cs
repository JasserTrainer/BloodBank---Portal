using System;
using System.Collections.Generic;

// Code scaffolded by EF Core assumes nullable reference types (NRTs) are not used or disabled.
// If you have enabled NRTs for your project, then un-comment the following line:
// #nullable disable

namespace BloodBankPR.Models
{
    public partial class BloodUnits
    {
        public int BloodUnitsId { get; set; }
        public int? BloodTypeId { get; set; }
        public int? Qtn { get; set; }
        public DateTime? LastUnitsInDate { get; set; }
        public DateTime? LastUnitsOutDate { get; set; }

        public virtual BloodType BloodType { get; set; }
    }
}
