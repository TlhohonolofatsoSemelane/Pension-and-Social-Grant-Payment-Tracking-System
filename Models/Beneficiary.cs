using System.ComponentModel.DataAnnotations;

namespace PensionGrantMvc.Models
{
    public class Beneficiary
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Full name is required")]
        [StringLength(100)]
        [Display(Name = "Full Name")]
        public string FullName { get; set; }

        [Required(ErrorMessage = "National ID is required")]
        [StringLength(20)]
        [Display(Name = "National ID")]
        public string NationalId { get; set; }

        [StringLength(20)]
        [RegularExpression(@"^[0-9+]+$", ErrorMessage = "Phone number can only have digits and the + sign")]
        [Display(Name = "Phone Number")]
        public string Phone { get; set; }

        [Required(ErrorMessage = "District is required")]
        [StringLength(50)]
        public string District { get; set; }

        [Required(ErrorMessage = "Village is required")]
        [StringLength(50)]
        public string Village { get; set; }

        [Required(ErrorMessage = "Grant type is required")]
        [Display(Name = "Grant Type")]
        public string GrantType { get; set; }

        [Range(0.01, 1000000, ErrorMessage = "Monthly amount must be more than 0")]
        [Display(Name = "Monthly Amount")]
        public decimal MonthlyAmount { get; set; }

        public string Status { get; set; } = "Active";

        [Range(1, int.MaxValue, ErrorMessage = "Please choose a pay point")]
        [Display(Name = "Pay Point")]
        public int PayPointId { get; set; }

        public PayPoint PayPoint { get; set; }

        public List<Payment> Payments { get; set; }
    }
}
