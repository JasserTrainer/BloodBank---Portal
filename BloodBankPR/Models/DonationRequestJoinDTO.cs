namespace BloodBankPR.Models
{
    public class DonationRequestJoinDTO
    {
        public BloodType BloodType { get; set; }
        public User User { get; set; }
        public DonationRequest BloodUnitsRequests { get; set; }

        public BloodBankLoactions BloodBankLoactions { get; set;}
    }
}
