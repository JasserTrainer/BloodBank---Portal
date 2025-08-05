namespace BloodBankPR.Models
{
    public class DonationRequestDetails
    {
        public BloodType BloodType { get; set; }
        public User User { get; set; }
        public DonationRequest DonationRequests { get; set; }
    }
}
