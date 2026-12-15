using System.ComponentModel.DataAnnotations;

namespace PensionGrantMvc.Models
{
    public class PayPoint
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Pay point name is required")]
        [StringLength(100)]
        [Display(Name = "Pay Point Name")]
        public string Name { get; set; }

        [Required(ErrorMessage = "District is required")]
        [StringLength(50)]
        public string District { get; set; }

        public List<Beneficiary> Beneficiaries { get; set; }
    }
}
