using System.ComponentModel.DataAnnotations;

namespace PensionGrantMvc.Models
{
    public class Payment
    {
        public int Id { get; set; }

        public int BeneficiaryId { get; set; }

        [Display(Name = "Month")]
        public string PaymentMonth { get; set; }

        public decimal Amount { get; set; }

        public string Status { get; set; } = "Pending";

        [Display(Name = "Paid Date")]
        public DateTime? PaidDate { get; set; }

        [Display(Name = "Delay Reason")]
        public string DelayReason { get; set; }

        public Beneficiary Beneficiary { get; set; }
    }
}
